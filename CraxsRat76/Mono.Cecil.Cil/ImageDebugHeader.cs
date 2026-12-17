using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

public sealed class ImageDebugHeader
{
	private readonly ImageDebugHeaderEntry[] entries;

	public bool HasEntries
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public ImageDebugHeaderEntry[] Entries
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ImageDebugHeader(ImageDebugHeaderEntry[] entries)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ImageDebugHeader()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ImageDebugHeader(ImageDebugHeaderEntry entry)
	{
		throw new Exception("禁");
	}

	static ImageDebugHeader()
	{
		NETShieldRT.Execute();
	}
}
