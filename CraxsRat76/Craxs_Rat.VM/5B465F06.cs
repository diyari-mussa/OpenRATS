using System;
using System.Reflection;
using System.Runtime.CompilerServices;

internal class _5B465F06 : _56601364
{
	[SpecialName]
	public byte _73040C5C()
	{
		return _2A45355C._4256135E._532E0B78()._44365A08()._41466074;
	}

	public void _4C162417(_213A146D _2033602A, out _44070305 _22244079)
	{
		uint _3F3F4F0F = _2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._334C2A32();
		_2E2B684F _122A0A = _2033602A._36623427._64327137(_3F3F4F0F);
		MemberInfo memberInfo = _2033602A._3F6D326E._532E0B78()._5E112D18(_122A0A._334C2A32());
		if (memberInfo is Type)
		{
			_122A0A._4546771A(_5A694566._1F361D0F(((Type)memberInfo).TypeHandle, typeof(RuntimeTypeHandle)));
		}
		else if (memberInfo is MethodBase)
		{
			_122A0A._4546771A(_5A694566._1F361D0F(((MethodBase)memberInfo).MethodHandle, typeof(RuntimeMethodHandle)));
		}
		else if (memberInfo is FieldInfo)
		{
			_122A0A._4546771A(_5A694566._1F361D0F(((FieldInfo)memberInfo).FieldHandle, typeof(RuntimeFieldHandle)));
		}
		_2033602A._36623427._3B33233E(_3F3F4F0F, _122A0A);
		_22244079 = (_44070305)0;
	}
}
