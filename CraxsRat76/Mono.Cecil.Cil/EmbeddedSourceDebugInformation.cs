using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

internal sealed class EmbeddedSourceDebugInformation : CustomDebugInformation
{
	internal uint index;

	internal Mono.Cecil.MetadataReader debug_reader;

	internal bool resolved;

	internal byte[] content;

	internal bool compress;

	public static Guid KindIdentifier = new Guid("{0E8A571B-6926-466E-B4AD-8AB04611F5FE}");

	public byte[] Content
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	public bool Compress
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	public override CustomDebugInformationKind Kind => CustomDebugInformationKind.EmbeddedSource;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal EmbeddedSourceDebugInformation(uint index, Mono.Cecil.MetadataReader debug_reader)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public EmbeddedSourceDebugInformation(byte[] content, bool compress)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] ReadRawEmbeddedSourceDebugInformation()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Resolve()
	{
		throw new Exception("禁");
	}
}
