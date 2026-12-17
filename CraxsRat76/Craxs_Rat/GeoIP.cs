using System;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Craxs_Rat;

public class GeoIP
{
	public MemoryStream MS;

	private static long CountryBegin;

	public string[] CountryName;

	public string[] CountryCode;

	public string[] CountryNump;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static GeoIP()
	{
		/*calli with instance method signature not supportd*/;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public GeoIP(MemoryStream mss)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public GeoIP(string FileLocationd)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	private long ConvertIPAddressToNumber(IPAddress IPA)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	public string LookupCountryCode(IPAddress IPA)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string LookupCountryNump(IPAddress IPA)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string LookupCountryNump(string IPAa)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	public string LookupCountryCode(string IPA)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string LookupCountryName(IPAddress addr)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string LookupCountryName(string IPA)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private long vbShiftLeft(long Value, int Count)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	private long vbShiftRight(long Value, int Count)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private long SeekCountry(long StartOffset, long IPNumber, int SearchDepth)
	{
		throw new Exception("禁");
	}
}
