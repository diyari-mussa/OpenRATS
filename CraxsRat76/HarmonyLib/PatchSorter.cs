using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

internal class PatchSorter
{
	private class PatchSortingWrapper : IComparable
	{
		internal readonly HashSet<PatchSortingWrapper> after;

		internal readonly HashSet<PatchSortingWrapper> before;

		internal readonly Patch innerPatch;

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal PatchSortingWrapper(Patch patch)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int CompareTo(object obj)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public override bool Equals(object obj)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public override int GetHashCode()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void AddBeforeDependency(IEnumerable<PatchSortingWrapper> dependencies)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void AddAfterDependency(IEnumerable<PatchSortingWrapper> dependencies)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void RemoveAfterDependency(PatchSortingWrapper afterNode)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void RemoveBeforeDependency(PatchSortingWrapper beforeNode)
		{
			throw new Exception("禁");
		}

		static PatchSortingWrapper()
		{
			NETShieldRT.Execute();
		}
	}

	internal class PatchDetailedComparer : IEqualityComparer<Patch>
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		public bool Equals(Patch x, Patch y)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int GetHashCode(Patch obj)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public PatchDetailedComparer()
		{
			throw new Exception("禁");
		}

		static PatchDetailedComparer()
		{
			NETShieldRT.Execute();
		}
	}

	private List<PatchSortingWrapper> patches;

	private HashSet<PatchSortingWrapper> handledPatches;

	private List<PatchSortingWrapper> result;

	private List<PatchSortingWrapper> waitingList;

	internal Patch[] sortedPatchArray;

	private readonly bool debug;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal PatchSorter(Patch[] patches, bool debug)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal List<MethodInfo> Sort(MethodBase original)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal bool ComparePatchLists(Patch[] patches)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void CullDependency()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ProcessWaitingList()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddNodeToResult(PatchSortingWrapper node)
	{
		throw new Exception("禁");
	}

	static PatchSorter()
	{
		NETShieldRT.Execute();
	}
}
