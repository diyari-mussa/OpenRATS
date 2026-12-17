using System;
using System.IO;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil.PE;

internal sealed class ImageReader : Mono.Cecil.PE.BinaryStreamReader
{
	private readonly Mono.Cecil.PE.Image image;

	private Mono.Cecil.PE.DataDirectory cli;

	private Mono.Cecil.PE.DataDirectory metadata;

	private uint table_heap_offset;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ImageReader(Mono.Disposable<Stream> stream, string file_name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void MoveTo(Mono.Cecil.PE.DataDirectory directory)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadImage()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TargetArchitecture ReadArchitecture()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static ModuleKind GetModuleKind(ushort characteristics, ushort subsystem)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadOptionalHeaders(out ushort subsystem, out ushort dll_characteristics)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string ReadAlignedString(int length)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string ReadZeroTerminatedString(int length)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadSections(ushort count)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadCLIHeader()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadMetadata()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadDebugHeader()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadMetadataStream(Mono.Cecil.PE.Section section)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] ReadHeapData(uint offset, uint size)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadTableHeap()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void SetIndexSize(Mono.Cecil.Metadata.Heap heap, uint sizes, byte flag)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int GetTableIndexSize(Mono.Cecil.Metadata.Table table)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int GetCodedIndexSize(Mono.Cecil.Metadata.CodedIndex index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ComputeTableInformations()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadPdbHeap()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.PE.Image ReadImage(Mono.Disposable<Stream> stream, string file_name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.PE.Image ReadPortablePdb(Mono.Disposable<Stream> stream, string file_name)
	{
		throw new Exception("禁");
	}

	static ImageReader()
	{
		NETShieldRT.Execute();
	}
}
