using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Craxs_Rat;

[StandardModule]
public sealed class GetFlagThisIp
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Image ThisIp(string ipc)
	{
		throw new Exception("禁");
	}

	static GetFlagThisIp()
	{
		NETShieldRT.Execute();
	}
}
