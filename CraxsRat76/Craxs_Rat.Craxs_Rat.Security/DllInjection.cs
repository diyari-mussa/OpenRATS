using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Craxs_Rat.Craxs_Rat.Security;

internal class DllInjection
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public DllInjection()
	{
		throw new Exception("禁");
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr GetModuleHandle(string libd);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr GetProcAddress(IntPtr ModuleHandle, string FunctionName);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool WriteProcessMemory(IntPtr ProcHandle, IntPtr BaseAddress, byte[] Buffer, uint size, int NumOfBytes);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool SetProcessMitigationPolicy(int policy, ref Structs.PROCESS_MITIGATION_BINARY_SIGNATURE_POLICY lpBuffer, int size);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string PatchLoadLibraryA()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string PatchLoadLibraryW()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string AntiDllInjection()
	{
		throw new Exception("禁");
	}

	static DllInjection()
	{
		NETShieldRT.Execute();
	}
}
