using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Craxs_Rat.Craxs_Rat.Security;

public class ReversePrograms
{
	[Flags]
	private enum ProcessAccessFlags : uint
	{
		QueryLimitedInformation = 0x1000u
	}

	[CompilerGenerated]
	private sealed class VB_0024StateMachine_17_ScanProcess : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncVoidMethodBuilder _0024Builder;

		internal Process[] _0024S0;

		internal int _0024S1;

		internal Process _0024VB_0024ResumableLocal_process_00242;

		internal List<string>.Enumerator _0024S3;

		internal string _0024VB_0024ResumableLocal_nameWhite_00244;

		internal List<string>.Enumerator _0024VB_0024ResumableLocal_enumerator2_00245;

		internal string _0024VB_0024ResumableLocal_nameBlack_00246;

		internal string _0024VB_0024ResumableLocal_location_00247;

		internal ProcessStartInfo _0024S8;

		internal TaskAwaiter _0024A0;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public VB_0024StateMachine_17_ScanProcess()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		internal void MoveNext()
		{
			throw new Exception("禁");
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerNonUserCode]
		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		static VB_0024StateMachine_17_ScanProcess()
		{
			NETShieldRT.Execute();
		}
	}

	private static Process[] Processes;

	private static Process Process;

	private static bool Detected;

	private static bool WhiteListed;

	public static bool SelfDelete;

	public static string AlertMessage;

	public static bool IgnoreCase;

	public static bool KeepAlive;

	public static bool ShowAlert;

	public static List<string> BlackList;

	public static List<string> WhiteList;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ReversePrograms()
	{
		throw new Exception("禁");
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool QueryFullProcessImageName(IntPtr hProcess, int dwFlags, StringBuilder lpExeName, ref int lpdwSize);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr OpenProcess(ProcessAccessFlags processAccess, bool bInheritHandle, int processId);

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string GetProcessFilename(Process p)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Start(Process CurrentProcess)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerStepThrough]
	[AsyncStateMachine(typeof(VB_0024StateMachine_17_ScanProcess))]
	private static void ScanProcess()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static ReversePrograms()
	{
		/*calli with instance method signature not supportd*/;
	}
}
