using System;
using System.Drawing;
using System.Runtime.CompilerServices;

namespace Craxs_Rat;

public sealed class Notifications
{
	public Bitmap FLAG;

	public string TEXT;

	public int sizeHeight;

	public DateTime start;

	public bool startTime;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Notifications()
	{
		throw new Exception("禁");
	}

	static Notifications()
	{
		NETShieldRT.Execute();
	}
}
