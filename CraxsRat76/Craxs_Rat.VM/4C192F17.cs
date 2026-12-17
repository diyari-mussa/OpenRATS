using System;
using System.Runtime.CompilerServices;

internal class _4C192F17 : _5F794721
{
	[CompilerGenerated]
	private uint _08060C20;

	public _4C192F17(uint _3F3F4F0F)
	{
		_26421748(_3F3F4F0F);
	}

	[SpecialName]
	[CompilerGenerated]
	public uint _2701303D()
	{
		return _08060C20;
	}

	[SpecialName]
	[CompilerGenerated]
	public void _26421748(uint _122A0A53)
	{
		_08060C20 = _122A0A53;
	}

	public _2E2B684F _103A2E4F(_213A146D _2033602A, _74497963 _44561F1D)
	{
		_2E2B684F result = _2033602A._36623427._64327137(_2701303D());
		switch (_44561F1D)
		{
		case (_74497963)0:
			result._0A1B6275(result._3C381609());
			break;
		case (_74497963)1:
			result._0A1B6275(result._0A5E575F());
			break;
		case (_74497963)2:
			result._0A1B6275(result._334C2A32());
			break;
		default:
			if (result._0F09725F() is _4D5B1000)
			{
				result._4546771A(((_4D5B1000)result._0F09725F())._6059214D());
			}
			break;
		}
		return result;
	}

	public void _356F742E(_213A146D _2033602A, _2E2B684F _566C1E24, _74497963 _44561F1D)
	{
		switch (_44561F1D)
		{
		case (_74497963)0:
			_566C1E24._0A1B6275(_566C1E24._3C381609());
			break;
		case (_74497963)1:
			_566C1E24._0A1B6275(_566C1E24._0A5E575F());
			break;
		case (_74497963)2:
			_566C1E24._0A1B6275(_566C1E24._334C2A32());
			break;
		}
		_2033602A._36623427._3B33233E(_2701303D(), _566C1E24);
	}

	public _5F794721 _1D0C6540(uint _122A0A53)
	{
		return new _4C192F17(_2701303D() + _122A0A53);
	}

	public _5F794721 _1D0C6540(ulong _122A0A53)
	{
		return new _4C192F17(_2701303D() + (uint)(int)_122A0A53);
	}

	public void _50254311(_213A146D _2033602A, _3E084337 _6034600D, Type _44561F1D)
	{
		_2033602A._36623427._50254311(_2701303D(), _6034600D, _44561F1D);
	}
}
