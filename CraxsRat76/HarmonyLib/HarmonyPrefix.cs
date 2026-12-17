using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

[AttributeUsage(AttributeTargets.Method)]
public class HarmonyPrefix : Attribute
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyPrefix()
	{
		throw new Exception("禁");
	}

	static HarmonyPrefix()
	{
		NETShieldRT.Execute();
	}
}
