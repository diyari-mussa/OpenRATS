using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal sealed class EmbeddedResource : Resource
{
	private readonly Mono.Cecil.MetadataReader reader;

	private uint? offset;

	private byte[] data;

	private Stream stream;

	public override ResourceType ResourceType => ResourceType.Embedded;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public EmbeddedResource(string name, ManifestResourceAttributes attributes, byte[] data)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public EmbeddedResource(string name, ManifestResourceAttributes attributes, Stream stream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal EmbeddedResource(string name, ManifestResourceAttributes attributes, uint offset, Mono.Cecil.MetadataReader reader)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Stream GetResourceStream()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public byte[] GetResourceData()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static byte[] ReadStream(Stream stream)
	{
		throw new Exception("禁");
	}

	static EmbeddedResource()
	{
		NETShieldRT.Execute();
	}
}
