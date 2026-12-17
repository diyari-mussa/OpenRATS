using System;
using System.IO;
using System.Runtime.CompilerServices;
using Mono.Cecil.PE;

namespace Mono.Cecil;

internal static class CryptoService
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static byte[] GetPublicKey(WriterParameters parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void StrongName(Stream stream, Mono.Cecil.PE.ImageWriter writer, WriterParameters parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void PatchStrongName(Stream stream, int strong_name_pointer, byte[] strong_name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static byte[] CreateStrongName(WriterParameters parameters, byte[] hash)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static byte[] HashStream(Stream stream, Mono.Cecil.PE.ImageWriter writer, out int strong_name_pointer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void CopyStreamChunk(Stream stream, Stream dest_stream, byte[] buffer, int length)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static byte[] ComputeHash(string file)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static byte[] ComputeHash(Stream stream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static byte[] ComputeHash(params Mono.Cecil.PE.ByteBuffer[] buffers)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Guid ComputeGuid(byte[] hash)
	{
		throw new Exception("禁");
	}

	static CryptoService()
	{
		NETShieldRT.Execute();
	}
}
