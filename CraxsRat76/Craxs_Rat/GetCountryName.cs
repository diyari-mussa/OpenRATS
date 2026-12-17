using System;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Craxs_Rat;

[StandardModule]
public sealed class GetCountryName
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string Lookup(string ipc)
	{
		throw new Exception("禁");
	}

	static GetCountryName()
	{
		NETShieldRT.Execute();
	}
}
