using System;
using System.Reflection;
using System.Runtime.CompilerServices;

internal class _174D5823 : _56601364
{
	[SpecialName]
	public byte _73040C5C()
	{
		return _2A45355C._4256135E._532E0B78()._44365A08()._41321870;
	}

	public unsafe void _4C162417(_213A146D _2033602A, out _44070305 _22244079)
	{
		uint num = _2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._334C2A32();
		_2E2B684F _2E2B684F2 = _2033602A._36623427._64327137(num--);
		_2E2B684F _2E2B684F3 = _2033602A._36623427._64327137(num--);
		_2E2B684F _2E2B684F4 = _2033602A._36623427._64327137(num--);
		FieldInfo fieldInfo = (FieldInfo)_2033602A._3F6D326E._532E0B78()._5E112D18(_2E2B684F2._334C2A32());
		if (!fieldInfo.IsStatic && _2E2B684F4._0F09725F() == null)
		{
			throw new NullReferenceException();
		}
		object value = ((Type.GetTypeCode(fieldInfo.FieldType) != TypeCode.String || _2E2B684F3._0F09725F() != null) ? _2E2B684F3._06552D29(fieldInfo.FieldType) : _2033602A._3F6D326E._532E0B78()._1E34232B(_2E2B684F3._334C2A32()));
		if (fieldInfo.DeclaringType.IsValueType && _2E2B684F4._0F09725F() is _5F794721)
		{
			TypedReference obj = default(TypedReference);
			((_5F794721)_2E2B684F4._0F09725F())._50254311(_2033602A, _3E084337._222D6A4B(&obj), fieldInfo.DeclaringType);
			_3E736D26._67571A56(_3E084337._222D6A4B(&obj), fieldInfo.DeclaringType);
			fieldInfo.SetValueDirect(obj, value);
		}
		else
		{
			fieldInfo.SetValue(_2E2B684F4._06552D29(fieldInfo.DeclaringType), value);
		}
		_2033602A._36623427._2B3C1E53(num);
		_2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._6021120D(num);
		_22244079 = (_44070305)0;
	}
}
