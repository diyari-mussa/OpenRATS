using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

public static class MethodInvoker
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static FastInvokeHandler GetHandler(MethodInfo methodInfo, bool directBoxValueAccess = false)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void Emit(ILGenerator il, OpCode opcode)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void Emit(ILGenerator il, OpCode opcode, Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void EmitCall(ILGenerator il, OpCode opcode, MethodInfo methodInfo)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void EmitUnboxIfNeeded(ILGenerator il, Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void EmitBoxIfNeeded(ILGenerator il, Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void EmitFastInt(ILGenerator il, int value)
	{
		throw new Exception("禁");
	}

	static MethodInvoker()
	{
		NETShieldRT.Execute();
	}
}
