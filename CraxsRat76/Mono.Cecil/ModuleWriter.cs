using System;
using System.IO;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;

namespace Mono.Cecil;

internal static class ModuleWriter
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void WriteModule(ModuleDefinition module, Mono.Disposable<Stream> stream, WriterParameters parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void Write(ModuleDefinition module, Mono.Disposable<Stream> stream, WriterParameters parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void BuildMetadata(ModuleDefinition module, Mono.Cecil.MetadataBuilder metadata)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static ISymbolWriter GetSymbolWriter(ModuleDefinition module, string fq_name, ISymbolWriterProvider symbol_writer_provider, WriterParameters parameters)
	{
		throw new Exception("禁");
	}

	static ModuleWriter()
	{
		NETShieldRT.Execute();
	}
}
