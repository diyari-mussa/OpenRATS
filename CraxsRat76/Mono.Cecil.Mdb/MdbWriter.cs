using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using Mono.Collections.Generic;
using Mono.CompilerServices.SymbolWriter;

namespace Mono.Cecil.Mdb;

internal sealed class MdbWriter : IDisposable, ISymbolWriter
{
	private class SourceFile : Mono.CompilerServices.SymbolWriter.ISourceFile
	{
		private readonly CompileUnitEntry compilation_unit;

		private readonly SourceFileEntry entry;

		public SourceFileEntry Entry
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			get
			{
				throw new Exception("禁");
			}
		}

		public CompileUnitEntry CompilationUnit
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			get
			{
				throw new Exception("禁");
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public SourceFile(CompileUnitEntry comp_unit, SourceFileEntry entry)
		{
			throw new Exception("禁");
		}

		static SourceFile()
		{
			NETShieldRT.Execute();
		}
	}

	private class SourceMethod : Mono.CompilerServices.SymbolWriter.IMethodDef
	{
		private readonly MethodDefinition method;

		public string Name
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			get
			{
				throw new Exception("禁");
			}
		}

		public int Token
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			get
			{
				throw new Exception("禁");
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public SourceMethod(MethodDefinition method)
		{
			throw new Exception("禁");
		}

		static SourceMethod()
		{
			NETShieldRT.Execute();
		}
	}

	private readonly ModuleDefinition module;

	private readonly Mono.CompilerServices.SymbolWriter.MonoSymbolWriter writer;

	private readonly Dictionary<string, SourceFile> source_files;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MdbWriter(ModuleDefinition module, string assembly)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ISymbolReaderProvider GetReaderProvider()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private SourceFile GetSourceFile(Document document)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Populate(Collection<SequencePoint> sequencePoints, int[] offsets, int[] startRows, int[] endRows, int[] startCols, int[] endCols, out SourceFile file)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Write(MethodDebugInformation info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteRootScope(ScopeDebugInformation scope, MethodDebugInformation info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteScope(ScopeDebugInformation scope, MethodDebugInformation info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteScopes(Collection<ScopeDebugInformation> scopes, MethodDebugInformation info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteScopeVariables(ScopeDebugInformation scope)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ImageDebugHeader GetDebugHeader()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Dispose()
	{
		throw new Exception("禁");
	}

	static MdbWriter()
	{
		NETShieldRT.Execute();
	}
}
