using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

internal class PatchJobs<T>
{
	internal class Job
	{
		internal MethodBase original;

		internal T replacement;

		internal List<HarmonyMethod> prefixes;

		internal List<HarmonyMethod> postfixes;

		internal List<HarmonyMethod> transpilers;

		internal List<HarmonyMethod> finalizers;

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void AddPatch(HarmonyLib.AttributePatch patch)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public Job()
		{
			throw new Exception("禁");
		}

		static Job()
		{
			NETShieldRT.Execute();
		}
	}

	internal Dictionary<MethodBase, Job> state;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal Job GetJob(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal List<Job> GetJobs()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal List<T> GetReplacements()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PatchJobs()
	{
		throw new Exception("禁");
	}

	static PatchJobs()
	{
		NETShieldRT.Execute();
	}
}
