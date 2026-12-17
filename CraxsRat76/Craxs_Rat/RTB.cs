using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Craxs_Rat;

public class RTB : RichTextBox
{
	private bool ctrlPressed;

	private const int WM_MOUSEWHEEL = 522;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RTB()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void WndProc(ref Message m)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnKeyDown(KeyEventArgs e)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnKeyUp(KeyEventArgs e)
	{
		throw new Exception("禁");
	}

	[DllImport("user32.dll")]
	public static extern bool HideCaret(IntPtr hwnd);

	static RTB()
	{
		NETShieldRT.Execute();
	}
}
