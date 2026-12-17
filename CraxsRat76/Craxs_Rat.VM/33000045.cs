using System;
using System.Reflection;

internal class _33000045 : _5F794721
{
	private object _552B191C;

	private FieldInfo _1A785743;

	public _33000045(object _552B191C, FieldInfo _1A785743)
	{
		this._552B191C = _552B191C;
		this._1A785743 = _1A785743;
	}

	public _2E2B684F _103A2E4F(_213A146D _2033602A, _74497963 _44561F1D)
	{
		object obj = _552B191C;
		if (_1A785743.DeclaringType.IsValueType && _552B191C is _5F794721)
		{
			obj = ((_5F794721)_552B191C)._103A2E4F(_2033602A, (_74497963)4)._06552D29(_1A785743.DeclaringType);
		}
		return _2E2B684F._71034F18(_1A785743.GetValue(obj), _1A785743.FieldType);
	}

	public unsafe void _356F742E(_213A146D _2033602A, _2E2B684F _566C1E24, _74497963 _44561F1D)
	{
		if (_1A785743.DeclaringType.IsValueType && _552B191C is _5F794721)
		{
			TypedReference obj = default(TypedReference);
			((_5F794721)_552B191C)._50254311(_2033602A, _3E084337._222D6A4B(&obj), _1A785743.DeclaringType);
			_1A785743.SetValueDirect(obj, _566C1E24._06552D29(_1A785743.FieldType));
		}
		else
		{
			_1A785743.SetValue(_552B191C, _566C1E24._06552D29(_1A785743.FieldType));
		}
	}

	public _5F794721 _1D0C6540(uint _122A0A53)
	{
		return this;
	}

	public _5F794721 _1D0C6540(ulong _122A0A53)
	{
		return this;
	}

	public void _50254311(_213A146D _2033602A, _3E084337 _6034600D, Type _44561F1D)
	{
		_3E736D26._475B4A42(_2033602A, _552B191C, _1A785743, _6034600D);
	}
}
