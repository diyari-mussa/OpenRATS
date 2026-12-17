using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MonoMod.RuntimeDetour.Platforms;

public class DetourRuntimeNETCorePlatform : DetourRuntimeNETPlatform
{
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr d_getJit();

	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	private delegate void d_getVersionIdentifier(IntPtr thisPtr, out Guid versionIdentifier);

	private static d_getJit getJit;

	private static bool isNet5Jit;

	private const int vtableIndex_ICorJitCompiler_getVersionIdentifier = 4;

	private const int vtableIndex_ICorJitCompiler_getVersionIdentifier_net5 = 2;

	protected virtual int VTableIndex_ICorJitCompiler_compileMethod => 0;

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
	public DetourRuntimeNETCorePlatform()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static IntPtr GetJitObject()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static Guid GetJitGuid(IntPtr jit)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected unsafe static IntPtr* GetVTableEntry(IntPtr @object, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static IntPtr ReadObjectVTable(IntPtr @object, int index)
	{
		throw new Exception("禁");
	}

	protected override void DisableInlining(MethodBase method, RuntimeMethodHandle handle)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void InstallJitHooks(IntPtr jitObject)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void JitHookCore(RuntimeTypeHandle declaringType, RuntimeMethodHandle methodHandle, IntPtr methodBodyStart, ulong methodBodySize, RuntimeTypeHandle[] genericClassArguments, RuntimeTypeHandle[] genericMethodArguments)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static DetourRuntimeNETCorePlatform Create()
	{
		throw new Exception("禁");
	}

	static DetourRuntimeNETCorePlatform()
	{
		NETShieldRT.Execute();
	}
}
