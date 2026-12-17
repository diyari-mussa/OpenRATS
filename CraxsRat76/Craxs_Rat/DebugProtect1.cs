using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Craxs_Rat;

internal class DebugProtect1
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public DebugProtect1()
	{
		throw new Exception("禁");
	}

	[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
	private static extern bool CheckRemoteDebuggerPresent(IntPtr hProcess, [MarshalAs(UnmanagedType.Bool)] ref bool isDebuggerPresent);

	[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
	private static extern bool IsDebuggerPresent();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CraxsRatkfvuiorkenfudpajrsnCraxsRatshrtrthrthdrfxc()
	{
		throw new Exception("禁");
	}

	static DebugProtect1()
	{
		NETShieldRT.Execute();
	}
}
