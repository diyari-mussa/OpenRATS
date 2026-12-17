using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

public abstract class CustomDebugInformation : DebugInformation
{
	private Guid identifier;

	public Guid Identifier
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public abstract CustomDebugInformationKind Kind { get; }

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal CustomDebugInformation(Guid identifier)
	{
		throw new Exception("禁");
	}

	static CustomDebugInformation()
	{
		NETShieldRT.Execute();
	}
}
