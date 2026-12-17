using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace Mono.Security.Cryptography;

internal static class CryptoConvert
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int ToInt32LE(byte[] bytes, int offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint ToUInt32LE(byte[] bytes, int offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static byte[] GetBytesLE(int val)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static byte[] Trim(byte[] array)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static RSA FromCapiPrivateKeyBlob(byte[] blob, int offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static RSA FromCapiPublicKeyBlob(byte[] blob, int offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static RSA FromCapiKeyBlob(byte[] blob)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static RSA FromCapiKeyBlob(byte[] blob, int offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static byte[] ToCapiPublicKeyBlob(RSA rsa)
	{
		throw new Exception("禁");
	}

	static CryptoConvert()
	{
		NETShieldRT.Execute();
	}
}
