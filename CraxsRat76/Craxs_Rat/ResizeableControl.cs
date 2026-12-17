using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Craxs_Rat;

public class ResizeableControl
{
	public enum EdgeEnum
	{
		None,
		Right,
		Left,
		Top,
		Bottom,
		TopLeft
	}

	private bool mMouseDown;

	public EdgeEnum mEdge;

	private int mWidth;

	private bool mOutlineDrawn;

	internal virtual Control mControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.Synchronized | MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ResizeableControl(Control Control)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void mControl_MouseDown(object sender, MouseEventArgs e)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void mControl_MouseUp(object sender, MouseEventArgs e)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void mControl_MouseMove(object sender, MouseEventArgs e)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void mControl_MouseLeave(object sender, EventArgs e)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static string LOAD_IMAGES(string v)
	{
		throw new Exception("禁");
	}

	static ResizeableControl()
	{
		NETShieldRT.Execute();
	}
}
