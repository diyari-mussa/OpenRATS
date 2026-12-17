using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

internal sealed class EmbeddedPortablePdbReader : IDisposable, ISymbolReader
{
	private readonly Mono.Cecil.Cil.PortablePdbReader reader;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal EmbeddedPortablePdbReader(Mono.Cecil.Cil.PortablePdbReader reader)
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
	public MethodDebugInformation Read(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Dispose()
	{
		throw new Exception("禁");
	}

	static EmbeddedPortablePdbReader()
	{
		NETShieldRT.Execute();
	}
}
