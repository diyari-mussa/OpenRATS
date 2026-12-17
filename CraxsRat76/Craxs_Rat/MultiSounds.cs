using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Craxs_Rat;

public class MultiSounds
{
	private Dictionary<string, string> Snds;

	private int sndcnt;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MultiSounds()
	{
		throw new Exception("禁");
	}

	[DllImport("winmm.dll")]
	private static extern int mciSendStringW([MarshalAs(UnmanagedType.LPTStr)] string lpszCommand, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder lpszReturnString, uint cchReturn, IntPtr hwndCallback);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool AddSound(string SoundName, string SndFilePath)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Play(string SoundName)
	{
		throw new Exception("禁");
	}

	static MultiSounds()
	{
		NETShieldRT.Execute();
	}
}
