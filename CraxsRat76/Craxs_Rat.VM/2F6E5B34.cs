using System;

public class _2F6E5B34 : _5F794721
{
	private struct _6B3C4268
	{
		public IntPtr _6867460F;

		public IntPtr _665D6809;
	}

	private _3E084337? _2C20001C;

	private _6B3C4268 _2A506731;

	public _2F6E5B34(_3E084337 _652B462A)
	{
		_2C20001C = _652B462A;
	}

	public unsafe _2F6E5B34(TypedReference _6034600D)
	{
		_2C20001C = null;
		_2A506731 = *(_6B3C4268*)(&_6034600D);
	}

	public unsafe _2E2B684F _103A2E4F(_213A146D _2033602A, _74497963 _44561F1D)
	{
		TypedReference typedReference = default(TypedReference);
		if (_2C20001C.HasValue)
		{
			typedReference = *(TypedReference*)_3E084337._222D6A4B(_2C20001C.Value);
		}
		else
		{
			*(_6B3C4268*)(&typedReference) = _2A506731;
		}
		return _2E2B684F._71034F18(TypedReference.ToObject(typedReference), __reftype(typedReference));
	}

	public unsafe void _356F742E(_213A146D _2033602A, _2E2B684F _566C1E24, _74497963 _44561F1D)
	{
		TypedReference typedReference = default(TypedReference);
		if (_2C20001C.HasValue)
		{
			typedReference = *(TypedReference*)_3E084337._222D6A4B(_2C20001C.Value);
		}
		else
		{
			*(_6B3C4268*)(&typedReference) = _2A506731;
		}
		Type typeFromHandle = __reftype(typedReference);
		_3E736D26._496C3F61(_566C1E24._06552D29(typeFromHandle), _3E084337._222D6A4B(&typedReference));
	}

	public _5F794721 _1D0C6540(uint _122A0A53)
	{
		return this;
	}

	public _5F794721 _1D0C6540(ulong _122A0A53)
	{
		return this;
	}

	public unsafe void _50254311(_213A146D _2033602A, _3E084337 _6034600D, Type _44561F1D)
	{
		if (_2C20001C.HasValue)
		{
			*(TypedReference*)_3E084337._222D6A4B(_6034600D) = *(TypedReference*)_3E084337._222D6A4B(_2C20001C.Value);
		}
		else
		{
			*(_6B3C4268*)_3E084337._222D6A4B(_6034600D) = _2A506731;
		}
	}
}
