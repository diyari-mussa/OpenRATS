using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

internal class ByteBuffer
{
	internal byte[] buffer;

	internal int position;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal ByteBuffer(byte[] buffer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte ReadByte()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] ReadBytes(int length)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal short ReadInt16()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal int ReadInt32()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal long ReadInt64()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal float ReadSingle()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal double ReadDouble()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void CheckCanRead(int count)
	{
		throw new Exception("禁");
	}

	static ByteBuffer()
	{
		NETShieldRT.Execute();
	}
}
