using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil;

public sealed class ImportDebugInformation : DebugInformation
{
	internal ImportDebugInformation parent;

	internal Collection<ImportTarget> targets;

	public bool HasTargets
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Collection<ImportTarget> Targets
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public ImportDebugInformation Parent
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ImportDebugInformation()
	{
		throw new Exception("禁");
	}

	static ImportDebugInformation()
	{
		NETShieldRT.Execute();
	}
}
