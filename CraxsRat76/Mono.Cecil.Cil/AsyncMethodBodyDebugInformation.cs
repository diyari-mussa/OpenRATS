using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil;

internal sealed class AsyncMethodBodyDebugInformation : CustomDebugInformation
{
	internal InstructionOffset catch_handler;

	internal Collection<InstructionOffset> yields;

	internal Collection<InstructionOffset> resumes;

	internal Collection<MethodDefinition> resume_methods;

	public static Guid KindIdentifier = new Guid("{54FD2AC5-E925-401A-9C2A-F94F171072F8}");

	public InstructionOffset CatchHandler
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

	public Collection<InstructionOffset> Yields
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Collection<InstructionOffset> Resumes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Collection<MethodDefinition> ResumeMethods
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public override CustomDebugInformationKind Kind => CustomDebugInformationKind.AsyncMethodBody;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal AsyncMethodBodyDebugInformation(int catchHandler)
		: base(identifier)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AsyncMethodBodyDebugInformation(Instruction catchHandler)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AsyncMethodBodyDebugInformation()
	{
		throw new Exception("禁");
	}
}
