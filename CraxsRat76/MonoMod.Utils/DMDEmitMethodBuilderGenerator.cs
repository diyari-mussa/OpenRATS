using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils;

internal sealed class DMDEmitMethodBuilderGenerator : DMDGenerator<MonoMod.Utils.DMDEmitMethodBuilderGenerator>
{
	private static readonly bool _MBCanRunAndCollect = Enum.IsDefined(typeof(AssemblyBuilderAccess), "RunAndCollect");

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override MethodInfo _Generate(DynamicMethodDefinition dmd, object context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MethodBuilder GenerateMethodBuilder(DynamicMethodDefinition dmd, TypeBuilder typeBuilder)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DMDEmitMethodBuilderGenerator()
	{
		throw new Exception("禁");
	}
}
