using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

public struct InstructionOffset
{
	private readonly Instruction instruction;

	private readonly int? offset;

	public int Offset
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public bool IsEndOfMethod
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	internal bool IsResolved
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	internal Instruction ResolvedInstruction
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public InstructionOffset(Instruction instruction)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public InstructionOffset(int offset)
	{
		throw new Exception("禁");
	}

	static InstructionOffset()
	{
		NETShieldRT.Execute();
	}
}
