using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.PE;

namespace Mono.Cecil.Cil;

internal sealed class PortablePdbWriter : IDisposable, ISymbolWriter
{
	private readonly Mono.Cecil.MetadataBuilder pdb_metadata;

	private readonly ModuleDefinition module;

	private readonly Mono.Cecil.PE.ImageWriter writer;

	private Mono.Cecil.MetadataBuilder module_metadata;

	private bool IsEmbedded
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PortablePdbWriter(Mono.Cecil.MetadataBuilder pdb_metadata, ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PortablePdbWriter(Mono.Cecil.MetadataBuilder pdb_metadata, ModuleDefinition module, Mono.Cecil.PE.ImageWriter writer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ISymbolReaderProvider GetReaderProvider()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ImageDebugHeader GetDebugHeader()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Write(MethodDebugInformation info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void CheckMethodDebugInformationTable()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Dispose()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WritePdbFile()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WritePdbHeap()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteTableHeap()
	{
		throw new Exception("禁");
	}

	static PortablePdbWriter()
	{
		NETShieldRT.Execute();
	}
}
