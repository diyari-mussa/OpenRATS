using System;
using System.Runtime.CompilerServices;

namespace Mono.Cecil.Metadata;

internal struct Row<T1, T2>
{
	internal T1 Col1;

	internal T2 Col2;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Row(T1 col1, T2 col2)
	{
		throw new Exception("禁");
	}

	static Row()
	{
		NETShieldRT.Execute();
	}
}
internal struct Row<T1, T2, T3>
{
	internal T1 Col1;

	internal T2 Col2;

	internal T3 Col3;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Row(T1 col1, T2 col2, T3 col3)
	{
		throw new Exception("禁");
	}

	static Row()
	{
		NETShieldRT.Execute();
	}
}
internal struct Row<T1, T2, T3, T4>
{
	internal T1 Col1;

	internal T2 Col2;

	internal T3 Col3;

	internal T4 Col4;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Row(T1 col1, T2 col2, T3 col3, T4 col4)
	{
		throw new Exception("禁");
	}

	static Row()
	{
		NETShieldRT.Execute();
	}
}
internal struct Row<T1, T2, T3, T4, T5>
{
	internal T1 Col1;

	internal T2 Col2;

	internal T3 Col3;

	internal T4 Col4;

	internal T5 Col5;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Row(T1 col1, T2 col2, T3 col3, T4 col4, T5 col5)
	{
		throw new Exception("禁");
	}

	static Row()
	{
		NETShieldRT.Execute();
	}
}
internal struct Row<T1, T2, T3, T4, T5, T6>
{
	internal T1 Col1;

	internal T2 Col2;

	internal T3 Col3;

	internal T4 Col4;

	internal T5 Col5;

	internal T6 Col6;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Row(T1 col1, T2 col2, T3 col3, T4 col4, T5 col5, T6 col6)
	{
		throw new Exception("禁");
	}

	static Row()
	{
		NETShieldRT.Execute();
	}
}
internal struct Row<T1, T2, T3, T4, T5, T6, T7, T8, T9>
{
	internal T1 Col1;

	internal T2 Col2;

	internal T3 Col3;

	internal T4 Col4;

	internal T5 Col5;

	internal T6 Col6;

	internal T7 Col7;

	internal T8 Col8;

	internal T9 Col9;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Row(T1 col1, T2 col2, T3 col3, T4 col4, T5 col5, T6 col6, T7 col7, T8 col8, T9 col9)
	{
		throw new Exception("禁");
	}

	static Row()
	{
		NETShieldRT.Execute();
	}
}
