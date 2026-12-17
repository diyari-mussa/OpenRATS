using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

internal sealed class StateMachineScope
{
	internal InstructionOffset start;

	internal InstructionOffset end;

	public InstructionOffset Start
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	public InstructionOffset End
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal StateMachineScope(int start, int end)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public StateMachineScope(Instruction start, Instruction end)
	{
		throw new Exception("禁");
	}

	static StateMachineScope()
	{
		NETShieldRT.Execute();
	}
}
