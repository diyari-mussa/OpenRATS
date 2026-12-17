using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils;

internal sealed class DMDCecilGenerator : DMDGenerator<MonoMod.Utils.DMDCecilGenerator>
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override MethodInfo _Generate(DynamicMethodDefinition dmd, object context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DMDCecilGenerator()
	{
		throw new Exception("禁");
	}

	static DMDCecilGenerator()
	{
		NETShieldRT.Execute();
	}
}
