using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Runtime.CompilerServices;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;

internal sealed class NETShieldRT
{
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 9810763)]
	public struct __a64data
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1)]
	public struct __a32data
	{
	}

	internal static bool initialized = false;

	internal static IntPtr hLib;

	internal static IntPtr hLib2;

	internal static int clrMajor = Environment.Version.Major;

	internal static object gate = new object();

	internal static object hAsm;

	[MethodImpl(MethodImplOptions.Synchronized | MethodImplOptions.NoInlining)]
	internal static string CheckStringCore(int P_0, int P_1)
	{
		throw new Exception("禁");
	}

	internal static string CheckString(int P_0, int P_1)
	{
		return NETShieldRT.CheckString(P_0, P_1);
	}

	[DllImport("Runtime.dll", EntryPoint = "VMRuntime")]
	private static extern bool CheckRuntime(int P_0);

	[DllImport("Runtime64.dll", EntryPoint = "VMRuntime")]
	private static extern bool CheckRuntime64(int P_0);

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool InitRTCore()
	{
		// The native runtime is the vendor protector's, not ours. When it is absent
		// (open-source build without Runtime64.dll) the reconstructed VM still works,
		// so report "not initialised" instead of throwing out of Execute().
		try
		{
			return CheckRuntime64(0);
		}
		catch (Exception ex)
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"),
				"native runtime unavailable: " + ex.GetType().Name + " (optional)\r\n");
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool InitRT()
	{
		return CheckRuntime(0);
	}

	internal static void Execute()
	{
		if (NETShieldRT.initialized)
		{
			return;
		}
		try
		{
			// Only skip bootstrap when the native runtime really took over. The old
			// code relied on this call throwing (the payload is extracted later, by
			// Initialise) to fall through; now that the call degrades gracefully the
			// fall-through has to be explicit.
			if (NETShieldRT.InitRTCore())
			{
				NETShieldRT.initialized = true;
				return;
			}
		}
		catch
		{
		}
		try
		{
			Initialise();
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"), "initialise ok\r\n");
			Bootstrap();
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"), "bootstrap ok\r\n");
		}
		catch (Exception ex)
		{
			Exception inner = ex;
			while (inner.InnerException != null) { inner = inner.InnerException; }
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"),
				"init fail: " + inner.GetType().Name + ": " + inner.Message + "\r\n" + inner.StackTrace);
			throw;
		}
		try
		{
			int num = NETShieldRT.clrMajor;
			if (IntPtr.Size != 4)
			{
				CheckRuntime64(num);
			}
			else
				CheckRuntime(num);
		}
		catch
		{
		}
		try
		{
			NETShieldRT.initialized = NETShieldRT.InitRTCore();
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"), "initrt ok=" + NETShieldRT.initialized + "\r\n");
		}
		catch (Exception ex)
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"),
				"final: " + ex.GetType().Name + ": " + ex.Message + "\r\n" + ex.StackTrace + "\r\n");
			throw new Exception("NETShieldRT: " + ex);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void Bootstrap()
	{
		// Prefer the VM reconstructed in Craxs_Rat.VM/ so the program runs the code in
		// this repository instead of the shipped protector binary. The decompiled
		// copies carry an underscore prefix (C# identifiers cannot start with a digit);
		// FindType accepts both spellings. craxs.dll is only a fallback, so a defect in
		// the reconstruction degrades to the old behaviour instead of a dead window.
		Assembly own = typeof(NETShieldRT).Assembly;
		string log = Path.Combine(Path.GetTempPath(), "netshield.err");
		if (Environment.GetEnvironmentVariable("CRAXS_VM") != "shipped" &&
			FindType(own, "2A45355C") != null && FindType(own, "07416746") != null)
		{
			try
			{
				File.AppendAllText(log, "vm: reconstructed types from " + own.GetName().Name + "\r\n");
				BootstrapFrom(own, true);
				return;
			}
			catch (Exception ex)
			{
				Exception inner = ex;
				while (inner.InnerException != null) { inner = inner.InnerException; }
				File.AppendAllText(log, "own vm failed: " + inner.GetType().Name + ": " +
					inner.Message + "\r\n" + inner.StackTrace + "\r\nfalling back to craxs.dll\r\n");
			}
		}

		Assembly craxs = null;
		foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
		{
			if (a.GetName().Name == "craxs")
			{
				craxs = a;
				break;
			}
		}
		if (craxs == null)
		{
			craxs = Assembly.LoadFrom(Path.Combine(
				Path.GetDirectoryName(typeof(NETShieldRT).Assembly.Location), "craxs.dll"));
			File.AppendAllText(log, "vm: shipped craxs.dll\r\n");
		}
		BootstrapFrom(craxs, false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void BootstrapFrom(Assembly craxs, bool ownVm)
	{
		BindingFlags any = BindingFlags.Static | BindingFlags.Instance |
			BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

		Type hookType = FindType(craxs, "594D2B27");
		Type pivot = FindType(craxs, "2A45355C");
		Type installer = FindType(craxs, "024A1B1A");
		if (hookType == null || pivot == null || installer == null)
		{
			throw new Exception("craxs bootstrap types missing");
		}

		// 6E22325E::20652A4E() decrypts the VM's string table. Without it the
		// dispatcher NREs inside 5E09453B, so it has to run first.
		Type strings = FindType(craxs, "6E22325E");
		if (strings != null)
		{
			FindMethod(strings, "20652A4E", any).Invoke(null, null);
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"), "strings ready\r\n");
		}

		// 291E6304::20652A4E() is the anti-dump module. It walks this module's PE
		// headers off the HINSTANCE and sets the flag the dispatcher verifies
		// (otherwise every call fails with "Anti Dump not running!").
		Type antdump = FindType(craxs, "291E6304");
		if (antdump != null)
		{
			FindMethod(antdump, "20652A4E", any).Invoke(null, null);
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"), "antidump armed\r\n");
		}

		// 024A1B1A::20652A4E(Version) installs the NETShield JIT hook. It only has a
		// purpose while the virtualized bodies are still stubs that the hook has to
		// redirect. With the reconstructed VM in Craxs_Rat.VM/ the bodies are ordinary
		// IL and every call goes through NETShieldRT.Dispatch, so there is nothing to
		// patch and the installer's native writes are skipped.
		if (ownVm)
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"), "jithook skipped (reconstructed VM)\r\n");
		}
		else
		{
			try
			{
				FindMethod(installer, "20652A4E", any).Invoke(null, new object[] { Environment.Version });
			}
			catch (Exception ex)
			{
				File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"),
					"jithook fail: " + ex.GetType().Name + ": " + ex.Message + "\r\n");
			}
		}

		// 07416746 keys its body table by Module via 2A45355C::6D437619. The
		// original path fills that from Assembly.GetExecutingAssembly(), which
		// here is CraxsRat.exe, so bind it to the craxs module instead.
		FieldInfo module = FindField(pivot, "6D437619", any);
		if (module != null && module.GetValue(null) == null)
		{
			module.SetValue(null, typeof(NETShieldRT).Module);
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"), "module bound=" + (module.GetValue(null) == null ? "fail" : "ok") + "\r\n");
		}

		// 594D2B27::3A000B78 = new 594D2B27(2A45355C::4256135E, ldftn 19623423)
		// The decompiled 594D2B27 is a bare delegate type with no static field and no
		// consumers, so this wiring only exists for the shipped craxs.dll. Everything
		// below therefore has to tolerate a missing field instead of dereferencing it.
		object instance = null;
		FieldInfo target = FindField(pivot, "4256135E", any);
		if (target != null)
		{
			instance = target.GetValue(null);
			if (instance == null)
			{
				instance = Activator.CreateInstance(pivot, true);
				target.SetValue(null, instance);
			}
		}
		if (instance == null)
		{
			instance = Activator.CreateInstance(pivot, true);
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"),
				"pivot instance created without static slot\r\n");
		}

		MethodInfo method = FindMethod(pivot, "19623423", any, new Type[] { typeof(object[]), typeof(RuntimeMethodHandle) });
		FieldInfo hookField = FindField(hookType, "3A000B78", any);
		if (hookField != null && method != null)
		{
			Delegate del = Delegate.CreateDelegate(hookType, instance, method, false);
			hookField.SetValue(null, del);
		}
		else if (hookField == null)
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"),
				"hook field 3A000B78 absent (reconstructed delegate type) - not needed, dispatch wired directly\r\n");
		}
		File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"), "bootstrap wired\r\n");

		// entry point used by the rewritten stub bodies
		MethodInfo interpret = FindMethod(pivot, "19623423", any, new Type[] { typeof(object[]), typeof(RuntimeMethodHandle) });
		if (interpret != null)
		{
			dispatch = (Func<object[], RuntimeMethodHandle, object>)Delegate.CreateDelegate(
				typeof(Func<object[], RuntimeMethodHandle, object>), instance, interpret);
		}

		RemapBodyTable(craxs, pivot, instance);
	}

	// The NETShield body table stores the *original* MethodDef tokens of the
	// image it was built from. Recompiling relaid out the metadata tables, so
	// those tokens now address unrelated methods and every virtualized body
	// lookup throws KeyNotFoundException. Re-key the table by method identity
	// (declaring type, name, arity, static-ness, signature) instead.
	// The reconstructed copies in Craxs_Rat.VM/ carry a leading underscore because
	// the original identifiers begin with a digit. craxs.dll keeps the originals,
	// so every member lookup has to accept both spellings.
	private static FieldInfo FindField(Type t, string name, BindingFlags f)
	{
		if (t == null) return null;
		return t.GetField(name, f) ?? t.GetField("_" + name, f);
	}

	private static MethodInfo FindMethod(Type t, string name, BindingFlags f)
	{
		if (t == null) return null;
		return t.GetMethod(name, f) ?? t.GetMethod("_" + name, f);
	}

	private static MethodInfo FindMethod(Type t, string name, BindingFlags f, Type[] signature)
	{
		if (t == null) return null;
		return t.GetMethod(name, f, null, signature, null) ??
			t.GetMethod("_" + name, f, null, signature, null);
	}

	// The reconstructed copies in Craxs_Rat.VM/ carry a leading underscore because
	// the original identifiers begin with a digit. craxs.dll keeps the originals.
	internal static Type FindType(Assembly asm, string name)
	{
		Type t = asm.GetType(name);
		if (t != null) return t;
		return asm.GetType("_" + name);
	}

	internal static void RemapBodyTable(Assembly craxs, Type pivot, object instance)
	{
		string log = Path.Combine(Path.GetTempPath(), "netshield.err");
		try
		{
			BindingFlags any = BindingFlags.Static | BindingFlags.Instance |
				BindingFlags.Public | BindingFlags.NonPublic;

			object table = FindMethod(pivot, "532E0B78", any).Invoke(instance, null);
			if (table == null)
			{
				File.AppendAllText(log, "remap: no body table\r\n");
				return;
			}
			// 07416746::29576F1C is the token -> body map. The reconstructed copy names
			// it _29576F1C, so it has to go through FindField like every other lookup.
			FieldInfo dictField = FindField(table.GetType(), "29576F1C", any);
			if (dictField == null)
			{
				File.AppendAllText(log, "remap: body table field 29576F1C not found on " +
					table.GetType().Name + "\r\n");
				return;
			}
			System.Collections.IDictionary dict =
				(System.Collections.IDictionary)dictField.GetValue(table);
			List<string> keys = ReadKeys();
			if (keys == null || dict == null || dict.Count != keys.Count)
			{
				File.AppendAllText(log, "remap: shape mismatch keys=" +
					(keys == null ? -1 : keys.Count) + " table=" +
					(dict == null ? -1 : dict.Count) + "\r\n");
				return;
			}

			// body ordinals follow the table's insertion order
			List<object> bodies = new List<object>(dict.Count);
			foreach (System.Collections.DictionaryEntry e in dict)
			{
				bodies.Add(e.Value);
			}

			Dictionary<string, MethodBase> byKey = new Dictionary<string, MethodBase>();
			Type[] types;
			try
			{
				types = typeof(NETShieldRT).Assembly.GetTypes();
			}
			catch (ReflectionTypeLoadException rtle)
			{
				types = rtle.Types;
			}
			foreach (Type t in types)
			{
				if (t == null) continue;
				MethodBase[] methods;
				try
				{
					List<MethodBase> all = new List<MethodBase>(
						t.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance |
							BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
					all.AddRange(t.GetConstructors(BindingFlags.DeclaredOnly | BindingFlags.Instance |
						BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
					ConstructorInfo cctor = t.TypeInitializer;
					if (cctor != null)
					{
						all.Add(cctor);
					}
					methods = all.ToArray();
				}
				catch
				{
					continue;
				}
				foreach (MethodBase m in methods)
				{
					string k = Identity(m);
					if (!byKey.ContainsKey(k))
					{
						byKey.Add(k, m);
					}
				}
			}

			int resolved = 0;
			List<string> missing = new List<string>();
			dict.Clear();
			for (int i = 0; i < keys.Count; i++)
			{
				MethodBase target;
				if (byKey.TryGetValue(keys[i], out target))
				{
					dict[target] = bodies[i];
					resolved++;
				}
				else
				{
					missing.Add(keys[i]);
				}
			}
			File.AppendAllText(log, "remap: resolved " + resolved + "/" + keys.Count +
				", unresolved " + missing.Count + "\r\n");
			if (missing.Count > 0)
			{
				File.AppendAllText(log, "remap: unresolved sample: " +
					string.Join(" | ", missing.GetRange(0, Math.Min(8, missing.Count))) + "\r\n");
			}

			ResolveBodies(table, craxs, bodies);
		}
		catch (Exception ex)
		{
			Exception inner = ex;
			while (inner.InnerException != null) inner = inner.InnerException;
			File.AppendAllText(log, "remap FAIL " + inner.GetType().Name + ": " +
				inner.Message + "\r\n" + inner.StackTrace + "\r\n");
		}
	}

	// The payload names every method, field and type it calls by the *original*
	// image's metadata token. 44054A6D and 6E503F61 resolve those tokens lazily
	// and cache the answer, so pre-populating the caches is equivalent to
	// translating the whole payload: the original resolve never runs.
	internal static void ResolveBodies(object table, Assembly craxs, List<object> bodies)
	{
		string log = Path.Combine(Path.GetTempPath(), "netshield.err");
		try
		{
			BindingFlags any = BindingFlags.Static | BindingFlags.Instance |
				BindingFlags.Public | BindingFlags.NonPublic;
			// Both spellings: craxs.dll keeps 44054A6D while the reconstructed copy in
			// Craxs_Rat.VM/ is _44054A6D. A raw GetType here silently disabled all the
			// member pre-resolution on the open-source path.
			Type memberType = FindType(craxs, "44054A6D");
			Type sigType = FindType(craxs, "6E503F61");
			Type decType = FindType(craxs, "7563060A");
			if (memberType == null || sigType == null || decType == null)
			{
				File.AppendAllText(log, "resolve: craxs runtime types missing\r\n");
				return;
			}
			MethodInfo decrypt = FindMethod(decType, "06576F31", any,
				new Type[] { typeof(int), typeof(double) });
			if (decrypt == null)
			{
				File.AppendAllText(log, "resolve: decryptor missing\r\n");
				return;
			}

			FieldInfo fPacked = FindField(memberType, "1012592C", any);
			FieldInfo fKey = FindField(memberType, "1E6C4E57", any);
			FieldInfo fMember = FindField(memberType, "6F133B67", any);
			FieldInfo fSigInts = FindField(sigType, "43172876", any);
			FieldInfo fSigKeys = FindField(sigType, "6A180B4E", any);
			FieldInfo fRetInt = FindField(sigType, "69080E2B", any);
			FieldInfo fRetKey = FindField(sigType, "624B5F2F", any);
			FieldInfo fSigTypes = FindField(sigType, "194B2A66", any);
			FieldInfo fRetType = FindField(sigType, "1A5E734F", any);

			// member table
			System.Collections.IDictionary members = (System.Collections.IDictionary)
				FindField(table.GetType(), "30426647", any).GetValue(table);
			int okMembers = 0, badMembers = 0;
			List<string> memberMisses = new List<string>();
			List<string> allMisses = new List<string>();
			if (members != null)
			{
				foreach (object v in members.Values)
				{
					if (v == null) continue;
					int token = TokenOf(decrypt, fPacked, fKey, v);
					string id = IdOf(token);
					object resolved = id == null ? null : ResolveByIdentity(id);
					if (resolved != null)
					{
						fMember.SetValue(v, resolved);
						okMembers++;
					}
					else
					{
						badMembers++;
						allMisses.Add("0x" + token.ToString("x8") + "\t" + (id ?? "?"));
					}
				}
			}

			// per-body signature and return types
			int okSigs = 0, badSigs = 0, okRets = 0, badRets = 0;
			List<string> sigMisses = new List<string>();
			foreach (object body in bodies)
			{
				object sig = FindMethod(body.GetType(), "14630203", any).Invoke(body, null);
				if (sig == null) continue;

				int[] packed = (int[])fSigInts.GetValue(sig);
				double[] keys = (double[])fSigKeys.GetValue(sig);
				Type[] types = new Type[packed.Length];
				bool ok = true;
				for (int i = 0; i < packed.Length; i++)
				{
					int token = (int)decrypt.Invoke(null, new object[] { packed[i], keys[i] });
					string id = IdOf(token);
					types[i] = id == null ? null : ResolveByIdentity(id) as Type;
					if (types[i] == null)
					{
						ok = false;
						if (sigMisses.Count < 8)
						{
							sigMisses.Add("0x" + token.ToString("x8") + "=" + (id ?? "?"));
						}
					}
				}
				if (ok) { fSigTypes.SetValue(sig, types); okSigs++; } else badSigs++;

				int retToken = TokenOf(decrypt, fRetInt, fRetKey, sig, true);
				string retId = IdOf(retToken);
				Type retType = retId == null ? null : ResolveByIdentity(retId) as Type;
				if (retType != null) { fRetType.SetValue(sig, retType); okRets++; } else badRets++;
			}

			File.AppendAllText(log, "resolve: members " + okMembers + "/" + (okMembers + badMembers) +
				", signatures " + okSigs + "/" + (okSigs + badSigs) +
				", returns " + okRets + "/" + (okRets + badRets) + "\r\n");
			if (memberMisses.Count > 0)
			{
				File.AppendAllText(log, "resolve: member misses: " +
					string.Join(" | ", memberMisses.ToArray()) + "\r\n");
			}
			try
			{
				File.WriteAllLines(Path.Combine(Path.GetTempPath(), "vmmiss.txt"), allMisses);
			}
			catch { }
			if (sigMisses.Count > 0)
			{
				File.AppendAllText(log, "resolve: signature misses: " +
					string.Join(" | ", sigMisses.ToArray()) + "\r\n");
			}
		}
		catch (Exception ex)
		{
			Exception inner = ex;
			while (inner.InnerException != null) inner = inner.InnerException;
			File.AppendAllText(log, "resolve FAIL " + inner.GetType().Name + ": " +
				inner.Message + "\r\n" + inner.StackTrace + "\r\n");
		}
	}

	private static int TokenOf(MethodInfo decrypt, FieldInfo packedField, FieldInfo keyField, object o)
	{
		return TokenOf(decrypt, packedField, keyField, o, true);
	}

	// the signature holder keeps its two fields directly on the instance, the
	// member holder on the value object; both are (int, double) pairs
	private static int TokenOf(MethodInfo decrypt, FieldInfo packedField, FieldInfo keyField,
		object o, bool direct)
	{
		int packed = (int)packedField.GetValue(o);
		double key = (double)keyField.GetValue(o);
		return (int)decrypt.Invoke(null, new object[] { packed, key });
	}

	private static Dictionary<int, string> memberIds;

	private static string IdOf(int token)
	{
		if (memberIds == null)
		{
			memberIds = new Dictionary<int, string>();
			Stream s = null;
			foreach (string n in typeof(NETShieldRT).Assembly.GetManifestResourceNames())
			{
				if (n.EndsWith("vmmembers.bin"))
				{
					s = typeof(NETShieldRT).Assembly.GetManifestResourceStream(n);
					break;
				}
			}
			if (s != null)
			{
				using (s)
				using (BinaryReader br = new BinaryReader(s))
				{
					int count = br.ReadInt32();
					for (int i = 0; i < count; i++)
					{
						int tok = br.ReadInt32();
						int len = br.ReadInt32();
						memberIds[tok] = Encoding.UTF8.GetString(br.ReadBytes(len));
					}
				}
			}
		}
		string id;
		return memberIds.TryGetValue(token, out id) ? id : null;
	}

	private static Dictionary<string, Type> typeIndex;
	private static bool referencedLoaded;

	internal static Type FindType(string normalisedName)
	{
		if (normalisedName == null || normalisedName.Length == 0) return null;
		if (typeIndex == null) BuildTypeIndex();
		Type t;
		if (typeIndex.TryGetValue(normalisedName, out t)) return t;

		// constructed arrays, byrefs and pointers
		if (normalisedName.EndsWith("[]"))
		{
			Type elem = FindType(normalisedName.Substring(0, normalisedName.Length - 2));
			return elem == null ? null : elem.MakeArrayType();
		}
		if (normalisedName.EndsWith("&"))
		{
			Type elem = FindType(normalisedName.Substring(0, normalisedName.Length - 1));
			return elem == null ? null : elem.MakeByRefType();
		}
		if (normalisedName.EndsWith("*"))
		{
			Type elem = FindType(normalisedName.Substring(0, normalisedName.Length - 1));
			return elem == null ? null : elem.MakePointerType();
		}
		// constructed generic: def<arg,arg>
		int open = normalisedName.IndexOf('<');
		if (open > 0 && normalisedName.EndsWith(">"))
		{
			string defName = normalisedName.Substring(0, open);
			string inner = normalisedName.Substring(open + 1, normalisedName.Length - open - 2);
			string[] parts = SplitTopLevel(inner);
			Type def = FindType(defName);
			if (def == null) return null;
			Type[] args = new Type[parts.Length];
			for (int i = 0; i < parts.Length; i++)
			{
				args[i] = FindType(parts[i]);
				if (args[i] == null) return null;
			}
			try { return def.MakeGenericType(args); }
			catch { return null; }
		}

		if (!referencedLoaded)
		{
			referencedLoaded = true;
			foreach (AssemblyName an in typeof(NETShieldRT).Assembly.GetReferencedAssemblies())
			{
				try { Assembly.Load(an); } catch { }
			}
			BuildTypeIndex();
		}
		return typeIndex.TryGetValue(normalisedName, out t) ? t : null;
	}

	private static string[] SplitTopLevel(string s)
	{
		List<string> parts = new List<string>();
		int depth = 0, start = 0;
		for (int i = 0; i < s.Length; i++)
		{
			char c = s[i];
			if (c == '<') depth++;
			else if (c == '>') depth--;
			else if (c == ',' && depth == 0)
			{
				parts.Add(s.Substring(start, i - start));
				start = i + 1;
			}
		}
		parts.Add(s.Substring(start));
		return parts.ToArray();
	}

	private static void BuildTypeIndex()
	{
		Dictionary<string, Type> index = new Dictionary<string, Type>();
		Assembly[] loaded = AppDomain.CurrentDomain.GetAssemblies();
		List<Assembly> order = new List<Assembly>();
		order.Add(typeof(NETShieldRT).Assembly);
		foreach (Assembly a in loaded)
		{
			if (!a.IsDynamic && a != order[0]) order.Add(a);
		}
		foreach (Assembly a in order)
		{
			Type[] types;
			try { types = a.GetTypes(); }
			catch (ReflectionTypeLoadException rtle) { types = rtle.Types; }
			catch { continue; }
			foreach (Type t in types)
			{
				if (t == null) continue;
				string k = MemberNorm(t.FullName);
				if (!index.ContainsKey(k)) index[k] = t;
			}
		}
		typeIndex = index;
	}

	private static Dictionary<Type, Dictionary<string, MemberInfo>> memberIndex;

	private static MemberInfo ResolveByIdentity(string id)
	{
		if (id == null || id.Length == 0) return null;
		int sep = id.IndexOf('|');
		if (sep < 0) return null;
		string kind = id.Substring(0, sep);
		if (kind == "T")
		{
			return FindType(id.Substring(sep + 1));
		}
		string[] parts = id.Split('|');
		if (parts.Length < 3) return null;
		Type decl = FindType(parts[1]);
		if (decl == null) return null;
		Dictionary<string, MemberInfo> map = MembersOf(decl);
		MemberInfo mi;
		return map.TryGetValue(id, out mi) ? mi : null;
	}

	private static Dictionary<string, MemberInfo> MembersOf(Type t)
	{
		if (memberIndex == null) memberIndex = new Dictionary<Type, Dictionary<string, MemberInfo>>();
		Dictionary<string, MemberInfo> map;
		if (memberIndex.TryGetValue(t, out map)) return map;

		map = new Dictionary<string, MemberInfo>();
		BindingFlags f = BindingFlags.DeclaredOnly | BindingFlags.Instance |
			BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
		List<MemberInfo> all = new List<MemberInfo>();
		try
		{
			all.AddRange(t.GetMethods(f));
			all.AddRange(t.GetConstructors(f));
			all.AddRange(t.GetFields(f));
			all.AddRange(t.GetProperties(f));
			all.AddRange(t.GetEvents(f));
			ConstructorInfo cctor = t.TypeInitializer;
			if (cctor != null) all.Add(cctor);
		}
		catch { }
		foreach (MemberInfo m in all)
		{
			string k = MemberKey(m);
			if (k != null && !map.ContainsKey(k)) map.Add(k, m);

			// VB auto-properties decompile to a C# property plus a
			// <Name>k__BackingField. The payload still names the original field.
			FieldInfo backed = m as FieldInfo;
			if (backed != null)
			{
				string n = backed.Name;
				if (n.Length > 18 && n[0] == '<' && n.EndsWith(">k__BackingField"))
				{
					string alias = "F|" + MemberTypeKey(t) + "|" +
						n.Substring(1, n.Length - 18) + "|" + MemberTypeKey(backed.FieldType);
					if (!map.ContainsKey(alias)) map.Add(alias, m);
				}
			}
		}

		// Member references against a constructed generic carry the *definition's*
		// signature (!0), while reflection reports the substituted types. Key both.
		if (t.IsGenericType && !t.IsGenericTypeDefinition)
		{
			try { AddOpenGenericKeys(map, t); }
			catch { }
		}

		memberIndex[t] = map;
		return map;
	}

	private static void AddOpenGenericKeys(Dictionary<string, MemberInfo> map, Type constructed)
	{
		Type def = constructed.GetGenericTypeDefinition();
		string decl = MemberTypeKey(constructed);
		string defDecl = MemberTypeKey(def);
		BindingFlags f = BindingFlags.DeclaredOnly | BindingFlags.Instance |
			BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

		List<MemberInfo> built = new List<MemberInfo>();
		List<MemberInfo> open = new List<MemberInfo>();
		built.AddRange(constructed.GetMethods(f));
		open.AddRange(def.GetMethods(f));
		built.AddRange(constructed.GetConstructors(f));
		open.AddRange(def.GetConstructors(f));
		built.AddRange(constructed.GetFields(f));
		open.AddRange(def.GetFields(f));
		built.AddRange(constructed.GetProperties(f));
		open.AddRange(def.GetProperties(f));

		for (int i = 0; i < built.Count && i < open.Count; i++)
		{
			string ko = MemberKey(open[i]);
			if (ko == null) continue;
			int a = ko.IndexOf('|');
			int b = ko.IndexOf('|', a + 1);
			if (a < 0 || b < 0) continue;
			if (ko.Substring(a + 1, b - a - 1) != defDecl) continue;
			string hybrid = ko.Substring(0, a + 1) + decl + ko.Substring(b);
			if (!map.ContainsKey(hybrid)) map.Add(hybrid, built[i]);
		}
	}

	// mirrors the offline Cecil identity grammar exactly
	internal static string MemberKey(MemberInfo m)
	{
		Type asType = m as Type;
		if (asType != null) return "T|" + MemberTypeKey(asType);

		MethodBase mb = m as MethodBase;
		if (mb != null)
		{
			ParameterInfo[] ps = mb.GetParameters();
			string[] pn = new string[ps.Length];
			for (int i = 0; i < ps.Length; i++) pn[i] = MemberTypeKey(ps[i].ParameterType);
			MethodInfo mi = mb as MethodInfo;
			string ret = mi != null ? MemberTypeKey(mi.ReturnType) : "System.Void";
			return "M|" + MemberTypeKey(mb.DeclaringType) +
				"|" + mb.Name.TrimStart('_') +
				"|" + (mb.IsGenericMethod ? mb.GetGenericArguments().Length : 0) +
				"|" + (mb.IsStatic ? "static" : "instance") +
				"|" + string.Join(";", pn) + "|" + ret;
		}

		FieldInfo fi = m as FieldInfo;
		if (fi != null)
		{
			return "F|" + MemberTypeKey(fi.DeclaringType) +
				"|" + fi.Name.TrimStart('_') + "|" + MemberTypeKey(fi.FieldType);
		}

		PropertyInfo pi = m as PropertyInfo;
		if (pi != null)
		{
			ParameterInfo[] ps = pi.GetIndexParameters();
			string[] pn = new string[ps.Length];
			for (int i = 0; i < ps.Length; i++) pn[i] = MemberTypeKey(ps[i].ParameterType);
			return "P|" + MemberTypeKey(pi.DeclaringType) +
				"|" + pi.Name.TrimStart('_') + "|" + string.Join(";", pn) +
				"|" + MemberTypeKey(pi.PropertyType);
		}

		EventInfo ei = m as EventInfo;
		if (ei != null)
		{
			return "E|" + MemberTypeKey(ei.DeclaringType) +
				"|" + ei.Name.TrimStart('_') + "|" + MemberTypeKey(ei.EventHandlerType);
		}
		return null;
	}

	internal static string MemberTypeKey(Type t)
	{
		if (t == null) return "";
		if (t.IsByRef) return MemberTypeKey(t.GetElementType()) + "&";
		if (t.IsPointer) return MemberTypeKey(t.GetElementType()) + "*";
		if (t.IsArray) return MemberTypeKey(t.GetElementType()) + "[]";
		if (t.IsGenericParameter) return "!" + t.GenericParameterPosition;
		if (t.IsGenericType && !t.IsGenericTypeDefinition)
		{
			Type[] ga = t.GetGenericArguments();
			string[] args = new string[ga.Length];
			for (int i = 0; i < args.Length; i++) args[i] = MemberTypeKey(ga[i]);
			return MemberNorm(t.GetGenericTypeDefinition().FullName) + "<" + string.Join(",", args) + ">";
		}
		return MemberNorm(t.FullName ?? t.Name);
	}

	private static string MemberNorm(string s)
	{
		if (s == null) return "";
		StringBuilder sb = new StringBuilder(s.Length);
		for (int i = 0; i < s.Length; i++)
		{
			if (s[i] == '_' && i + 5 < s.Length && Uri.IsHexDigit(s[i + 1]) &&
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

	private static List<string> ReadKeys()
	{		Stream s = null;
		foreach (string n in typeof(NETShieldRT).Assembly.GetManifestResourceNames())
		{
			if (n.EndsWith("vmmap.bin"))
			{
				s = typeof(NETShieldRT).Assembly.GetManifestResourceStream(n);
				break;
			}
		}
		if (s == null)
		{
			return null;
		}
		using (s)
		using (BinaryReader br = new BinaryReader(s))
		{
			int count = br.ReadInt32();
			List<string> keys = new List<string>(count);
			for (int i = 0; i < count; i++)
			{
				int len = br.ReadInt32();
				keys.Add(Encoding.UTF8.GetString(br.ReadBytes(len)));
			}
			return keys;
		}
	}

	// Mirrors the offline Cecil-based identity format exactly.
	internal static string TypeKey(Type t)
	{
		if (t == null) return "";
		if (t.IsByRef) return TypeKey(t.GetElementType()) + "&";
		if (t.IsPointer) return TypeKey(t.GetElementType()) + "*";
		if (t.IsArray) return TypeKey(t.GetElementType()) + "[]";
		if (t.IsGenericParameter) return "!" + t.GenericParameterPosition;
		if (t.IsGenericType && !t.IsGenericTypeDefinition)
		{
			string[] args = new string[t.GetGenericArguments().Length];
			for (int i = 0; i < args.Length; i++)
			{
				args[i] = TypeKey(t.GetGenericArguments()[i]);
			}
			return Normalise(t.GetGenericTypeDefinition().FullName) + "<" +
				string.Join(",", args) + ">";
		}
		return Normalise(t.FullName ?? t.Name);
	}

	// reflection escapes IL-illegal characters as _XXXX, '/' separates nested
	// types, and the decompiler prefixes identifiers that start with a digit.
	private static string Normalise(string s)
	{
		if (s == null) return "";
		StringBuilder sb = new StringBuilder(s.Length);
		for (int i = 0; i < s.Length; i++)
		{
			if (s[i] == '_' && i + 5 < s.Length &&
				Uri.IsHexDigit(s[i + 1]) && Uri.IsHexDigit(s[i + 2]) &&
				Uri.IsHexDigit(s[i + 3]) && Uri.IsHexDigit(s[i + 4]) &&
				s[i + 1] != '_')
			{
				sb.Append((char)Convert.ToInt32(s.Substring(i + 1, 4), 16));
				i += 4;
				continue;
			}
			sb.Append(s[i] == '/' ? '.' : s[i]);
		}
		string[] parts = sb.ToString().Split('.');
		for (int i = 0; i < parts.Length; i++)
		{
			parts[i] = parts[i].TrimStart('_');
		}
		return string.Join(".", parts);
	}

	internal static string Identity(MethodBase m)
	{
		ParameterInfo[] ps = m.GetParameters();
		string[] pn = new string[ps.Length];
		for (int i = 0; i < ps.Length; i++)
		{
			pn[i] = TypeKey(ps[i].ParameterType);
		}
		string decl = Normalise(m.DeclaringType == null ? "" : m.DeclaringType.FullName);
		string name = m.Name.TrimStart('_');
		int arity = m.IsGenericMethod ? m.GetGenericArguments().Length : 0;
		return decl + "::" + name + "/" + arity + "/" +
			(m.IsStatic ? "static" : "instance") + "(" + string.Join(";", pn) + "):" +
			TypeKey((m as MethodInfo) != null ? ((MethodInfo)m).ReturnType : typeof(void));
	}

	internal static Func<object[], RuntimeMethodHandle, object> dispatch;

	// Called by every rewritten stub body. The original protection reached this
	// entry point through a JIT hook; rewriting the stubs at IL level removes
	// the dependency on that hook entirely.
	// Variant used by the rewritten stubs: when the payload simply has no body for
	// a method (compiler-generated state machine machinery mostly), degrade to a
	// default value instead of tearing the process down.
	internal static object Dispatch(object[] args, RuntimeMethodHandle handle, Type returnType)
	{
		try
		{
			return Dispatch(args, handle);
		}
		catch (KeyNotFoundException ex)
		{
			missingBodies++;
			if (missingBodies <= 20)
			{
				File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"),
					"dispatch MISSING body #" + missingBodies + ": " + Describe(handle) + "\r\n");
			}
			if (returnType == null || returnType == typeof(void)) return null;
			return returnType.IsValueType ? Activator.CreateInstance(returnType) : null;
		}
	}

	private static int missingBodies;

	private static string Describe(RuntimeMethodHandle handle)
	{
		try { return MethodBase.GetMethodFromHandle(handle).ToString(); }
		catch { return "handle " + handle.Value; }
	}

	internal static object Dispatch(object[] args, RuntimeMethodHandle handle)
	{
		Func<object[], RuntimeMethodHandle, object> d = dispatch;
		if (d == null)
		{
			Execute();
			d = dispatch;
			if (d == null)
			{
				throw new InvalidOperationException("NETShield dispatch is not initialised");
			}
		}
		try
		{
			return d(args, handle);
		}
		catch (Exception ex)
		{
			Exception inner = ex;
			while (inner.InnerException != null) inner = inner.InnerException;
			string who;
			try { who = MethodBase.GetMethodFromHandle(handle).ToString(); }
			catch { who = "handle " + handle.Value; }
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"),
				"dispatch EXC " + who + ": " + inner.GetType().Name + ": " +
				inner.Message + "\r\n" + (inner.StackTrace ?? "") + "\r\n");
			throw;
		}
	}

	internal static void Initialise()
	{
		byte[] array;
		Stream stream = null;
		foreach (string n in typeof(NETShieldRT).Assembly.GetManifestResourceNames())
		{
			if (n.EndsWith("Runtime64.dll"))
			{
				stream = typeof(NETShieldRT).Assembly.GetManifestResourceStream(n);
				break;
			}
		}
		using (stream)
		{
			if (stream == null)
			{
				// The vendor native runtime is not part of an open-source build: the
				// reconstructed VM in Craxs_Rat.VM/ does not use it, and the only caller
				// of the native entry point is the shipped protector path, which is
				// already wrapped in a try/catch. Its absence must not abort startup.
				File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"),
					"Runtime64 payload absent (optional)\r\n");
				return;
			}
			array = new byte[stream.Length];
			int read = 0;
			while (read < array.Length)
			{
				int chunk = stream.Read(array, read, array.Length - read);
				if (chunk <= 0)
				{
					break;
				}
				read += chunk;
			}
			if (read != array.Length)
			{
				throw new Exception("short payload read: " + read + "/" + array.Length);
			}
		}
		// unique folder per payload build so a stale unpack can never be reused
		string folder = "DN0000000066B686F0_" + array.Length.ToString("x");
		string path = Path.Combine(Path.GetTempPath(), folder, "Runtime64.dll");
		for (int attempt = 0; attempt < 100; attempt++)
		{
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(path));
				if (!File.Exists(path) || new FileInfo(path).Length != array.Length)
				{
					File.WriteAllBytes(path, array);
				}
				IntPtr h = LoadLibrary(path);
				if (h != IntPtr.Zero)
				{
					return;
				}
				File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"),
					"load: " + path + " size=" + array.Length + " err=" +
					Marshal.GetLastWin32Error() + "\r\n");
			}
			catch (Exception ex)
			{
				File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"),
					"write: " + ex.GetType().Name + " " + ex.Message + "\r\n");
			}
			Thread.Sleep(60);
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern IntPtr LoadLibrary(string P_0);

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object a(object P_0, object P_1, object P_2, int P_3, IntPtr P_4, int P_5)
	{
		throw new Exception("禁");
	}
}
