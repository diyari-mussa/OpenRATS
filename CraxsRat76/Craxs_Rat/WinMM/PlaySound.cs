using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace WinMM;

public sealed class PlaySound
{
	private PlaySound()
	{
	}

	public static void PlaySystemSound(string systemSoundName)
	{
		if (NativeMethods.PlaySound(systemSoundName, (IntPtr)0, NativeMethods.PLAYSOUNDFLAGS.SND_ASYNC | NativeMethods.PLAYSOUNDFLAGS.SND_NODEFAULT | NativeMethods.PLAYSOUNDFLAGS.SND_PURGE | NativeMethods.PLAYSOUNDFLAGS.SND_ALIAS) == 0)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
	}

	public static void StopAllSounds()
	{
		if (NativeMethods.PlaySound(null, (IntPtr)0, NativeMethods.PLAYSOUNDFLAGS.SND_PURGE) == 0)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
	}

	public static void PlaySoundFile(string soundFileName)
	{
		if (NativeMethods.PlaySound(soundFileName, (IntPtr)0, NativeMethods.PLAYSOUNDFLAGS.SND_ASYNC | NativeMethods.PLAYSOUNDFLAGS.SND_NODEFAULT | NativeMethods.PLAYSOUNDFLAGS.SND_PURGE | NativeMethods.PLAYSOUNDFLAGS.SND_FILENAME) == 0)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
	}
}
