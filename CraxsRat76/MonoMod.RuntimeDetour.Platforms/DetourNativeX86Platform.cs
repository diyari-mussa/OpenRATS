using System;
using System.Runtime.CompilerServices;

namespace MonoMod.RuntimeDetour.Platforms;

internal class DetourNativeX86Platform : MonoMod.RuntimeDetour.IDetourNativePlatform
{
	public enum DetourType : byte
	{
		Rel32,
		Abs32,
		Abs64,
		Abs64Split
	}

	private static readonly uint[] DetourSizes = new uint[4] { 5u, 6u, 14u, 6u };

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool Is32Bit(long to)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static DetourType GetDetourType(IntPtr from, IntPtr to, ref IntPtr extra)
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

	public void MakeWritable(IntPtr src, uint size)
	{
	}

	public void MakeExecutable(IntPtr src, uint size)
	{
	}

	public void MakeReadWriteExecutable(IntPtr src, uint size)
	{
	}

	public void FlushICache(IntPtr src, uint size)
	{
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
	public DetourNativeX86Platform()
	{
		throw new Exception("禁");
	}
}
