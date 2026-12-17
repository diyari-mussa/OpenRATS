using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Security;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace MonoMod.Utils;

public sealed class DynamicMethodDefinition : IDisposable
{
	private enum TokenResolutionMode
	{
		Any,
		Type,
		Method,
		Field
	}

	private static Mono.Cecil.Cil.OpCode[] _CecilOpCodes1X;

	private static Mono.Cecil.Cil.OpCode[] _CecilOpCodes2X;

	internal static readonly bool _IsNewMonoSRE;

	internal static readonly bool _IsOldMonoSRE;

	private static bool _PreferCecil;

	internal static readonly ConstructorInfo c_DebuggableAttribute;

	internal static readonly ConstructorInfo c_UnverifiableCodeAttribute;

	internal static readonly ConstructorInfo c_IgnoresAccessChecksToAttribute;

	internal static readonly Type t__IDMDGenerator;

	internal static readonly Dictionary<string, MonoMod.Utils._IDMDGenerator> _DMDGeneratorCache;

	private MethodDefinition _Definition;

	private ModuleDefinition _Module;

	public string Name;

	public Type OwnerType;

	public bool Debug;

	private Guid GUID;

	private bool _IsDisposed;

	public static bool IsDynamicILAvailable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[Obsolete("Use OriginalMethod instead.")]
	public MethodBase Method
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public MethodBase OriginalMethod
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			throw new Exception("禁");
		}
	}

	public MethodDefinition Definition
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public ModuleDefinition Module
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void _InitCopier()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void _CopyMethodToDefinition()
	{
		throw new Exception("禁");
	}

	static DynamicMethodDefinition()
	{
		_IsNewMonoSRE = ReflectionHelper.IsMono && typeof(DynamicMethod).GetField("il_info", BindingFlags.Instance | BindingFlags.NonPublic) != null;
		_IsOldMonoSRE = ReflectionHelper.IsMono && !_IsNewMonoSRE && typeof(DynamicMethod).GetField("ilgen", BindingFlags.Instance | BindingFlags.NonPublic) != null;
		_PreferCecil = (ReflectionHelper.IsMono && !_IsNewMonoSRE && !_IsOldMonoSRE) || (!ReflectionHelper.IsMono && typeof(ILGenerator).Assembly.GetType("System.Reflection.Emit.DynamicILGenerator")?.GetField("m_scope", BindingFlags.Instance | BindingFlags.NonPublic) == null);
		c_DebuggableAttribute = typeof(DebuggableAttribute).GetConstructor(new Type[1] { typeof(DebuggableAttribute.DebuggingModes) });
		c_UnverifiableCodeAttribute = typeof(UnverifiableCodeAttribute).GetConstructor(new Type[0]);
		c_IgnoresAccessChecksToAttribute = typeof(System.Runtime.CompilerServices.IgnoresAccessChecksToAttribute).GetConstructor(new Type[1] { typeof(string) });
		t__IDMDGenerator = typeof(MonoMod.Utils._IDMDGenerator);
		_DMDGeneratorCache = new Dictionary<string, MonoMod.Utils._IDMDGenerator>();
		_InitCopier();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal DynamicMethodDefinition()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DynamicMethodDefinition(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DynamicMethodDefinition(string name, Type returnType, Type[] parameterTypes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ILProcessor GetILProcessor()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ILGenerator GetILGenerator()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ModuleDefinition _CreateDynModule(string name, Type returnType, Type[] parameterTypes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reload()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodInfo Generate()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodInfo Generate(object context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Dispose()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string GetDumpName(string type)
	{
		throw new Exception("禁");
	}
}
