using System;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

public static class SymbolExtensions
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MethodInfo GetMethodInfo(Expression<Action> expression)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MethodInfo GetMethodInfo<T>(Expression<Action<T>> expression)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MethodInfo GetMethodInfo<T, TResult>(Expression<Func<T, TResult>> expression)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MethodInfo GetMethodInfo(LambdaExpression expression)
	{
		throw new Exception("禁");
	}

	static SymbolExtensions()
	{
		NETShieldRT.Execute();
	}
}
