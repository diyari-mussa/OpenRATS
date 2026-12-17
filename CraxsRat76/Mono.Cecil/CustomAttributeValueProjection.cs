using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil;

internal sealed class CustomAttributeValueProjection
{
	public readonly AttributeTargets Targets;

	public readonly Mono.Cecil.CustomAttributeValueTreatment Treatment;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CustomAttributeValueProjection(AttributeTargets targets, Mono.Cecil.CustomAttributeValueTreatment treatment)
	{
		throw new Exception("禁");
	}

	static CustomAttributeValueProjection()
	{
		NETShieldRT.Execute();
	}
}
