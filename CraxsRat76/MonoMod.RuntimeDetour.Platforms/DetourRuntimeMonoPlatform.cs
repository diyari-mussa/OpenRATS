using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace MonoMod.RuntimeDetour.Platforms;

internal class DetourRuntimeMonoPlatform : DetourRuntimeILPlatform
{
	private static readonly object[] _NoArgs = new object[0];

	private static readonly MethodInfo _DynamicMethod_CreateDynMethod = typeof(DynamicMethod).GetMethod("CreateDynMethod", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo _DynamicMethod_mhandle = typeof(DynamicMethod).GetField("mhandle", BindingFlags.Instance | BindingFlags.NonPublic);

	public override bool OnMethodCompiledWillBeCalled => false;

	public override event OnMethodCompiledEvent OnMethodCompiled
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

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override RuntimeMethodHandle GetMethodHandle(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void DisableInlining(MethodBase method, RuntimeMethodHandle handle)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DetourRuntimeMonoPlatform()
	{
		throw new Exception("禁");
	}
}
