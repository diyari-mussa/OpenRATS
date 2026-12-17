using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

// NETShield removes a method body and leaves a marker:
//
//     IL_0000: ldstr "禁"
//     IL_0005: newobj Exception::.ctor(string)
//     IL_000a: throw
//
// In the shipped image a JIT hook replaces those bodies with a dispatch into the
// VM. That hook cannot find the methods again after recompilation, so this tool
// rewrites the marker bodies instead:
//
//     object[]  args   = new object[] { /* declared parameters, boxed */ };
//     object    result = NETShieldRT.Dispatch(args, <method handle>);
//     return (T)result;              // or pop for void
//
// usage: StubLinker <assembly> [--dry]

internal static class Program
{
    private const string Marker = "禁";

    private static int Main(string[] args)
    {
        if (args.Length < 1)
        {
            Console.Error.WriteLine("usage: StubLinker <assembly> [--dry]");
            return 2;
        }

        if (args[0] == "--add-fields")
        {
            return AddFields(args[1], args[2]);
        }
        bool dry = args.Length > 1 && args[1] == "--dry";
        bool scan = args.Length > 1 && args[1] == "--scan";
        string path = Path.GetFullPath(args[0]);

        var resolver = new DefaultAssemblyResolver();
        resolver.AddSearchDirectory(Path.GetDirectoryName(path));
        using var asm = AssemblyDefinition.ReadAssembly(path,
            new ReaderParameters { AssemblyResolver = resolver, ReadSymbols = false, InMemory = true });
        var module = asm.MainModule;

        if (scan)
        {
            int hits = 0;
            foreach (ModuleDefinition mm in asm.Modules)
            {
                foreach (TypeDefinition tt in AllTypes(mm))
                {
                    foreach (MethodDefinition md2 in tt.Methods)
                    {
                        if (!md2.HasBody) continue;
                        bool hasMarker = md2.Body.Instructions.Any(
                            i => i.OpCode == OpCodes.Ldstr && (i.Operand as string) == Marker);
                        if (!hasMarker) continue;
                        hits++;
                        if (hits <= 15)
                        {
                            Console.WriteLine("  " + tt.FullName + "::" + md2.Name +
                                "  ins=" + md2.Body.Instructions.Count);
                        }
                    }
                }
            }
            Console.WriteLine($"scan: {hits} methods still contain the marker");
            return 0;
        }

        TypeDefinition bridge = module.GetType("NETShieldRT");
        if (bridge == null)
        {
            Console.Error.WriteLine("NETShieldRT not found - is this the right assembly?");
            return 3;
        }
        MethodDefinition dispatch = bridge.Methods.FirstOrDefault(
            m => m.Name == "Dispatch" && m.IsStatic && m.Parameters.Count == 3);
        if (dispatch == null)
        {
            Console.Error.WriteLine("NETShieldRT.Dispatch not found");
            return 3;
        }
        MethodReference dispatchRef = module.ImportReference(dispatch);

        int rewritten = 0, skippedGeneric = 0, skippedPointer = 0, skippedOther = 0;
        var failures = new List<string>();

        foreach (ModuleDefinition m in asm.Modules)
        {
            foreach (TypeDefinition type in AllTypes(m))
            {
                foreach (MethodDefinition md in type.Methods)
                {
                    if (!IsStub(md)) continue;
                    if (md.HasGenericParameters) { skippedGeneric++; continue; }
                    if (md.Parameters.Any(p => p.ParameterType.IsPointer ||
                        (p.ParameterType.IsByReference &&
                         ((ByReferenceType)p.ParameterType).ElementType.IsPointer)))
                    {
                        skippedPointer++;
                        continue;
                    }
                    try
                    {
                        if (!dry) Rewrite(md, dispatchRef);
                        rewritten++;
                    }
                    catch (Exception ex)
                    {
                        skippedOther++;
                        if (failures.Count < 10)
                        {
                            failures.Add(type.FullName + "::" + md.Name + ": " + ex.Message);
                        }
                    }
                }
            }
        }

        if (!dry && rewritten > 0)
        {
            string pdb = path + ".pdb";
            asm.Write(path);
            if (File.Exists(pdb)) File.Delete(pdb);
        }

        Console.WriteLine($"{(dry ? "[dry] " : "")}{Path.GetFileName(path)}: rewritten={rewritten} " +
                          $"skipped(generic={skippedGeneric} pointer={skippedPointer} other={skippedOther})" +
                          (failures.Count > 0 ? "\n  " + string.Join("\n  ", failures) : ""));
        return 0;
    }


