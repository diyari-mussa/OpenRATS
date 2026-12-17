using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class HarmonyDebug : HarmonyAttribute
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyDebug()
	{
		throw new Exception("禁");
	}

	static HarmonyDebug()
	{
		NETShieldRT.Execute();
	}
}
