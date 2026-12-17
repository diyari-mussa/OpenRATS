using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;
using Mono.Cecil.PE;

namespace Mono.Cecil.Cil;

internal sealed class PortablePdbReader : IDisposable, ISymbolReader
{
	private readonly Mono.Cecil.PE.Image image;

	private readonly ModuleDefinition module;

	private readonly Mono.Cecil.MetadataReader reader;

	private readonly Mono.Cecil.MetadataReader debug_reader;

	private bool IsEmbedded
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PortablePdbReader(Mono.Cecil.PE.Image image, ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ISymbolWriterProvider GetWriterProvider()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool ProcessDebugHeader(ImageDebugHeader header)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool IsMatchingEntry(Mono.Cecil.Metadata.PdbHeap heap, ImageDebugHeaderEntry entry)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int ReadInt32(byte[] bytes, int start)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadModule()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodDebugInformation Read(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadSequencePoints(MethodDebugInformation method_info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadScope(MethodDebugInformation method_info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadStateMachineKickOffMethod(MethodDebugInformation method_info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadCustomDebugInformations(MethodDebugInformation info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Dispose()
	{
		throw new Exception("禁");
	}

	static PortablePdbReader()
	{
		NETShieldRT.Execute();
	}
}
