using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;

namespace MonoMod.Utils;

internal static class DynamicMethodHelper
{
	private static List<object> References = new List<object>();

	private static readonly MethodInfo _GetMethodFromHandle = typeof(MethodBase).GetMethod("GetMethodFromHandle", new Type[1] { typeof(RuntimeMethodHandle) });

	private static readonly MethodInfo _GetReference = typeof(MonoMod.Utils.DynamicMethodHelper).GetMethod("GetReference");

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static object GetReference(int id)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void SetReference(int id, object obj)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int AddReference(object obj)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void FreeReference(int id)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static DynamicMethod Stub(this DynamicMethod dm)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static DynamicMethodDefinition Stub(this DynamicMethodDefinition dmd)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int EmitReference<T>(this ILGenerator il, T obj)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int EmitReference<T>(this ILProcessor il, T obj)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int EmitGetReference<T>(this ILGenerator il, int id)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int EmitGetReference<T>(this ILProcessor il, int id)
	{
		throw new Exception("禁");
	}
}
