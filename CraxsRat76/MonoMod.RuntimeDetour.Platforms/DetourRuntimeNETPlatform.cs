using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace MonoMod.RuntimeDetour.Platforms;

public class DetourRuntimeNETPlatform : DetourRuntimeILPlatform
{
	private static readonly object[] _NoArgs = new object[0];

	private static readonly Type _RTDynamicMethod = typeof(DynamicMethod).GetNestedType("RTDynamicMethod", BindingFlags.NonPublic);

	private static readonly FieldInfo _RTDynamicMethod_m_owner = _RTDynamicMethod?.GetField("m_owner", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo _DynamicMethod_m_method = typeof(DynamicMethod).GetField("m_method", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly MethodInfo _DynamicMethod_GetMethodDescriptor = typeof(DynamicMethod).GetMethod("GetMethodDescriptor", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo _RuntimeMethodHandle_m_value = typeof(RuntimeMethodHandle).GetField("m_value", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly MethodInfo _IRuntimeMethodInfo_get_Value = typeof(RuntimeMethodHandle).Assembly.GetType("System.IRuntimeMethodInfo")?.GetMethod("get_Value");

	private static readonly MethodInfo _RuntimeHelpers__CompileMethod = typeof(RuntimeHelpers).GetMethod("_CompileMethod", BindingFlags.Static | BindingFlags.NonPublic) ?? typeof(RuntimeHelpers).GetMethod("CompileMethod", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly bool _RuntimeHelpers__CompileMethod_TakesIntPtr;

	private static readonly bool _RuntimeHelpers__CompileMethod_TakesIRuntimeMethodInfo;

	private static readonly bool _RuntimeHelpers__CompileMethod_TakesRuntimeMethodHandleInternal;

	private static IntPtr ThePreStub;

	public override bool OnMethodCompiledWillBeCalled => false;

	public override event OnMethodCompiledEvent OnMethodCompiled
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override MethodBase GetIdentifiable(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override RuntimeMethodHandle GetMethodHandle(MethodBase method)
	{
		throw new Exception("禁");
	}

	protected override void DisableInlining(MethodBase method, RuntimeMethodHandle handle)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override IntPtr GetFunctionPointer(MethodBase method, RuntimeMethodHandle handle)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private IntPtr NotThePreStub(IntPtr ptrGot, IntPtr ptrParsed, out bool wasPreStub)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DetourRuntimeNETPlatform()
	{
		throw new Exception("禁");
	}

	static DetourRuntimeNETPlatform()
	{
		MethodInfo runtimeHelpers__CompileMethod = _RuntimeHelpers__CompileMethod;
		_RuntimeHelpers__CompileMethod_TakesIntPtr = (((object)runtimeHelpers__CompileMethod != null) ? runtimeHelpers__CompileMethod.GetParameters()[0].ParameterType.FullName : null) == "System.IntPtr";
		MethodInfo runtimeHelpers__CompileMethod2 = _RuntimeHelpers__CompileMethod;
		_RuntimeHelpers__CompileMethod_TakesIRuntimeMethodInfo = (((object)runtimeHelpers__CompileMethod2 != null) ? runtimeHelpers__CompileMethod2.GetParameters()[0].ParameterType.FullName : null) == "System.IRuntimeMethodInfo";
		MethodInfo runtimeHelpers__CompileMethod3 = _RuntimeHelpers__CompileMethod;
		_RuntimeHelpers__CompileMethod_TakesRuntimeMethodHandleInternal = (((object)runtimeHelpers__CompileMethod3 != null) ? runtimeHelpers__CompileMethod3.GetParameters()[0].ParameterType.FullName : null) == "System.RuntimeMethodHandleInternal";
		ThePreStub = IntPtr.Zero;
	}
}
