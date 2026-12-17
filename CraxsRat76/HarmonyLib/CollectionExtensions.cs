using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

public static class CollectionExtensions
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Do<T>(this IEnumerable<T> sequence, Action<T> action)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void DoIf<T>(this IEnumerable<T> sequence, Func<T, bool> condition, Action<T> action)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IEnumerable<T> AddItem<T>(this IEnumerable<T> sequence, T item)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static T[] AddToArray<T>(this T[] sequence, T item)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static T[] AddRangeToArray<T>(this T[] sequence, T[] items)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static Dictionary<K, V> Merge<K, V>(this IEnumerable<KeyValuePair<K, V>> firstDict, params IEnumerable<KeyValuePair<K, V>>[] otherDicts)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static Dictionary<K, V> TransformKeys<K, V>(this Dictionary<K, V> origDict, Func<K, K> transform)
	{
		throw new Exception("禁");
	}

	static CollectionExtensions()
	{
		NETShieldRT.Execute();
	}
}
