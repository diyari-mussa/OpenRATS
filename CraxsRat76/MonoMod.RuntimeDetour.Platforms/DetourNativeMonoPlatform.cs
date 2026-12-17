using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using MonoMod.Utils;

namespace MonoMod.RuntimeDetour.Platforms;

internal class DetourNativeMonoPlatform : MonoMod.RuntimeDetour.IDetourNativePlatform
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int d_mono_pagesize();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl, SetLastError = true)]
	private delegate int d_mono_mprotect(IntPtr addr, IntPtr length, int flags);

	[Flags]
	private enum MmapProts
	{
		PROT_READ = 1,
		PROT_WRITE = 2,
		PROT_EXEC = 4,
		PROT_NONE = 0,
		PROT_GROWSDOWN = 0x1000000,
		PROT_GROWSUP = 0x2000000
	}

	private readonly MonoMod.RuntimeDetour.IDetourNativePlatform Inner;

	private readonly long _Pagesize;

	[MonoMod.Utils.DynDllImport("mono", new string[] { })]
	private d_mono_pagesize mono_pagesize;

	[MonoMod.Utils.DynDllImport("mono", new string[] { })]
	private d_mono_mprotect mono_mprotect;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DetourNativeMonoPlatform(MonoMod.RuntimeDetour.IDetourNativePlatform inner, string libmono)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void SetMemPerms(IntPtr start, ulong len, MmapProts prot)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MakeWritable(IntPtr src, uint size)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MakeExecutable(IntPtr src, uint size)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MakeReadWriteExecutable(IntPtr src, uint size)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void FlushICache(IntPtr src, uint size)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MonoMod.RuntimeDetour.NativeDetourData Create(IntPtr from, IntPtr to, byte? type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Free(MonoMod.RuntimeDetour.NativeDetourData detour)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Apply(MonoMod.RuntimeDetour.NativeDetourData detour)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Copy(IntPtr src, IntPtr dst, byte type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IntPtr MemAlloc(uint size)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MemFree(IntPtr ptr)
	{
		throw new Exception("禁");
	}

	static DetourNativeMonoPlatform()
	{
		NETShieldRT.Execute();
	}
}
