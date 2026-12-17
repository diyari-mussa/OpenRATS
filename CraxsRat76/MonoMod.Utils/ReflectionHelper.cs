using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text;
using Mono.Cecil;

namespace MonoMod.Utils;

public static class ReflectionHelper
{
	private class CacheFixEntry
	{
		public object Cache;

		public Array Properties;

		public Array Fields;

		public bool NeedsVerify;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public CacheFixEntry()
		{
			throw new Exception("禁");
		}

		static CacheFixEntry()
		{
			NETShieldRT.Execute();
		}
	}

	public static readonly bool IsMono;

	public static readonly bool IsCore;

	private static readonly object[] _NoArgs;

	internal static readonly Dictionary<string, WeakReference> AssemblyCache;

	internal static readonly Dictionary<string, WeakReference[]> AssembliesCache;

	internal static readonly Dictionary<string, WeakReference> ResolveReflectionCache;

	public static readonly byte[] AssemblyHashPrefix;

	public static readonly string AssemblyHashNameTag;

	private const BindingFlags _BindingFlagsAll = (BindingFlags)(-1);

	private static readonly object[] _CacheGetterArgs;

	private static Type t_RuntimeType;

	private static Type t_RuntimeTypeCache;

	private static PropertyInfo p_RuntimeType_Cache;

	private static MethodInfo m_RuntimeTypeCache_GetFieldList;

	private static MethodInfo m_RuntimeTypeCache_GetPropertyList;

	private static Dictionary<Type, FieldInfo> fmap_CerArrayList_array;

	private static readonly ConditionalWeakTable<Type, CacheFixEntry> _CacheFixed;

	private static Type t_RuntimeModule;

	private static PropertyInfo p_RuntimeModule_RuntimeType;

	private static FieldInfo f_RuntimeModule__impl;

	private static MethodInfo m_RuntimeModule_GetGlobalType;

	private static readonly FieldInfo f_SignatureHelper_module;

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static MemberInfo _Cache(string cacheKey, MemberInfo value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Assembly Load(ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Assembly Load(Stream stream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Type GetType(string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ApplyRuntimeHash(this AssemblyNameReference asmRef, Assembly asm)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GetRuntimeHashedFullName(this Assembly asm)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GetRuntimeHashedFullName(this AssemblyNameReference asm)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Type ResolveReflection(this TypeReference mref)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MethodBase ResolveReflection(this MethodReference mref)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static FieldInfo ResolveReflection(this FieldReference mref)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static PropertyInfo ResolveReflection(this PropertyReference mref)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static EventInfo ResolveReflection(this EventReference mref)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MemberInfo ResolveReflection(this MemberReference mref)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static MemberInfo _ResolveReflection(MemberReference mref, Module[] modules)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static SignatureHelper ResolveReflection(this Mono.Cecil.CallSite csite, Module context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static SignatureHelper ResolveReflectionSignature(this IMethodSignature csite, Module context)
	{
		throw new Exception("禁");
	}

	static ReflectionHelper()
	{
		IsMono = Type.GetType("Mono.Runtime") != null || Type.GetType("Mono.RuntimeStructs") != null;
		IsCore = typeof(object).Assembly.GetName().Name == "System.Private.CoreLib";
		_NoArgs = new object[0];
		AssemblyCache = new Dictionary<string, WeakReference>();
		AssembliesCache = new Dictionary<string, WeakReference[]>();
		ResolveReflectionCache = new Dictionary<string, WeakReference>();
		AssemblyHashPrefix = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes("MonoModRefl").Concat(new byte[1]).ToArray();
		AssemblyHashNameTag = "@#";
		_CacheGetterArgs = new object[2] { 0, null };
		t_RuntimeType = typeof(Type).Assembly.GetType("System.RuntimeType");
		t_RuntimeTypeCache = t_RuntimeType?.GetNestedType("RuntimeTypeCache", BindingFlags.Public | BindingFlags.NonPublic);
		p_RuntimeType_Cache = ((t_RuntimeTypeCache == null) ? null : t_RuntimeType?.GetProperty("Cache", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, t_RuntimeTypeCache, Type.EmptyTypes, null));
		m_RuntimeTypeCache_GetFieldList = t_RuntimeTypeCache?.GetMethod("GetFieldList", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		m_RuntimeTypeCache_GetPropertyList = t_RuntimeTypeCache?.GetMethod("GetPropertyList", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		fmap_CerArrayList_array = new Dictionary<Type, FieldInfo>();
		_CacheFixed = new ConditionalWeakTable<Type, CacheFixEntry>();
		t_RuntimeModule = typeof(Module).Assembly.GetType("System.Reflection.RuntimeModule");
		p_RuntimeModule_RuntimeType = typeof(Module).Assembly.GetType("System.Reflection.RuntimeModule")?.GetProperty("RuntimeType", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		f_RuntimeModule__impl = typeof(Module).Assembly.GetType("System.Reflection.RuntimeModule")?.GetField("_impl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		m_RuntimeModule_GetGlobalType = typeof(Module).Assembly.GetType("System.Reflection.RuntimeModule")?.GetMethod("GetGlobalType", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		f_SignatureHelper_module = typeof(SignatureHelper).GetField("m_module", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ?? typeof(SignatureHelper).GetField("module", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void FixReflectionCacheAuto(this Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void FixReflectionCache(this Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _Verify(CacheFixEntry entry, Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Array _GetArray(object cache, MethodInfo getter)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void _FixReflectionCacheOrder<T>(Array orig) where T : MemberInfo
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Type GetModuleType(this Module module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Type GetRealDeclaringType(this MemberInfo member)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.CallSite ImportCallSite(this ModuleDefinition moduleTo, ICallSiteGenerator signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.CallSite ImportCallSite(this ModuleDefinition moduleTo, SignatureHelper signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.CallSite ImportCallSite(this ModuleDefinition moduleTo, Module moduleFrom, int token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.CallSite ImportCallSite(this ModuleDefinition moduleTo, Module moduleFrom, byte[] data)
	{
		throw new Exception("禁");
	}
}
