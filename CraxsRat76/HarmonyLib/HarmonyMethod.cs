using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

public class HarmonyMethod
{
	public MethodInfo method;

	public Type declaringType;

	public string methodName;

	public MethodType? methodType;

	public Type[] argumentTypes;

	public int priority;

	public string[] before;

	public string[] after;

	public HarmonyReversePatchType? reversePatchType;

	public bool? debug;

	public bool nonVirtualDelegate;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyMethod()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ImportMethod(MethodInfo theMethod)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyMethod(MethodInfo method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyMethod(MethodInfo method, int priority = -1, string[] before = null, string[] after = null, bool? debug = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public HarmonyMethod(Type methodType, string methodName, Type[] argumentTypes = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static List<string> HarmonyFields()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static HarmonyMethod Merge(List<HarmonyMethod> attributes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal string Description()
	{
		throw new Exception("禁");
	}

	static HarmonyMethod()
	{
		NETShieldRT.Execute();
	}
}
