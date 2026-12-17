using System;
using System.Runtime.CompilerServices;

namespace Mono;

internal static class Disposable
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Disposable<T> Owned<T>(T value) where T : class, IDisposable
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Disposable<T> NotOwned<T>(T value) where T : class, IDisposable
	{
		throw new Exception("禁");
	}

	static Disposable()
	{
		NETShieldRT.Execute();
	}
}
internal struct Disposable<T> : IDisposable where T : class, IDisposable
{
	internal readonly T value;

	private readonly bool owned;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Disposable(T value, bool owned)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Dispose()
	{
		throw new Exception("禁");
	}

	static Disposable()
	{
		NETShieldRT.Execute();
	}
}
