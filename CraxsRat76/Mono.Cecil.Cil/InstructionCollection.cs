using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil;

internal class InstructionCollection : Collection<Instruction>
{
	private struct InstructionOffsetCache
	{
		public int Offset;

		public int Index;

		public Instruction Instruction;
	}

	private readonly MethodDefinition method;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal InstructionCollection(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal InstructionCollection(MethodDefinition method, int capacity)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnAdd(Instruction item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnInsert(Instruction item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnSet(Instruction item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnRemove(Instruction item, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void RemoveSequencePoint(Instruction instruction)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void UpdateLocalScopes(Instruction removedInstruction, Instruction existingInstruction)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void UpdateLocalScope(ScopeDebugInformation scope, Instruction removedInstruction, Instruction existingInstruction, ref InstructionOffsetCache cache)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private InstructionOffset ResolveInstructionOffset(InstructionOffset inputOffset, ref InstructionOffsetCache cache)
	{
		throw new Exception("禁");
	}

	static InstructionCollection()
	{
		NETShieldRT.Execute();
	}
}
