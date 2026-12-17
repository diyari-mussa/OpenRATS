using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal abstract class MetadataTable
{
	public abstract int Length { get; }

	public bool IsLarge
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public abstract void Write(Mono.Cecil.Metadata.TableHeapBuffer buffer);

	public abstract void Sort();

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected MetadataTable()
	{
		throw new Exception("禁");
	}

	static MetadataTable()
	{
		NETShieldRT.Execute();
	}
}
internal abstract class MetadataTable<TRow> : Mono.Cecil.MetadataTable where TRow : struct
{
	internal TRow[] rows;

	internal int length;

	public sealed override int Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int AddRow(TRow row)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Grow()
	{
		throw new Exception("禁");
	}

	public override void Sort()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected MetadataTable()
	{
		throw new Exception("禁");
	}

	static MetadataTable()
	{
		NETShieldRT.Execute();
	}
}
