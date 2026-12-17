using System;
using System.Runtime.CompilerServices;

namespace KeyAuth;

public static class encryption
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string HashHMAC(string enckey, string resp)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string byte_arr_to_str(byte[] ba)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static byte[] str_to_byte_arr(string hex)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool CheckStringsFixedTime(string str1, string str2)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string iv_key()
	{
		throw new Exception("禁");
	}

	static encryption()
	{
		NETShieldRT.Execute();
	}
}
