using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

[AttributeUsage(AttributeTargets.Method)]
public class HarmonyTargetMethod : Attribute
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyTargetMethod()
	{
		throw new Exception("禁");
	}

	static HarmonyTargetMethod()
	{
		NETShieldRT.Execute();
	}
}
