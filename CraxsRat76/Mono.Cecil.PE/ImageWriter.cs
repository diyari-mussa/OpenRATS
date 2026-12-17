using System;
using System.IO;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using Mono.Cecil.Metadata;

namespace Mono.Cecil.PE;

internal sealed class ImageWriter : Mono.Cecil.PE.BinaryStreamWriter
{
	private readonly ModuleDefinition module;

	private readonly Mono.Cecil.MetadataBuilder metadata;

	private readonly Mono.Cecil.PE.TextMap text_map;

	internal readonly Mono.Disposable<Stream> stream;

	private readonly string runtime_version;

	private ImageDebugHeader debug_header;

	private Mono.Cecil.PE.ByteBuffer win32_resources;

	private const uint pe_header_size = 152u;

	private const uint section_header_size = 40u;

	private const uint file_alignment = 512u;

	private const uint section_alignment = 8192u;

	private const ulong image_base = 4194304uL;

	internal const uint text_rva = 8192u;

	private readonly bool pe64;

	private readonly bool has_reloc;

	internal Mono.Cecil.PE.Section text;

	internal Mono.Cecil.PE.Section rsrc;

	internal Mono.Cecil.PE.Section reloc;

	private ushort sections;

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ImageWriter(ModuleDefinition module, string runtime_version, Mono.Cecil.MetadataBuilder metadata, Mono.Disposable<Stream> stream, bool metadataOnly = false)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void GetDebugHeader()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void GetWin32Resources()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.PE.ImageWriter CreateWriter(ModuleDefinition module, Mono.Cecil.MetadataBuilder metadata, Mono.Disposable<Stream> stream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.PE.ImageWriter CreateDebugWriter(ModuleDefinition module, Mono.Cecil.MetadataBuilder metadata, Mono.Disposable<Stream> stream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void BuildSections()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.PE.Section CreateSection(string name, uint size, Mono.Cecil.PE.Section previous)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint Align(uint value, uint align)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteDOSHeader()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ushort SizeOfOptionalHeader()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WritePEFileHeader()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.PE.Section LastSection()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteOptionalHeaders()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteZeroDataDirectory()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ushort GetSubSystem()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteSectionHeaders()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteSection(Mono.Cecil.PE.Section section, uint characteristics)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint GetRVAFileOffset(Mono.Cecil.PE.Section section, uint rva)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void MoveTo(uint pointer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void MoveToRVA(Mono.Cecil.PE.Section section, uint rva)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void MoveToRVA(Mono.Cecil.PE.TextSegment segment)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteRVA(uint rva)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PrepareSection(Mono.Cecil.PE.Section section)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteText()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint GetMetadataLength()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteMetadataHeader()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ushort GetStreamCount()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteStreamHeader(ref uint offset, Mono.Cecil.PE.TextSegment heap, string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int GetZeroTerminatedStringLength(string @string)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static byte[] GetZeroTerminatedString(string @string)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static byte[] GetSimpleString(string @string)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static byte[] GetString(string @string, int length)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteMetadata()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteHeap(Mono.Cecil.PE.TextSegment heap, Mono.Cecil.Metadata.HeapBuffer buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteDebugDirectory()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteImportDirectory()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] GetRuntimeMain()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteStartupStub()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteRsrc()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteReloc()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteImage()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void BuildTextMap()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void BuildMetadataTextMap()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint GetStartupStubLength()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int GetMetadataHeaderLength(string runtimeVersion)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int GetStrongNameLength()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Mono.Cecil.PE.DataDirectory GetStrongNameSignatureDirectory()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public uint GetHeaderSize()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PatchWin32Resources(Mono.Cecil.PE.ByteBuffer resources)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PatchResourceDirectoryTable(Mono.Cecil.PE.ByteBuffer resources)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PatchResourceDirectoryEntry(Mono.Cecil.PE.ByteBuffer resources)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PatchResourceDataEntry(Mono.Cecil.PE.ByteBuffer resources)
	{
		throw new Exception("禁");
	}

	static ImageWriter()
	{
		NETShieldRT.Execute();
	}
}
