using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

internal static class InlineSignatureParser
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static InlineSignature ImportCallSite(Module moduleFrom, byte[] data)
	{
		throw new Exception("禁");
	}

	static InlineSignatureParser()
	{
		NETShieldRT.Execute();
	}
}
