using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

internal class ILInstruction
{
	internal int offset;

	internal OpCode opcode;

	internal object operand;

	internal object argument;

	internal List<Label> labels;

	internal List<ExceptionBlock> blocks;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal ILInstruction(OpCode opcode, object operand = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal CodeInstruction GetCodeInstruction()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal int GetSize()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void AppendLabel(ref string str, object argument)
	{
		throw new Exception("禁");
	}

	static ILInstruction()
	{
		NETShieldRT.Execute();
	}
}
