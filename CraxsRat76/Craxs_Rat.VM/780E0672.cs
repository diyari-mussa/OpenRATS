using System;
using System.Runtime.CompilerServices;

internal class _780E0672 : _56601364
{
	[SpecialName]
	public byte _73040C5C()
	{
		return _2A45355C._4256135E._532E0B78()._44365A08()._74596D62;
	}

	public void _4C162417(_213A146D _2033602A, out _44070305 _22244079)
	{
		uint num = _2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._334C2A32();
		_2E2B684F _2E2B684F2 = _2033602A._36623427._64327137(num--);
		if ((_2033602A._53122A3C[_2033602A._2D12373E._44365A08()._3C577731]._3C381609() & _2033602A._2D12373E._44365A08()._3D6B3371) != 0)
		{
			float f = _2E2B684F2._03005833();
			if (float.IsNaN(f) || float.IsInfinity(f))
			{
				throw new ArithmeticException();
			}
		}
		else
		{
			double d = _2E2B684F2._201E0218();
			if (double.IsNaN(d) || double.IsInfinity(d))
			{
				throw new ArithmeticException();
			}
		}
		_2033602A._36623427._2B3C1E53(num);
		_2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._6021120D(num);
		_22244079 = (_44070305)0;
	}
}
