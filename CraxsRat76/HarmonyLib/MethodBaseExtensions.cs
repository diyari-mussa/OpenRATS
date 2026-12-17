using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

public static class MethodBaseExtensions
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool HasMethodBody(this MethodBase member)
	{
		throw new Exception("禁");
	}

	static MethodBaseExtensions()
	{
		NETShieldRT.Execute();
	}
}
