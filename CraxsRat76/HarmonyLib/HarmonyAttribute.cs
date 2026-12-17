using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

public class HarmonyAttribute : Attribute
{
	public HarmonyMethod info;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyAttribute()
	{
		throw new Exception("禁");
	}

	static HarmonyAttribute()
	{
		NETShieldRT.Execute();
	}
}
