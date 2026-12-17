using System;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Craxs_Rat.My;

[DebuggerNonUserCode]
[StandardModule]
[HideModuleName]
[CompilerGenerated]
internal sealed class MySettingsProperty
{
	[HelpKeyword("My.Settings")]
	internal static MySettings Settings
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	static MySettingsProperty()
	{
		NETShieldRT.Execute();
	}
}
