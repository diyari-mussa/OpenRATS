using System;
using System.Runtime.CompilerServices;

namespace Craxs_Rat.Craxs_Rat.Security;

public class Protection
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public Protection()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string EncryptWindowsID(string value)
	{
		throw new Exception("禁");
	}

	static Protection()
	{
		NETShieldRT.Execute();
	}
}
