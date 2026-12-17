using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil;

public sealed class SecurityDeclaration
{
	internal readonly uint signature;

	private byte[] blob;

	private readonly ModuleDefinition module;

	internal bool resolved;

	private SecurityAction action;

	internal Collection<SecurityAttribute> security_attributes;

	public SecurityAction Action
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

	public bool HasSecurityAttributes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Collection<SecurityAttribute> SecurityAttributes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	internal bool HasImage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal SecurityDeclaration(SecurityAction action, uint signature, ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SecurityDeclaration(SecurityAction action)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SecurityDeclaration(SecurityAction action, byte[] blob)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public byte[] GetBlob()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Resolve()
	{
		throw new Exception("禁");
	}

	static SecurityDeclaration()
	{
		NETShieldRT.Execute();
	}
}
