using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Mono.Cecil;

namespace MonoMod.Utils;

internal class DynamicMethodReference : MethodReference
{
	public MethodInfo DynamicMethod;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DynamicMethodReference(ModuleDefinition module, MethodInfo dm)
	{
		throw new Exception("禁");
	}

	static DynamicMethodReference()
	{
		NETShieldRT.Execute();
	}
}
