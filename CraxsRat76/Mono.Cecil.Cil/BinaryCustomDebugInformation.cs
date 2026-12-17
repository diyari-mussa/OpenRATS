using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Cil;

internal sealed class BinaryCustomDebugInformation : CustomDebugInformation
{
	private byte[] data;

	public byte[] Data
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

	public override CustomDebugInformationKind Kind => CustomDebugInformationKind.Binary;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public BinaryCustomDebugInformation(Guid identifier, byte[] data)
	{
		throw new Exception("禁");
	}

	static BinaryCustomDebugInformation()
	{
		NETShieldRT.Execute();
	}
}
