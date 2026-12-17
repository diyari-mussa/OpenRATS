using System;
using System.Runtime.CompilerServices;

namespace Craxs_Rat.Craxs_Rat.Security;

public class AlertGeneral
{
	public static bool NotepadStyle;

	public static bool AutoClose;

	public static int AutoCloseTime;

	public static string NotepadPath;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AlertGeneral()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Show(string content)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static AlertGeneral()
	{
		/*calli with instance method signature not supportd*/;
	}
}
