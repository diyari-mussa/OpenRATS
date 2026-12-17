using System;

namespace MonoMod.RuntimeDetour;

internal interface IDetourNativePlatform
{
	MonoMod.RuntimeDetour.NativeDetourData Create(IntPtr from, IntPtr to, byte? type = null);

	void Free(MonoMod.RuntimeDetour.NativeDetourData detour);

	void Apply(MonoMod.RuntimeDetour.NativeDetourData detour);

	void Copy(IntPtr src, IntPtr dst, byte type);

	void MakeWritable(IntPtr src, uint size);

	void MakeExecutable(IntPtr src, uint size);

	void MakeReadWriteExecutable(IntPtr src, uint size);

	void FlushICache(IntPtr src, uint size);

	IntPtr MemAlloc(uint size);

	void MemFree(IntPtr ptr);
}
