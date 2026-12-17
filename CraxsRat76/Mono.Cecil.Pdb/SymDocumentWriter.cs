using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Pdb;

internal class SymDocumentWriter
{
	private readonly Mono.Cecil.Pdb.ISymUnmanagedDocumentWriter writer;

	public Mono.Cecil.Pdb.ISymUnmanagedDocumentWriter Writer
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SymDocumentWriter(Mono.Cecil.Pdb.ISymUnmanagedDocumentWriter writer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetSource(byte[] source)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetCheckSum(Guid hashAlgo, byte[] checkSum)
	{
		throw new Exception("禁");
	}

	static SymDocumentWriter()
	{
		NETShieldRT.Execute();
	}
}
