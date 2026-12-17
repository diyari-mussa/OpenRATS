using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MonoMod.RuntimeDetour.Platforms;

internal class DetourNativeWindowsPlatform : MonoMod.RuntimeDetour.IDetourNativePlatform
{
	[Flags]
	private enum PAGE : uint
	{
		UNSET = 0u,
		NOACCESS = 1u,
		READONLY = 2u,
		READWRITE = 4u,
		WRITECOPY = 8u,
		EXECUTE = 0x10u,
		EXECUTE_READ = 0x20u,
		EXECUTE_READWRITE = 0x40u,
		EXECUTE_WRITECOPY = 0x80u,
		GUARD = 0x100u,
		NOCACHE = 0x200u,
		WRITECOMBINE = 0x400u
	}

	private enum MEM : uint
	{
		UNSET = 0u,
		MEM_COMMIT = 0x1000u,
		MEM_RESERVE = 0x2000u,
		MEM_FREE = 0x10000u,
		MEM_PRIVATE = 0x20000u,
		MEM_MAPPED = 0x40000u,
		MEM_IMAGE = 0x1000000u
	}

	private struct MEMORY_BASIC_INFORMATION
	{
		public IntPtr BaseAddress;

		public IntPtr AllocationBase;

		public PAGE AllocationProtect;

		public IntPtr RegionSize;

		public MEM State;

		public PAGE Protect;

		public MEM Type;
	}

	private readonly MonoMod.RuntimeDetour.IDetourNativePlatform Inner;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DetourNativeWindowsPlatform(MonoMod.RuntimeDetour.IDetourNativePlatform inner)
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
	private Exception LogAllSections(int error, string from, IntPtr src, uint size)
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

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool VirtualProtect(IntPtr lpAddress, IntPtr dwSize, PAGE flNewProtect, out PAGE lpflOldProtect);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr GetCurrentProcess();

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool FlushInstructionCache(IntPtr hProcess, IntPtr lpBaseAddress, UIntPtr dwSize);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern int VirtualQueryEx(IntPtr hProcess, IntPtr lpAddress, out MEMORY_BASIC_INFORMATION lpBuffer, int dwLength);

	static DetourNativeWindowsPlatform()
	{
		NETShieldRT.Execute();
	}
}
