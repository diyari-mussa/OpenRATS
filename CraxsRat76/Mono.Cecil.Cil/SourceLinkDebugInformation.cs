using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

internal sealed class SourceLinkDebugInformation : CustomDebugInformation
{
	internal string content;

	public static Guid KindIdentifier = new Guid("{CC110556-A091-4D38-9FEC-25AB9A351A6A}");

	public string Content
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

	public override CustomDebugInformationKind Kind => CustomDebugInformationKind.SourceLink;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SourceLinkDebugInformation(string content)
	{
		throw new Exception("禁");
	}
}
