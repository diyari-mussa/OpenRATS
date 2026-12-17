using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;

namespace MonoMod;

internal static class MMDbgLog
{
	public static readonly string Tag;

	public static TextWriter Writer;

	public static bool Debugging;

	static MMDbgLog()
	{
		Tag = typeof(MonoMod.MMDbgLog).Assembly.GetName().Name;
		if (Environment.GetEnvironmentVariable("MONOMOD_DBGLOG") == "1" || Environment.GetEnvironmentVariable("MONOMOD_DBGLOG")?.ToLower(CultureInfo.InvariantCulture)?.Contains(Tag.ToLower(CultureInfo.InvariantCulture), StringComparison.Ordinal) == true)
		{
			Start();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void WaitForDebugger()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Start()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Log(string str)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static T Log<T>(string str, T value)
	{
		throw new Exception("禁");
	}
}
