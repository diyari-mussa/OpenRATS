using System;
using System.Reflection;
using System.Runtime.CompilerServices;

internal class _14277066 : _56601364
{
	[SpecialName]
	public byte _73040C5C()
	{
		return _2A45355C._4256135E._532E0B78()._44365A08()._264E242B;
	}

	public void _4C162417(_213A146D _2033602A, out _44070305 _22244079)
	{
		uint num = _2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._334C2A32();
		_2E2B684F _2E2B684F2 = _2033602A._36623427._64327137(num--);
		_2E2B684F _2E2B684F3 = _2033602A._36623427._64327137(num);
		bool num2 = (_2E2B684F2._334C2A32() & 0x80000000u) != 0;
		FieldInfo fieldInfo = (FieldInfo)_2033602A._3F6D326E._532E0B78()._5E112D18(_2E2B684F2._334C2A32() & 0x7FFFFFFF);
		if (!fieldInfo.IsStatic && _2E2B684F3._0F09725F() == null)
		{
			throw new NullReferenceException();
		}
		if (num2)
		{
			_18221B25 _74497964 = _2033602A._36623427;
			uint _3F3F4F0F = num;
			_2E2B684F _122A0A = default(_2E2B684F);
			_122A0A._4546771A(new _33000045(_2E2B684F3._0F09725F(), fieldInfo));
			_74497964._3B33233E(_3F3F4F0F, _122A0A);
		}
		else
		{
			object obj = ((!fieldInfo.DeclaringType.IsValueType || !(_2E2B684F3._0F09725F() is _5F794721)) ? _2E2B684F3._06552D29(fieldInfo.DeclaringType) : ((_5F794721)_2E2B684F3._0F09725F())._103A2E4F(_2033602A, (_74497963)4)._06552D29(fieldInfo.DeclaringType));
			_2033602A._36623427._3B33233E(num, _2E2B684F._71034F18(fieldInfo.GetValue(obj), fieldInfo.FieldType));
		}
		_2033602A._36623427._2B3C1E53(num);
		_2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._6021120D(num);
		_22244079 = (_44070305)0;
	}
}
