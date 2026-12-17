using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.PE;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil;

internal sealed class CodeReader : Mono.Cecil.PE.BinaryStreamReader
{
	internal readonly Mono.Cecil.MetadataReader reader;

	private int start;

	private MethodDefinition method;

	private MethodBody body;

	private int Offset
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CodeReader(Mono.Cecil.MetadataReader reader)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int MoveTo(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MoveBackTo(int position)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodBody ReadMethodBody(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int ReadCodeSize(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int ReadCodeSize()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadMethodBody()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadFatMethod()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Mono.Cecil.Cil.VariableDefinitionCollection ReadVariables(MetadataToken local_var_token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadCode()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private OpCode ReadOpCode()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private object ReadOperand(Instruction instruction)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string GetString(MetadataToken token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ParameterDefinition GetParameter(int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public VariableDefinition GetVariable(int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CallSite GetCallSite(MetadataToken token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ResolveBranches(Collection<Instruction> instructions)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Instruction GetInstruction(int offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Instruction GetInstruction(Collection<Instruction> instructions, int offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadSection()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadSmallSection()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadFatSection()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadExceptionHandlers(int count, Func<int> read_entry, Func<int> read_length)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadExceptionHandlerSpecific(ExceptionHandler handler)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MetadataToken ReadToken()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadDebugInfo()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadCustomDebugInformations(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadAsyncMethodBody(Mono.Cecil.Cil.AsyncMethodBodyDebugInformation async_method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadStateMachineScope(Mono.Cecil.Cil.StateMachineScopeDebugInformation state_machine_scope)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadSequencePoints()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadScopes(Collection<ScopeDebugInformation> scopes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadScope(ScopeDebugInformation scope)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Mono.Cecil.PE.ByteBuffer PatchRawMethodBody(MethodDefinition method, Mono.Cecil.Cil.CodeWriter writer, out int code_size, out MetadataToken local_var_token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PatchRawFatMethod(Mono.Cecil.PE.ByteBuffer buffer, Mono.Cecil.Cil.CodeWriter writer, out int code_size, out MetadataToken local_var_token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PatchRawCode(Mono.Cecil.PE.ByteBuffer buffer, int code_size, Mono.Cecil.Cil.CodeWriter writer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PatchRawSection(Mono.Cecil.PE.ByteBuffer buffer, Mono.Cecil.MetadataBuilder metadata)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PatchRawSmallSection(Mono.Cecil.PE.ByteBuffer buffer, Mono.Cecil.MetadataBuilder metadata)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PatchRawFatSection(Mono.Cecil.PE.ByteBuffer buffer, Mono.Cecil.MetadataBuilder metadata)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PatchRawExceptionHandlers(Mono.Cecil.PE.ByteBuffer buffer, Mono.Cecil.MetadataBuilder metadata, int count, bool fat_entry)
	{
		throw new Exception("禁");
	}

	static CodeReader()
	{
		NETShieldRT.Execute();
	}
}
