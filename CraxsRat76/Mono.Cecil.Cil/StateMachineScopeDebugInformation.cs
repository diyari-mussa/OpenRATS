using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil;

internal sealed class StateMachineScopeDebugInformation : CustomDebugInformation
{
	internal Collection<Mono.Cecil.Cil.StateMachineScope> scopes;

	public static Guid KindIdentifier = new Guid("{6DA9A61E-F8C7-4874-BE62-68BC5630DF71}");

	public Collection<Mono.Cecil.Cil.StateMachineScope> Scopes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public override CustomDebugInformationKind Kind => CustomDebugInformationKind.StateMachineScope;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public StateMachineScopeDebugInformation()
	{
		throw new Exception("禁");
	}
}
