using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

internal class LeaveTry
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LeaveTry()
	{
		throw new Exception("禁");
	}

	static LeaveTry()
	{
		NETShieldRT.Execute();
	}
}
