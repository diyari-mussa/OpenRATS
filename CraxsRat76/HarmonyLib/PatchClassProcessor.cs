using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

public class PatchClassProcessor
{
	private readonly Harmony instance;

	private readonly Type containerType;

	private readonly HarmonyMethod containerAttributes;

	private readonly Dictionary<Type, MethodInfo> auxilaryMethods;

	private readonly List<HarmonyLib.AttributePatch> patchMethods;

	private static readonly List<Type> auxilaryTypes = new List<Type>
	{
		typeof(HarmonyPrepare),
		typeof(HarmonyCleanup),
		typeof(HarmonyTargetMethod),
		typeof(HarmonyTargetMethods)
	};

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PatchClassProcessor(Harmony instance, Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<MethodInfo> Patch()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReversePatch(ref MethodBase lastOriginal)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private List<MethodInfo> BulkPatch(List<MethodBase> originals, ref MethodBase lastOriginal)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private List<MethodInfo> PatchWithAttributes(ref MethodBase lastOriginal)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ProcessPatchJob(HarmonyLib.PatchJobs<MethodInfo>.Job job)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private List<MethodBase> GetBulkMethods()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReportException(Exception exception, MethodBase original)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private T RunMethod<S, T>(T defaultIfNotExisting, T defaultIfFailing, Func<T, string> failOnResult = null, params object[] parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void RunMethod<S>(ref Exception exception, params object[] parameters)
	{
		throw new Exception("禁");
	}
}
