using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils;

internal static class GCListener
{
	private sealed class CollectionDummy
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		~CollectionDummy()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public CollectionDummy()
		{
			throw new Exception("禁");
		}

		static CollectionDummy()
		{
			NETShieldRT.Execute();
		}
	}

	private static bool Unloading;

	public static event Action OnCollect
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			throw new Exception("禁");
		}
	}

	static GCListener()
	{
		new CollectionDummy();
	}
}
