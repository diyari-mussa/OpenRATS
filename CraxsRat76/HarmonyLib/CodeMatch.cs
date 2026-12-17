using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

public class CodeMatch : CodeInstruction
{
	public string name;

	public List<OpCode> opcodes;

	public List<object> operands;

	public List<int> jumpsFrom;

	public List<int> jumpsTo;

	public Func<CodeInstruction, bool> predicate;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal CodeMatch Set(object operand, string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CodeMatch(OpCode? opcode = null, object operand = null, string name = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CodeMatch(Expression<Action> expression, string name = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CodeMatch(LambdaExpression expression, string name = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CodeMatch(CodeInstruction instruction, string name = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CodeMatch(Func<CodeInstruction, bool> predicate, string name = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal bool Matches(List<CodeInstruction> codes, CodeInstruction instruction)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		throw new Exception("禁");
	}

	static CodeMatch()
	{
		NETShieldRT.Execute();
	}
}
