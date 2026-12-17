using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace Craxs_Rat.Craxs_Rat.Security;

public class AlertAutoClosing
{
	private Timer _timeoutTimer;

	private string _caption;

	private const int WM_CLOSE = 16;

	[MethodImpl(MethodImplOptions.NoInlining)]
	private AlertAutoClosing(string text, string caption, int timeout)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Show(string text, string caption, int timeout)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void OnTimerElapsed(object state)
	{
		throw new Exception("禁");
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

	static AlertAutoClosing()
	{
		NETShieldRT.Execute();
	}
}
