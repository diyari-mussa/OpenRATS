using System;
using System.Runtime.CompilerServices;

internal class BlurifPrivAttribute : Attribute
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public BlurifPrivAttribute(string P_0)
	{
		throw new Exception("禁");
	}

	static BlurifPrivAttribute()
	{
		NETShieldRT.Execute();
	}
}
