using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DrakeUI.Framework;
using Microsoft.VisualBasic.CompilerServices;

namespace Craxs_Rat;

[DesignerGenerated]
public class alertform : Form
{
	[CompilerGenerated]
	private sealed class VB_0024StateMachine_39_FadeIn : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncVoidMethodBuilder _0024Builder;

		internal Form _0024VB_0024Local_o;

		internal int _0024VB_0024Local_interval;

		internal alertform _0024VB_0024Me;

		internal Form _0024S0;

		internal Exception _0024VB_0024ResumableLocal_ex_00241;

		internal TaskAwaiter _0024A0;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public VB_0024StateMachine_39_FadeIn()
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

		static VB_0024StateMachine_39_FadeIn()
		{
			NETShieldRT.Execute();
		}
	}

	private IContainer components;

	private Label msglabel;

	private const uint SWP_SHOWWINDOW = 64u;

	public string TheMessage;

	public int oldY;

	public Rectangle workingArea;

	public DateTime Showtime;

	private const int SW_SHOWNOACTIVATE = 4;

	public const int HWND_TOPMOST = -1;

	private const uint SWP_NOACTIVATE = 16u;

	private int counter;

	private int hold;

	internal virtual PictureBox pictureBox2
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

	protected override bool ShowWithoutActivation
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public virtual PictureBox alertimage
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

	internal virtual Timer closetimer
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

	internal virtual DrakeUITitlePanel backpanel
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

	internal virtual DrakeUIButtonIcon lidlamb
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

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnLoad(EventArgs e)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void Dispose(bool disposing)
	{
		throw new Exception("禁");
	}

	[System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
	private void InitializeComponent()
	{
		throw new System.Exception("禁");
	}

	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(int hWnd, int hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

	[DllImport("user32.dll")]
	private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ShowInactiveTopmost(Form frm)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[AsyncStateMachine(typeof(VB_0024StateMachine_39_FadeIn))]
	[DebuggerStepThrough]
	private void FadeIn(Form o, int interval = 45)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public alertform(string msg)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AlertForm_Load(object sender, EventArgs e)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Closetimer_Tick(object sender, EventArgs e)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PictureBox2_Click(object sender, EventArgs e)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Lidlamb_MouseDown(object sender, MouseEventArgs e)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Lidlamb_MouseUp(object sender, MouseEventArgs e)
	{
		throw new Exception("禁");
	}

	static alertform()
	{
		NETShieldRT.Execute();
	}
}
