using System;
using System.IO;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using Mono.Cecil.Metadata;

namespace Mono.Cecil.PE;

internal sealed class Image : IDisposable
{
	public Mono.Disposable<Stream> Stream;

	public string FileName;

	public ModuleKind Kind;

	public uint Characteristics;

	public string RuntimeVersion;

	public TargetArchitecture Architecture;

	public ModuleCharacteristics DllCharacteristics;

	public ushort LinkerVersion;

	public ushort SubSystemMajor;

	public ushort SubSystemMinor;

	public ImageDebugHeader DebugHeader;

	public Mono.Cecil.PE.Section[] Sections;

	public Mono.Cecil.PE.Section MetadataSection;

	public uint EntryPointToken;

	public uint Timestamp;

	public ModuleAttributes Attributes;

	public Mono.Cecil.PE.DataDirectory Win32Resources;

	public Mono.Cecil.PE.DataDirectory Debug;

	public Mono.Cecil.PE.DataDirectory Resources;

	public Mono.Cecil.PE.DataDirectory StrongName;

	public Mono.Cecil.Metadata.StringHeap StringHeap;

	public Mono.Cecil.Metadata.BlobHeap BlobHeap;

	public Mono.Cecil.Metadata.UserStringHeap UserStringHeap;

	public Mono.Cecil.Metadata.GuidHeap GuidHeap;

	public Mono.Cecil.Metadata.TableHeap TableHeap;

	public Mono.Cecil.Metadata.PdbHeap PdbHeap;

	private readonly int[] coded_index_sizes;

	private readonly Func<Mono.Cecil.Metadata.Table, int> counter;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Image()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HasTable(Mono.Cecil.Metadata.Table table)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int GetTableLength(Mono.Cecil.Metadata.Table table)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int GetTableIndexSize(Mono.Cecil.Metadata.Table table)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int GetCodedIndexSize(Mono.Cecil.Metadata.CodedIndex coded_index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public uint ResolveVirtualAddress(uint rva)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public uint ResolveVirtualAddressInSection(uint rva, Mono.Cecil.PE.Section section)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Mono.Cecil.PE.Section GetSection(string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Mono.Cecil.PE.Section GetSectionAtVirtualAddress(uint rva)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.PE.BinaryStreamReader GetReaderAt(uint rva)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TRet GetReaderAt<TItem, TRet>(uint rva, TItem item, Func<TItem, Mono.Cecil.PE.BinaryStreamReader, TRet> read) where TRet : class
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HasDebugTables()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Dispose()
	{
		throw new Exception("禁");
	}

	static Image()
	{
		NETShieldRT.Execute();
	}
}
