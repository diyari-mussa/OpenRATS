using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

public class DelegateTypeFactory
{
	private readonly ModuleBuilder module;

	private static int counter;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DelegateTypeFactory()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Type CreateDelegateType(MethodInfo method)
	{
		throw new Exception("禁");
	}

	static DelegateTypeFactory()
	{
		NETShieldRT.Execute();
	}
}
