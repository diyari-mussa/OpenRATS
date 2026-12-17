using System;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil;

internal sealed class ArrayType : Mono.Cecil.TypeSpecification
{
	private Collection<Mono.Cecil.ArrayDimension> dimensions;

	public Collection<Mono.Cecil.ArrayDimension> Dimensions
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public int Rank
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public bool IsVector
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public override bool IsValueType
	{
		get
		{
			return false;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	public override string Name
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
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

	private string Suffix
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public override bool IsArray => true;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ArrayType(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ArrayType(TypeReference type, int rank)
	{
		throw new Exception("禁");
	}

	static ArrayType()
	{
		NETShieldRT.Execute();
	}
}
