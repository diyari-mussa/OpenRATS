using System;
using System.Drawing;
using System.Drawing.Text;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Craxs_Rat;

[StandardModule]
internal sealed class CustomFont
{
	private static PrivateFontCollection privateFonts;

	public static Font LoadFont
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static CustomFont()
	{
		/*calli with instance method signature not supportd*/;
	}
}
