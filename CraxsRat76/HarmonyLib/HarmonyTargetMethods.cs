using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

[AttributeUsage(AttributeTargets.Method)]
public class HarmonyTargetMethods : Attribute
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyTargetMethods()
	{
		throw new Exception("禁");
	}

	static HarmonyTargetMethods()
	{
		NETShieldRT.Execute();
	}
}
