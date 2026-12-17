using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MonoMod.RuntimeDetour.Platforms;

internal class DetourNativeARMPlatform : MonoMod.RuntimeDetour.IDetourNativePlatform
{
	public enum DetourType : byte
	{
		Thumb,
		ThumbBX,
		AArch32,
		AArch32BX,
		AArch64
	}

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int d_flushicache(IntPtr code, ulong size);

	private static readonly uint[] DetourSizes = new uint[5] { 8u, 12u, 8u, 12u, 16u };

	public bool ShouldFlushICache;

	private readonly byte[] _FlushCache32;

	private readonly byte[] _FlushCache64;

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static DetourType GetDetourType(IntPtr from, IntPtr to)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MonoMod.RuntimeDetour.NativeDetourData Create(IntPtr from, IntPtr to, byte? type)
	{
		throw new Exception("禁");
	}

	public void Free(MonoMod.RuntimeDetour.NativeDetourData detour)
	{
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

	public void MakeWritable(IntPtr src, uint size)
	{
	}

	public void MakeExecutable(IntPtr src, uint size)
	{
	}

	public void MakeReadWriteExecutable(IntPtr src, uint size)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void FlushICache(IntPtr src, uint size)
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

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DetourNativeARMPlatform()
	{
		throw new Exception("禁");
	}
}
