using System;
using System.Collections;
using System.Diagnostics.SymbolStore;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Mono.CompilerServices.SymbolWriter;

internal class SymbolWriterImpl : ISymbolWriter
{
	private Mono.CompilerServices.SymbolWriter.MonoSymbolWriter msw;

	private int nextLocalIndex;

	private int currentToken;

	private string methodName;

	private Stack namespaceStack;

	private bool methodOpened;

	private Hashtable documents;

	private Guid guid;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SymbolWriterImpl(Guid guid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Close()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CloseMethod()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CloseNamespace()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CloseScope(int endOffset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ISymbolDocumentWriter DefineDocument(string url, Guid language, Guid languageVendor, Guid documentType)
	{
		throw new Exception("禁");
	}

	public void DefineField(SymbolToken parent, string name, FieldAttributes attributes, byte[] signature, SymAddressKind addrKind, int addr1, int addr2, int addr3)
	{
	}

	public void DefineGlobalVariable(string name, FieldAttributes attributes, byte[] signature, SymAddressKind addrKind, int addr1, int addr2, int addr3)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DefineLocalVariable(string name, FieldAttributes attributes, byte[] signature, SymAddressKind addrKind, int addr1, int addr2, int addr3, int startOffset, int endOffset)
	{
		throw new Exception("禁");
	}

	public void DefineParameter(string name, ParameterAttributes attributes, int sequence, SymAddressKind addrKind, int addr1, int addr2, int addr3)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DefineSequencePoints(ISymbolDocumentWriter document, int[] offsets, int[] lines, int[] columns, int[] endLines, int[] endColumns)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Initialize(IntPtr emitter, string filename, bool fFullBuild)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void OpenMethod(SymbolToken method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void OpenNamespace(string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int OpenScope(int startOffset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetMethodSourceRange(ISymbolDocumentWriter startDoc, int startLine, int startColumn, ISymbolDocumentWriter endDoc, int endLine, int endColumn)
	{
		throw new Exception("禁");
	}

	public void SetScopeRange(int scopeID, int startOffset, int endOffset)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetSymAttribute(SymbolToken parent, string name, byte[] data)
	{
		throw new Exception("禁");
	}

	public void SetUnderlyingWriter(IntPtr underlyingWriter)
	{
	}

	public void SetUserEntryPoint(SymbolToken entryMethod)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void UsingNamespace(string fullName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int GetCurrentNamespace(ISymbolDocumentWriter doc)
	{
		throw new Exception("禁");
	}

	static SymbolWriterImpl()
	{
		NETShieldRT.Execute();
	}
}
