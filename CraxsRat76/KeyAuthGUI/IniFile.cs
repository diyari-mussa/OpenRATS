using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace KeyAuthGUI;

public class IniFile
{
	private string Path;

	private string EXE;

	[DllImport("kernel32", CharSet = CharSet.Unicode)]
	private static extern long WritePrivateProfileString(string Section, string Key, string Value, string FilePath);

	[DllImport("kernel32", CharSet = CharSet.Unicode)]
	private static extern int GetPrivateProfileString(string Section, string Key, string Default, StringBuilder RetVal, int Size, string FilePath);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IniFile(string IniPath = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string Read(string Key, string Section = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Write(string Key, string Value, string Section = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DeleteKey(string Key, string Section = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DeleteSection(string Section = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool KeyExists(string Key, string Section = null)
	{
		throw new Exception("禁");
	}

	static IniFile()
	{
		NETShieldRT.Execute();
	}
}
