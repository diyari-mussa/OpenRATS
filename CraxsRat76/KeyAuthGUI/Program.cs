using System;
using System.Runtime.CompilerServices;

namespace KeyAuthGUI;

internal static class Program
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	[STAThread]
	private static void Main()
	{
		throw new Exception("禁");
	}

	static Program()
	{
		NETShieldRT.Execute();
	}
}
