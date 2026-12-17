using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using KeyAuth;

namespace KeyAuthGUI;

public class Form1 : Form
{
	[CompilerGenerated]
	private sealed class _003CCheckAntiBypass_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003CCheckAntiBypass_003Ed__5()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void MoveNext()
		{
			throw new Exception("禁");
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		static _003CCheckAntiBypass_003Ed__5()
		{
			NETShieldRT.Execute();
		}
	}

	public static api KeyAuthApp = new api("Rat", "afStlnmbSX", "279e633ae61a727d81bf1c0a845dbb3d2c2b3d21c9f9ddf42420bc0d18b66c58", "1.0");

	public static bool auth = false;

	public static IniFile MyIni = new IniFile("Settings.ini");

	private IContainer components;

	private Label label1;

	private Label label2;

	private TextBox textBox1;

	private TextBox textBox2;

	private Button button1;

	private CheckBox checkBox1;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Form1()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void button1_Click(object sender, EventArgs e)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[AsyncStateMachine(typeof(_003CCheckAntiBypass_003Ed__5))]
	[DebuggerStepThrough]
	public static void CheckAntiBypass()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Form1_Load(object sender, EventArgs e)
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
}
