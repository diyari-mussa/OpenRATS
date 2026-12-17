using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

internal sealed class EmbeddedPortablePdbWriter : IDisposable, ISymbolWriter
{
	private readonly Stream stream;

	private readonly Mono.Cecil.Cil.PortablePdbWriter writer;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal EmbeddedPortablePdbWriter(Stream stream, Mono.Cecil.Cil.PortablePdbWriter writer)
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

	public void Dispose()
	{
	}

	static EmbeddedPortablePdbWriter()
	{
		NETShieldRT.Execute();
	}
}
