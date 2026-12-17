using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

internal class MethodCopier
{
	private readonly HarmonyLib.MethodBodyReader reader;

	private readonly List<MethodInfo> transpilers;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal MethodCopier(MethodBase fromMethod, ILGenerator toILGenerator, LocalBuilder[] existingVariables = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void SetDebugging(bool debug)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void SetArgumentShift(bool useShift)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void AddTranspiler(MethodInfo transpiler)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal List<CodeInstruction> Finalize(HarmonyLib.Emitter emitter, List<Label> endLabels, out bool hasReturnCode)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static List<CodeInstruction> GetInstructions(ILGenerator generator, MethodBase method, int maxTranspilers)
	{
		throw new Exception("禁");
	}

	static MethodCopier()
	{
		NETShieldRT.Execute();
	}
}
