using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using MonoMod.Utils;

namespace HarmonyLib;

internal class MethodPatcher
{
	private const string INSTANCE_PARAM = "__instance";

	private const string ORIGINAL_METHOD_PARAM = "__originalMethod";

	private const string ARGS_ARRAY_VAR = "__args";

	private const string RESULT_VAR = "__result";

	private const string STATE_VAR = "__state";

	private const string EXCEPTION_VAR = "__exception";

	private const string RUN_ORIGINAL_VAR = "__runOriginal";

	private const string PARAM_INDEX_PREFIX = "__";

	private const string INSTANCE_FIELD_PREFIX = "___";

	private readonly bool debug;

	private readonly MethodBase original;

	private readonly MethodBase source;

	private readonly List<MethodInfo> prefixes;

	private readonly List<MethodInfo> postfixes;

	private readonly List<MethodInfo> transpilers;

	private readonly List<MethodInfo> finalizers;

	private readonly int idx;

	private readonly bool useStructReturnBuffer;

	private readonly Type returnType;

	private readonly DynamicMethodDefinition patch;

	private readonly ILGenerator il;

	private readonly HarmonyLib.Emitter emitter;

	private static readonly MethodInfo m_GetMethodFromHandle1 = typeof(MethodBase).GetMethod("GetMethodFromHandle", new Type[1] { typeof(RuntimeMethodHandle) });

	private static readonly MethodInfo m_GetMethodFromHandle2 = typeof(MethodBase).GetMethod("GetMethodFromHandle", new Type[2]
	{
		typeof(RuntimeMethodHandle),
		typeof(RuntimeTypeHandle)
	});

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal MethodPatcher(MethodBase original, MethodBase source, List<MethodInfo> prefixes, List<MethodInfo> postfixes, List<MethodInfo> transpilers, List<MethodInfo> finalizers, bool debug)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal MethodInfo CreateReplacement(out Dictionary<int, CodeInstruction> finalInstructions)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static DynamicMethodDefinition CreateDynamicMethod(MethodBase original, string suffix, bool debug)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static LocalBuilder[] DeclareLocalVariables(ILGenerator il, MethodBase member)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private LocalBuilder DeclareLocalVariable(Type type, bool isReturnValue = false)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static OpCode LoadIndOpCodeFor(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static OpCode StoreIndOpCodeFor(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeOutParameter(int argIndex, Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool EmitOriginalBaseMethod()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void EmitCallParameter(MethodInfo patch, Dictionary<string, LocalBuilder> variables, LocalBuilder runOriginalVariable, bool allowFirsParamPassthrough, out LocalBuilder tmpObjectVar, List<KeyValuePair<LocalBuilder, Type>> tmpBoxVars)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool PrefixAffectsOriginal(MethodInfo fix)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddPrefixes(Dictionary<string, LocalBuilder> variables, LocalBuilder runOriginalVariable)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool AddPostfixes(Dictionary<string, LocalBuilder> variables, LocalBuilder runOriginalVariable, bool passthroughPatches)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool AddFinalizers(Dictionary<string, LocalBuilder> variables, LocalBuilder runOriginalVariable, bool catchExceptions)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PrepareArgumentArray()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void RestoreArgumentArray(Dictionary<string, LocalBuilder> variables)
	{
		throw new Exception("禁");
	}
}
