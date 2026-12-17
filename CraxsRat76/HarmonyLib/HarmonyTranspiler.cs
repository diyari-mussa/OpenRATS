using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

[AttributeUsage(AttributeTargets.Method)]
public class HarmonyTranspiler : Attribute
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyTranspiler()
	{
		throw new Exception("禁");
	}

	static HarmonyTranspiler()
	{
		NETShieldRT.Execute();
	}
}
