using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil;

public abstract class DebugInformation : IMetadataTokenProvider, Mono.Cecil.Cil.ICustomDebugInformationProvider
{
	internal MetadataToken token;

	internal Collection<CustomDebugInformation> custom_infos;

	public MetadataToken MetadataToken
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

	public bool HasCustomDebugInformations
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Collection<CustomDebugInformation> CustomDebugInformations
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal DebugInformation()
	{
		throw new Exception("禁");
	}

	static DebugInformation()
	{
		NETShieldRT.Execute();
	}
}
