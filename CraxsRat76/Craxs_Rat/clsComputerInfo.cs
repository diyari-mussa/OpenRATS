using System;
using System.Runtime.CompilerServices;

namespace Craxs_Rat;

public class clsComputerInfo
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public clsComputerInfo()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GetSerialNumber()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GetProcessorID()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GenerateHash(string input)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static string GetVolumeSerial(string strDriveLetter = "C")
	{
		throw new Exception("禁");
	}

	static clsComputerInfo()
	{
		NETShieldRT.Execute();
	}
}
