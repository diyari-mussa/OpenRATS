using System;
using System.IO;
using System.Runtime.CompilerServices;

internal class _6E503F61
{
	private readonly int[] _43172876;

	private readonly double[] _6A180B4E;

	private readonly int _69080E2B;

	private readonly double _624B5F2F;

	private Type[] _194B2A66;

	private Type _1A5E734F;

	public _6E503F61(BinaryReader _624E3104)
	{
		_43172876 = new int[_624E3104.ReadInt32()];
		_6A180B4E = new double[_43172876.Length];
		for (int i = 0; i < _43172876.Length; i++)
		{
			_43172876[i] = _624E3104.ReadInt32();
			_6A180B4E[i] = _624E3104.ReadDouble();
		}
		_69080E2B = _624E3104.ReadInt32();
		_624B5F2F = _624E3104.ReadDouble();
	}

	[SpecialName]
	public Type[] _7259724D()
	{
		if (_194B2A66 != null)
		{
			return _194B2A66;
		}
		Type[] array = new Type[_43172876.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = _2A45355C._6D437619.ResolveType(_7563060A._06576F31(_43172876[i], _6A180B4E[i]));
		}
		_194B2A66 = array;
		return array;
	}

	[SpecialName]
	public Type _4D3C6D25()
	{
		return _1A5E734F ?? (_1A5E734F = _2A45355C._6D437619.ResolveType(_7563060A._06576F31(_69080E2B, _624B5F2F)));
	}
}
