using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Craxs_Rat;

public class PBar : ProgressBar
{
	protected override CreateParams CreateParams
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PBar()
	{
		throw new Exception("禁");
	}

	static PBar()
	{
		NETShieldRT.Execute();
	}
}
