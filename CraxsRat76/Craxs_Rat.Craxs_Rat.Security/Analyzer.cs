using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Craxs_Rat.Craxs_Rat.Security;

internal class Analyzer
{
	public static long CONTEXT_DEBUG_REGISTERS;

	public static bool SelfDelete;

	public static bool ShowAlert;

	public static string AlertMessage;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Analyzer()
	{
		/*calli with instance method signature not supportd*/;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Analyzer()
	{
		throw new Exception("禁");
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetHandleInformation(IntPtr hObject, uint dwMask, uint dwFlags);

	[DllImport("ntdll.dll", SetLastError = true)]
	private static extern bool NtClose(IntPtr Handle);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr CreateMutexA(IntPtr lpMutexAttributes, bool bInitialOwner, string lpName);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool IsDebuggerPresent();

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool CheckRemoteDebuggerPresent(IntPtr Handle, ref bool CheckBool);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr GetModuleHandle(string libd);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr GetProcAddress(IntPtr ModuleHandle, string FunctionName);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool WriteProcessMemory(SafeHandle ProcHandle, IntPtr BaseAddress, byte[] Buffer, uint size, int NumOfBytes);

	[DllImport("ntdll.dll", SetLastError = true)]
	private static extern uint NtSetInformationThread(IntPtr ThreadHandle, uint ThreadInformationClass, IntPtr ThreadInformation, int ThreadInformationLength);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr OpenThread(uint DesiredAccess, bool InheritHandle, int ThreadId);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern uint GetTickCount();

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern void OutputDebugStringA(string Text);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr GetCurrentThread();

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GetThreadContext(IntPtr hThread, ref Structs.CONTEXT Context);

	[DllImport("ntdll.dll", SetLastError = true)]
	private static extern uint NtQueryInformationProcess(SafeHandle hProcess, uint ProcessInfoClass, ref uint ProcessInfo, uint nSize, uint ReturnLength);

	[DllImport("ntdll.dll", SetLastError = true)]
	private static extern uint NtQueryInformationProcess(SafeHandle hProcess, uint ProcessInfoClass, ref IntPtr ProcessInfo, uint nSize, uint ReturnLength);

	[DllImport("ntdll.dll", SetLastError = true)]
	private static extern uint NtQueryInformationProcess(SafeHandle hProcess, uint ProcessInfoClass, ref Structs.PROCESS_BASIC_INFORMATION ProcessInfo, uint nSize, uint ReturnLength);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern int QueryFullProcessImageNameA(SafeHandle hProcess, uint Flags, byte[] lpExeName, ref int lpdwSize);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll", SetLastError = true)]
	private static extern int GetWindowTextLengthA(IntPtr HWND);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern int GetWindowTextA(IntPtr HWND, StringBuilder WindowText, int nMaxCount);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool NtCloseAntiDebug_InvalidHandle()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool NtCloseAntiDebug_ProtectedHandle()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool DebuggerIsAttached()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsDebuggerPresentCheck()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool NtQueryInformationProcessCheck_ProcessDebugFlags()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool NtQueryInformationProcessCheck_ProcessDebugPort()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool NtQueryInformationProcessCheck_ProcessDebugObjectHandle()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool FindWindowAntiDebug()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool GetForegroundWindowAntiDebug()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool GetTickCountAntiDebug()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool OutputDebugStringAntiDebug()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void OllyDbgFormatStringExploit()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool DebugBreakAntiDebug()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool HardwareRegistersBreakpointsDetection()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string CleanPath(string Path)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool ParentProcessAntiDebug()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Parse(Process CurrentProcess)
	{
		throw new Exception("禁");
	}
}
