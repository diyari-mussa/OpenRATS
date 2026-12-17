using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

internal static class PatchArgumentExtensions
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	private static HarmonyArgument[] AllHarmonyArguments(object[] attributes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static HarmonyArgument GetArgumentAttribute(this ParameterInfo parameter)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static HarmonyArgument[] GetArgumentAttributes(this MethodInfo method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static HarmonyArgument[] GetArgumentAttributes(this Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string GetOriginalArgumentName(this ParameterInfo parameter, string[] originalParameterNames)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string GetOriginalArgumentName(HarmonyArgument[] attributes, string name, string[] originalParameterNames)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string GetOriginalArgumentName(this MethodInfo method, string[] originalParameterNames, string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int GetArgumentIndex(this MethodInfo patch, string[] originalParameterNames, ParameterInfo patchParam)
	{
		throw new Exception("禁");
	}

	static PatchArgumentExtensions()
	{
		NETShieldRT.Execute();
	}
}
