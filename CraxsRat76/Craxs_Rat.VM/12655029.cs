using System;
using System.Runtime.CompilerServices;

internal class _12655029 : _56601364
{
	[SpecialName]
	public byte _73040C5C()
	{
		return _2A45355C._4256135E._532E0B78()._44365A08()._4D25262F;
	}

	public void _4C162417(_213A146D _2033602A, out _44070305 _22244079)
	{
		uint num = _2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._334C2A32();
		_2E2B684F _2E2B684F2 = _2033602A._36623427._64327137(num--);
		_2E2B684F _122A0A = _2033602A._36623427._64327137(num);
		bool flag = (_2E2B684F2._334C2A32() & 0x80000000u) != 0;
		Type type = (Type)_2033602A._3F6D326E._532E0B78()._5E112D18(_2E2B684F2._334C2A32() & 0x7FFFFFFF);
		if (Type.GetTypeCode(type) == TypeCode.String && _122A0A._0F09725F() == null)
		{
			_122A0A._4546771A(_2033602A._3F6D326E._532E0B78()._1E34232B(_122A0A._334C2A32()));
		}
		else if (_122A0A._0F09725F() == null)
		{
			_122A0A._4546771A(null);
		}
		else if (!type.IsInstanceOfType(_122A0A._0F09725F()))
		{
			_122A0A._4546771A(null);
			if (flag)
			{
				throw new InvalidCastException();
			}
		}
		_2033602A._36623427._3B33233E(num, _122A0A);
		_2033602A._36623427._2B3C1E53(num);
		_2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._6021120D(num);
		_22244079 = (_44070305)0;
	}
}
