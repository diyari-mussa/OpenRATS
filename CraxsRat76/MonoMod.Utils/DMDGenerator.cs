using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils;

public abstract class DMDGenerator<TSelf> : MonoMod.Utils._IDMDGenerator where TSelf : DMDGenerator<TSelf>, new()
{
	private static TSelf _Instance;

	protected abstract MethodInfo _Generate(DynamicMethodDefinition dmd, object context);

	[MethodImpl(MethodImplOptions.NoInlining)]
	MethodInfo MonoMod.Utils._IDMDGenerator.Generate(DynamicMethodDefinition dmd, object context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MethodInfo Generate(DynamicMethodDefinition dmd, object context = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static MethodInfo _Postbuild(MethodInfo mi)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected DMDGenerator()
	{
		throw new Exception("禁");
	}

	static DMDGenerator()
	{
		NETShieldRT.Execute();
	}
}
