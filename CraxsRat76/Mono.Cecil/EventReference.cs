using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

public abstract class EventReference : MemberReference
{
	private TypeReference event_type;

	public TypeReference EventType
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

	public override string FullName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected EventReference(string name, TypeReference eventType)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override IMemberDefinition ResolveDefinition()
	{
		throw new Exception("禁");
	}

	public new abstract EventDefinition Resolve();

	static EventReference()
	{
		NETShieldRT.Execute();
	}
}
