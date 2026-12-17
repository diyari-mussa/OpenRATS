using System;
using System.Runtime.CompilerServices;

internal class _1B49664D : _661D0257
{
	[SpecialName]
	public byte _73040C5C()
	{
		return _2A45355C._4256135E._532E0B78()._44365A08()._48546E01;
	}

	public unsafe void _4C162417(_213A146D _2033602A, out _44070305 _22244079)
	{
		uint num = _2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._334C2A32();
		_2E2B684F _2E2B684F2 = _2033602A._36623427._64327137(num--);
		_2E2B684F _566C1E = _2033602A._36623427._64327137(num--);
		_2033602A._36623427._2B3C1E53(num);
		_2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._6021120D(num);
		if (_2E2B684F2._0F09725F() is _5F794721)
		{
			((_5F794721)_2E2B684F2._0F09725F())._356F742E(_2033602A, _566C1E, (IntPtr.Size == 8) ? ((_74497963)3) : ((_74497963)2));
		}
		else if (IntPtr.Size == 8)
		{
			ulong* ptr = (ulong*)_2E2B684F2._1F675637();
			*ptr = _566C1E._1F675637();
		}
		else
		{
			uint* ptr2 = (uint*)_2E2B684F2._1F675637();
			*ptr2 = _566C1E._334C2A32();
		}
		_22244079 = (_44070305)0;
	}
}
