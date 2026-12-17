using System;
using System.IO;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using Mono.Cecil.PE;

namespace Mono.Cecil.Pdb;

internal class CustomMetadataWriter : IDisposable
{
	private readonly Mono.Cecil.Pdb.SymWriter sym_writer;

	private readonly MemoryStream stream;

	private readonly Mono.Cecil.PE.BinaryStreamWriter writer;

	private int count;

	private const byte version = 4;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CustomMetadataWriter(Mono.Cecil.Pdb.SymWriter sym_writer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteUsingInfo(ImportDebugInformation import_info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteForwardInfo(MetadataToken import_parent)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteIteratorScopes(Mono.Cecil.Cil.StateMachineScopeDebugInformation state_machine, MethodDebugInformation debug_info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteForwardIterator(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Write(Mono.Cecil.Pdb.CustomMetadataType type, Action write)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteCustomMetadata()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Dispose()
	{
		throw new Exception("禁");
	}

	static CustomMetadataWriter()
	{
		NETShieldRT.Execute();
	}
}
