using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil;

public sealed class MethodDebugInformation : DebugInformation
{
	internal MethodDefinition method;

	internal Collection<SequencePoint> sequence_points;

	internal ScopeDebugInformation scope;

	internal MethodDefinition kickoff_method;

	internal int code_size;

	internal MetadataToken local_var_token;

	public MethodDefinition Method
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public bool HasSequencePoints
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Collection<SequencePoint> SequencePoints
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public ScopeDebugInformation Scope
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

	public MethodDefinition StateMachineKickOffMethod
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
	internal MethodDebugInformation(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SequencePoint GetSequencePoint(Instruction instruction)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IDictionary<Instruction, SequencePoint> GetSequencePointMapping()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<ScopeDebugInformation> GetScopes()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static IEnumerable<ScopeDebugInformation> GetScopes(IList<ScopeDebugInformation> scopes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetName(VariableDefinition variable, out string name)
	{
		throw new Exception("禁");
	}

	static MethodDebugInformation()
	{
		NETShieldRT.Execute();
	}
}
