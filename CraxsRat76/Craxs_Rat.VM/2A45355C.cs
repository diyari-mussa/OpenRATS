using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

internal class _2A45355C
{
	public static Module _6D437619;

	public static _2A45355C _4256135E;

	[SpecialName]
	public _07416746 _532E0B78()
	{
		return _07416746._0F472505();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public object _19623423(object[] _3C386E2C, RuntimeMethodHandle _00076A70)
	{
		_ = -288531546;
		if (_291E6304._4A120314())
		{
			MethodBase methodFromHandle = MethodBase.GetMethodFromHandle(_00076A70);
			_272B3133 _272B3134 = _532E0B78()._49485F10(methodFromHandle);
			return _19623423((ulong)(long)_272B3134._696E5663(), _272B3134._58003714(), _272B3134._14630203(), _3C386E2C);
		}
		throw new BadImageFormatException(_6E22325E._5E09453B(561227165, 1, System.Reflection.MethodBase.GetCurrentMethod().MethodHandle));
	}

	private unsafe object _19623423(ulong _3C2C3124, uint _4A750742, _6E503F61 _0E2E2053, object[] _3C386E2C)
	{
		Stack<_213A146D> stack = new Stack<_213A146D>();
		_213A146D _213A146D2 = new _213A146D(this);
		if (_3C386E2C == null)
		{
			_3C386E2C = new object[0];
		}
		if (_213A146D2 != null)
		{
			stack.Push(_213A146D2);
		}
		try
		{
			_213A146D2._36623427._2B3C1E53((uint)(_3C386E2C.Length + 1));
			_2E2B684F _122A0A;
			for (uint num = 0u; num < _3C386E2C.Length; num++)
			{
				Type type = _0E2E2053._7259724D()[num];
				if (_291E6304._4A120314())
				{
					if (type.IsByRef)
					{
						_18221B25 _74497964 = _213A146D2._36623427;
						uint _3F3F4F0F = num + 1;
						_122A0A = default(_2E2B684F);
						_122A0A._4546771A(_3C386E2C[num]);
						_74497964._3B33233E(_3F3F4F0F, _122A0A);
					}
					else if (type.IsPointer)
					{
						_18221B25 _74497965 = _213A146D2._36623427;
						uint _3F3F4F0F2 = num + 1;
						_122A0A = default(_2E2B684F);
						_122A0A._0A1B6275((ulong)Pointer.Unbox(_3C386E2C[num]));
						_74497965._3B33233E(_3F3F4F0F2, _122A0A);
					}
					else
					{
						_213A146D2._36623427._3B33233E(num + 1, _2E2B684F._71034F18(_3C386E2C[num], _0E2E2053._7259724D()[num]));
					}
				}
			}
			_18221B25 _74497966 = _213A146D2._36623427;
			int _3F3F4F0F3 = _3C386E2C.Length + 1;
			_122A0A = default(_2E2B684F);
			_122A0A._0A1B6275(1uL);
			_74497966._3B33233E((uint)_3F3F4F0F3, _122A0A);
			_2E2B684F[] _53122A3C = _213A146D2._53122A3C;
			byte _16396F = _213A146D2._2D12373E._44365A08()._16396F79;
			_122A0A = default(_2E2B684F);
			_122A0A._0A1B6275(_4A750742);
			_53122A3C[_16396F] = _122A0A;
			_2E2B684F[] _53122A3C2 = _213A146D2._53122A3C;
			byte _41544F = _213A146D2._2D12373E._44365A08()._41544F06;
			_122A0A = default(_2E2B684F);
			_122A0A._0A1B6275(0uL);
			_53122A3C2[_41544F] = _122A0A;
			_2E2B684F[] _53122A3C3 = _213A146D2._53122A3C;
			byte _4C = _213A146D2._2D12373E._44365A08()._4C775433;
			_122A0A = default(_2E2B684F);
			_122A0A._0A1B6275((ulong)_3C386E2C.Length + 1uL);
			_53122A3C3[_4C] = _122A0A;
			_2E2B684F[] _53122A3C4 = _213A146D2._53122A3C;
			byte _2A = _213A146D2._2D12373E._44365A08()._2A345459;
			_122A0A = default(_2E2B684F);
			_122A0A._0A1B6275(_3C2C3124);
			_53122A3C4[_2A] = _122A0A;
			_326C4473._19623423(_213A146D2);
			object result = null;
			if ((object)_0E2E2053._4D3C6D25() != typeof(void))
			{
				_2E2B684F _2E2B684F2 = _213A146D2._53122A3C[_213A146D2._2D12373E._44365A08()._6E092F21];
				result = ((Type.GetTypeCode(_0E2E2053._4D3C6D25()) != TypeCode.String || _2E2B684F2._0F09725F() != null) ? _2E2B684F2._06552D29(_0E2E2053._4D3C6D25()) : _532E0B78()._1E34232B(_2E2B684F2._334C2A32()));
			}
			return result;
		}
		finally
		{
			_213A146D2._36623427._39481938();
			if (stack.Count > 0)
			{
				_213A146D2 = stack.Pop();
			}
		}
	}
}
