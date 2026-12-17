using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;

namespace Mono.Cecil.Rocks;

internal static class MethodBodyRocks
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void SimplifyMacros(this MethodBody self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ExpandMacro(Instruction instruction, OpCode opcode, object operand)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void MakeMacro(Instruction instruction, OpCode opcode)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Optimize(this MethodBody self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void OptimizeLongs(this MethodBody self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void OptimizeMacros(this MethodBody self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void OptimizeBranches(MethodBody body)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool OptimizeBranch(Instruction instruction)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ComputeOffsets(MethodBody body)
	{
		throw new Exception("禁");
	}

	static MethodBodyRocks()
	{
		NETShieldRT.Execute();
	}
}
