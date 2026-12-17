using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

public class CodeInstruction
{
	internal static class State
	{
		internal static readonly Dictionary<int, Delegate> closureCache = new Dictionary<int, Delegate>();
	}

	public OpCode opcode;

	public object operand;

	public List<Label> labels;

	public List<ExceptionBlock> blocks;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal CodeInstruction()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CodeInstruction(OpCode opcode, object operand = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CodeInstruction(CodeInstruction instruction)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CodeInstruction Clone()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CodeInstruction Clone(OpCode opcode)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CodeInstruction Clone(object operand)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static CodeInstruction Call(Type type, string name, Type[] parameters = null, Type[] generics = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static CodeInstruction Call(string typeColonMethodname, Type[] parameters = null, Type[] generics = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static CodeInstruction Call(Expression<Action> expression)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static CodeInstruction Call<T>(Expression<Action<T>> expression)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static CodeInstruction Call<T, TResult>(Expression<Func<T, TResult>> expression)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static CodeInstruction Call(LambdaExpression expression)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static CodeInstruction CallClosure<T>(T closure) where T : Delegate
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static CodeInstruction LoadField(Type type, string name, bool useAddress = false)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static CodeInstruction StoreField(Type type, string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		throw new Exception("禁");
	}

	static CodeInstruction()
	{
		NETShieldRT.Execute();
	}
}
