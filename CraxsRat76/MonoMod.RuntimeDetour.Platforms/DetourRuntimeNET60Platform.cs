using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MonoMod.RuntimeDetour.Platforms;

internal class DetourRuntimeNET60Platform : DetourRuntimeNETCore30Platform
{
	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	private unsafe delegate CorJitResult d_compileMethod_thiscall(IntPtr thisPtr, IntPtr corJitInfo, in CORINFO_METHOD_INFO methodInfo, uint flags, out byte* nativeEntry, out uint nativeSizeOfCode);

	public new static readonly Guid JitVersionGuid = new Guid("5ed35c58-857b-48dd-a818-7c0136dc9f73");

	private d_compileMethod_thiscall our_compileMethod;

	private d_compileMethod_thiscall real_compileMethod;

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected unsafe override CorJitResult InvokeRealCompileMethod(IntPtr thisPtr, IntPtr corJitInfo, in CORINFO_METHOD_INFO methodInfo, uint flags, out byte* nativeEntry, out uint nativeSizeOfCode)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override IntPtr GetCompileMethodHook(IntPtr real)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DetourRuntimeNET60Platform()
	{
		throw new Exception("禁");
	}
}
