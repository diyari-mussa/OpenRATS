using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

public sealed class ImageDebugHeaderEntry
{
	private ImageDebugDirectory directory;

	private readonly byte[] data;

	public ImageDebugDirectory Directory
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		internal set
		{
			throw new Exception("禁");
		}
	}

	public byte[] Data
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ImageDebugHeaderEntry(ImageDebugDirectory directory, byte[] data)
	{
		throw new Exception("禁");
	}

	static ImageDebugHeaderEntry()
	{
		NETShieldRT.Execute();
	}
}
