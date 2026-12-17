using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

internal class _6B14122D : _56601364
{
	[SpecialName]
	public byte _73040C5C()
	{
		return _2A45355C._4256135E._532E0B78()._44365A08()._58066F3C;
	}

	public void _4C162417(_213A146D _2033602A, out _44070305 _22244079)
	{
		uint num = _2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._334C2A32();
		_2E2B684F _2E2B684F2 = _2033602A._36623427._64327137(num--);
		_2E2B684F _2E2B684F3 = _2033602A._36623427._64327137(num--);
		Type type = (Type)_2033602A._3F6D326E._532E0B78()._5E112D18(_2E2B684F2._334C2A32());
		if (_2E2B684F3._0F09725F() is _5F794721)
		{
			_5F794721 obj = (_5F794721)_2E2B684F3._0F09725F();
			_2E2B684F _566C1E = default(_2E2B684F);
			if (type.IsValueType)
			{
				object _73174F = null;
				if ((object)Nullable.GetUnderlyingType(type) == null)
				{
					_73174F = FormatterServices.GetUninitializedObject(type);
				}
				_566C1E._4546771A(_5A694566._1F361D0F(_73174F, type));
			}
			else
			{
				_566C1E._4546771A(null);
			}
			obj._356F742E(_2033602A, _566C1E, (_74497963)4);
			_2033602A._36623427._2B3C1E53(num);
			_2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._6021120D(num);
			_22244079 = (_44070305)0;
			return;
		}
		throw new NotSupportedException();
	}
}
