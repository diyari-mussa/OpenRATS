using System;
using System.Media;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Craxs_Rat;

[StandardModule]
internal sealed class Notif_Sound
{
	public static bool multi;

	public static SoundPlayer aMedia;

	public static MultiSounds Snds;

	private static string path_File;

	public static int id;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Notif_Sound()
	{
		/*calli with instance method signature not supportd*/;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string getsoundpath()
	{
		throw new Exception("禁");
	}
}