    private static string NormName(string s)
    {
        if (s == null) return "";
        var sb = new System.Text.StringBuilder(s.Length);
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '_' && i + 4 < s.Length && Uri.IsHexDigit(s[i + 1]) &&
                Uri.IsHexDigit(s[i + 2]) && Uri.IsHexDigit(s[i + 3]) &&
                Uri.IsHexDigit(s[i + 4]) && s[i + 1] != '_')
            {
                sb.Append((char)Convert.ToInt32(s.Substring(i + 1, 4), 16));
                i += 4;
                continue;
            }
            sb.Append(s[i] == '/' || s[i] == '+' ? '.' : s[i]);
        }
        string[] parts = sb.ToString().Split('.');
        for (int i = 0; i < parts.Length; i++) parts[i] = parts[i].TrimStart('_');
        return string.Join(".", parts);
    }

    private static TypeReference ResolveTypeRef(ModuleDefinition module, string normName)
    {
        if (normName.EndsWith("[]"))
        {
            TypeReference elem = ResolveTypeRef(module, normName.Substring(0, normName.Length - 2));
            return elem == null ? null : new ArrayType(elem);
        }
        foreach (TypeDefinition td in AllTypes(module))
        {
            if (NormName(td.FullName) == normName) return td;
        }
        foreach (TypeReference tr in module.GetTypeReferences())
        {
            if (NormName(tr.FullName) == normName) return tr;
        }
        return null;
    }

    // The decompiler emitted VB properties as C# auto-properties and dropped the
    // original fields the payload still addresses. IL permits a field and a
    // property with the same name, so the fields can be restored post-build.
    private static int AddFields(string asmPath0, string missFile)
    {
        string path = Path.GetFullPath(asmPath0);
        var resolver = new DefaultAssemblyResolver();
        resolver.AddSearchDirectory(Path.GetDirectoryName(path));
        using var asm = AssemblyDefinition.ReadAssembly(path,
            new ReaderParameters { AssemblyResolver = resolver, ReadSymbols = false, InMemory = true });

        var wanted = new HashSet<string>();
        var order = new List<string>();
        foreach (string line in File.ReadAllLines(missFile))
        {
            int tab = line.IndexOf('	');
            if (tab < 0) continue;
            string id = line.Substring(tab + 1).Trim();
            if (!id.StartsWith("F|")) continue;
            string[] f = id.Split('|');
            if (f.Length < 4) continue;
            if (f[2].Length == 0) continue;
            string k = f[1] + "" + f[2] + "" + f[3];
            if (wanted.Add(k)) order.Add(k);
        }

        int added = 0, unresolvable = 0, exists = 0;
        var unresolved = new List<string>();
        foreach (string k in order)
        {
            string[] f = k.Split('');
            TypeDefinition owner = null;
            foreach (TypeDefinition td in AllTypes(asm.MainModule))
            {
                if (NormName(td.FullName) == f[0]) { owner = td; break; }
            }
            if (owner == null) { unresolvable++; continue; }
            if (owner.Fields.Any(x => x.Name.TrimStart('_') == f[1])) { exists++; continue; }
            TypeReference ft = ResolveTypeRef(asm.MainModule, f[2]);
            if (ft == null)
            {
                unresolvable++;
                if (unresolved.Count < 8) unresolved.Add(f[0] + "::" + f[1] + " : " + f[2]);
                continue;
            }
            owner.Fields.Add(new FieldDefinition(f[1],
                Mono.Cecil.FieldAttributes.Public, ft));
            added++;
        }

        if (added > 0) asm.Write(path);
        Console.WriteLine($"fields: added={added} already-present={exists} unresolvable={unresolvable}");
        foreach (string u in unresolved) Console.WriteLine("  unresolved: " + u);
        return 0;
    }


    // Must be scoped to the target's own core library (mscorlib for net48), not
    // to whatever core library this net9 tool happens to compile against.
    private static MethodReference TypeFromHandle(ModuleDefinition module)
    {
        IMetadataScope scope = module.TypeSystem.CoreLibrary;
        var type = new TypeReference("System", "Type", module, scope);
        var handle = new TypeReference("System", "RuntimeTypeHandle", module, scope);
        var mr = new MethodReference("GetTypeFromHandle", type, type) { HasThis = false };
        mr.Parameters.Add(new ParameterDefinition(handle));
        return mr;
    }

    private static IEnumerable<TypeDefinition> AllTypes(ModuleDefinition m)
    {
        var stack = new Stack<TypeDefinition>(m.Types);
        while (stack.Count > 0)
        {
            TypeDefinition t = stack.Pop();
            yield return t;
            foreach (TypeDefinition n in t.NestedTypes) stack.Push(n);
        }
    }

    private static List<Instruction> Real(MethodDefinition md)
    {
        return md.Body.Instructions.Where(i => i.OpCode != OpCodes.Nop).ToList();
    }

    // The marker is the tail of the body. Constructors keep their base call in
    // front of it, so the pattern is matched at the end rather than only as a
    // whole three-instruction body.
    private static bool IsStub(MethodDefinition md)
    {
        if (!md.HasBody || md.IsAbstract) return false;
        List<Instruction> ins = Real(md);
        if (ins.Count < 3) return false;
        int last = ins.Count - 1;
        if (ins[last].OpCode != OpCodes.Throw) return false;
        if (ins[last - 1].OpCode != OpCodes.Newobj) return false;
        if (ins[last - 2].OpCode != OpCodes.Ldstr) return false;
        if (!(ins[last - 2].Operand is string s) || s != Marker) return false;
        return true;
    }

    private static void Rewrite(MethodDefinition md, MethodReference dispatchRef)
    {
        MethodBody body = md.Body;
        var il = body.GetILProcessor();
        body.Instructions.Clear();
        body.Variables.Clear();
        body.ExceptionHandlers.Clear();
        body.InitLocals = false;

        // the interpreter's frame keeps the instance in the first argument slot
        bool hasThis = md.HasThis;
        int slots = md.Parameters.Count + (hasThis ? 1 : 0);
        Emit(il, OpCodes.Ldc_I4, slots);
        Emit(il, OpCodes.Newarr, md.Module.TypeSystem.Object);

        int argBase = 0;
        if (hasThis)
        {
            Emit(il, OpCodes.Dup);
            Emit(il, OpCodes.Ldc_I4, 0);
            Emit(il, OpCodes.Ldarg_0);
            Emit(il, OpCodes.Stelem_Ref);
            argBase = 1;
        }

        for (int i = 0; i < md.Parameters.Count; i++)
        {
            ParameterDefinition p = md.Parameters[i];
            Emit(il, OpCodes.Dup);
            Emit(il, OpCodes.Ldc_I4, i + argBase);
            Emit(il, OpCodes.Ldarg, p);
            TypeReference pt = p.ParameterType;
            if (pt.IsByReference)
            {
                TypeReference elem = ((ByReferenceType)pt).ElementType;
                Emit(il, OpCodes.Ldobj, elem);
                if (elem.IsValueType) Emit(il, OpCodes.Box, elem);
            }
            else if (pt.IsValueType)
            {
                Emit(il, OpCodes.Box, pt);
            }
            Emit(il, OpCodes.Stelem_Ref);
        }

        TypeReference ret = md.ReturnType;
        Emit(il, OpCodes.Ldtoken, md);
        if (ret.MetadataType == MetadataType.Void)
        {
            Emit(il, OpCodes.Ldnull);
        }
        else
        {
            Emit(il, OpCodes.Ldtoken, md.Module.ImportReference(ret));
            Emit(il, OpCodes.Call, TypeFromHandle(md.Module));
        }
        Emit(il, OpCodes.Call, dispatchRef);

        if (ret.MetadataType == MetadataType.Void)
        {
            Emit(il, OpCodes.Pop);
        }
        else if (ret.IsValueType)
        {
            Emit(il, OpCodes.Unbox_Any, ret);
        }
        else
        {
            Emit(il, OpCodes.Castclass, ret);
        }
        Emit(il, OpCodes.Ret);
        body.MaxStackSize = 6;
    }

    private static void Emit(ILProcessor il, OpCode op)
    {
        il.Append(il.Create(op));
    }

    private static void Emit(ILProcessor il, OpCode op, int value)
    {
        il.Append(il.Create(op, value));
    }

    private static void Emit(ILProcessor il, OpCode op, TypeReference t)
    {
        il.Append(il.Create(op, il.Body.Method.Module.ImportReference(t)));
    }

    private static void Emit(ILProcessor il, OpCode op, MethodReference m)
    {
        il.Append(il.Create(op, m));
    }

    private static void Emit(ILProcessor il, OpCode op, ParameterDefinition p)
    {
        il.Append(il.Create(op, p));
    }
}
