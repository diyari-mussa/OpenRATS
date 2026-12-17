using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils;

internal sealed class WeakReferenceComparer : EqualityComparer<WeakReference>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Equals(WeakReference x, WeakReference y)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int GetHashCode(WeakReference obj)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public WeakReferenceComparer()
	{
		throw new Exception("禁");
	}

	static WeakReferenceComparer()
	{
		NETShieldRT.Execute();
	}
}
