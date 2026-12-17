using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

public static class GeneralExtensions
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string Join<T>(this IEnumerable<T> enumeration, Func<T, string> converter = null, string delimiter = ", ")
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string Description(this Type[] parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string FullDescription(this Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string FullDescription(this MethodBase member)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Type[] Types(this ParameterInfo[] pinfo)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static T GetValueSafe<S, T>(this Dictionary<S, T> dictionary, S key)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static T GetTypedValue<T>(this Dictionary<string, object> dictionary, string key)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string ToLiteral(this string input, string quoteChar = "\"")
	{
		throw new Exception("禁");
	}

	static GeneralExtensions()
	{
		NETShieldRT.Execute();
	}
}
