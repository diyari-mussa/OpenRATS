using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Craxs_Rat.Craxs_Rat.Security;

public class SandBox
{
	public static bool SelfDelete;

	public static bool ShowAlert;

	public static string AlertMessage;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static SandBox()
	{
		/*calli with instance method signature not supportd*/;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SandBox()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Parse(Process CurrentProcess)
	{
		throw new Exception("禁");
	}
}
