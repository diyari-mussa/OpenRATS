using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Craxs_Rat;

[StandardModule]
internal sealed class CraxsAlert
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ShowCustome(string msg, Bitmap img, Color backcolor, Color rondcolor)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ShowSucess(string msg)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ShowWarning(string msg)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Showinformation(string msg)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ShowError(string msg)
	{
		throw new Exception("禁");
	}

	static CraxsAlert()
	{
		NETShieldRT.Execute();
	}
}
