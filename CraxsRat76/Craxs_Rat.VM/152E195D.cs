using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

internal class _152E195D : _56601364
{
	[SpecialName]
	public byte _73040C5C()
	{
		return _2A45355C._4256135E._532E0B78()._44365A08()._3C023A2B;
	}

	private static object _1A1D6173(_213A146D _2033602A, Type _44561F1D, ref uint _18527838)
	{
		_2E2B684F _2E2B684F2 = _2033602A._36623427._64327137(_18527838--);
		if (Type.GetTypeCode(_44561F1D) == TypeCode.String && _2E2B684F2._0F09725F() == null)
		{
			return _2033602A._3F6D326E._532E0B78()._1E34232B(_2E2B684F2._334C2A32());
		}
		return _2E2B684F2._06552D29(_44561F1D);
	}

	private unsafe static _5F794721 _2D1C2F60(_213A146D _2033602A, Type _44561F1D, ref uint _18527838)
	{
		_2E2B684F _122A0A = _2033602A._36623427._64327137(_18527838);
		if (_44561F1D.IsByRef)
		{
			_18527838--;
			_44561F1D = _44561F1D.GetElementType();
			if (_122A0A._0F09725F() is Pointer)
			{
				return new _74406055(Pointer.Unbox(_122A0A._0F09725F()));
			}
			if (_122A0A._0F09725F() is _5F794721)
			{
				return (_5F794721)_122A0A._0F09725F();
			}
			return new _74406055((void*)_122A0A._1F675637());
		}
		if (Type.GetTypeCode(_44561F1D) == TypeCode.String && _122A0A._0F09725F() == null)
		{
			_122A0A._4546771A(_2033602A._3F6D326E._532E0B78()._1E34232B(_122A0A._334C2A32()));
			_2033602A._36623427._3B33233E(_18527838, _122A0A);
		}
		return new _4C192F17(_18527838--);
	}

	private static bool _695F1A08(_213A146D _2033602A, uint _18527838, MethodBase _2F4A306E, bool _552D5104)
	{
		if (!_552D5104 && !_2F4A306E.IsStatic && _2F4A306E.DeclaringType.IsValueType)
		{
			return true;
		}
		ParameterInfo[] parameters = _2F4A306E.GetParameters();
		for (int i = 0; i < parameters.Length; i++)
		{
			if (parameters[i].ParameterType.IsByRef)
			{
				return true;
			}
		}
		if (_2F4A306E is MethodInfo && ((MethodInfo)_2F4A306E).ReturnType.IsByRef)
		{
			return true;
		}
		return false;
	}

	public void _4C162417(_213A146D _2033602A, out _44070305 _22244079)
	{
		uint _74497964 = _2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._334C2A32();
		_2E2B684F _2E2B684F2 = _2033602A._36623427._64327137(_74497964--);
		uint _74497965 = _2E2B684F2._334C2A32() & 0x3FFFFFFF;
		byte b = (byte)(_2E2B684F2._334C2A32() >> 30);
		MethodBase methodBase = (MethodBase)_2033602A._3F6D326E._532E0B78()._5E112D18(_74497965);
		bool flag = b == _2033602A._2D12373E._44365A08()._540E4B1F;
		if (!flag)
		{
			flag = _695F1A08(_2033602A, _74497964, methodBase, b == _2033602A._2D12373E._44365A08()._2B716D14);
		}
		if (flag)
		{
			_6E460D67(_2033602A, methodBase, b, ref _74497964, out _22244079);
		}
		else
		{
			_445F360B(_2033602A, methodBase, b, ref _74497964, out _22244079);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void _445F360B(_213A146D _2033602A, MethodBase _03270356, byte _434A476E, ref uint _18527838, out _44070305 _22244079)
	{
		_ = -1215257591;
		uint _74497964 = _18527838;
		ParameterInfo[] parameters = _03270356.GetParameters();
		object obj = null;
		object[] array = new object[parameters.Length];
		if (_434A476E == _2033602A._2D12373E._44365A08()._61676700 && _03270356.IsVirtual)
		{
			int num = ((!_03270356.IsStatic) ? 1 : 0);
			array = new object[parameters.Length + num];
			for (int num2 = parameters.Length - 1; num2 >= 0; num2--)
			{
				array[num2 + num] = _1A1D6173(_2033602A, parameters[num2].ParameterType, ref _18527838);
			}
			if (!_03270356.IsStatic)
			{
				array[0] = _1A1D6173(_2033602A, _03270356.DeclaringType, ref _18527838);
			}
			_03270356 = _3C0D1964._27022F1B(_03270356);
		}
		else
		{
			array = new object[parameters.Length];
			for (int num3 = parameters.Length - 1; num3 >= 0; num3--)
			{
				array[num3] = _1A1D6173(_2033602A, parameters[num3].ParameterType, ref _18527838);
			}
			if (!_03270356.IsStatic && _434A476E != _2033602A._2D12373E._44365A08()._2B716D14)
			{
				obj = _1A1D6173(_2033602A, _03270356.DeclaringType, ref _18527838);
				if (obj != null && !_03270356.DeclaringType.IsInstanceOfType(obj))
				{
					_6E460D67(_2033602A, _03270356, _434A476E, ref _74497964, out _22244079);
					return;
				}
			}
		}
		object _695A6F0E;
		if (_434A476E == _2033602A._2D12373E._44365A08()._2B716D14)
		{
			try
			{
				_695A6F0E = ((ConstructorInfo)_03270356).Invoke(array);
			}
			catch (TargetInvocationException ex)
			{
				throw (Exception)ex;
			}
		}
		else
		{
			if (!_03270356.IsStatic && obj == null)
			{
				throw new NullReferenceException();
			}
			Type type;
			if (obj != null && (type = obj.GetType()).IsArray && _03270356.Name == _6E22325E._5E09453B(1214379311, 1, System.Reflection.MethodBase.GetCurrentMethod().MethodHandle))
			{
				_461F0C16._356F742E((Array)obj, (int)array[1], array[0], (array[0] != null) ? array[0].GetType() : type.GetElementType(), type.GetElementType());
				_695A6F0E = null;
			}
			else
			{
				try
				{
					_695A6F0E = _03270356.Invoke(obj, array);
				}
				catch (TargetInvocationException ex2)
				{
					_326C4473._63254F48(_2033602A, ex2.InnerException);
					throw;
				}
			}
		}
		if (_03270356 is MethodInfo && (object)((MethodInfo)_03270356).ReturnType != typeof(void))
		{
			_2033602A._36623427._3B33233E(++_18527838, _2E2B684F._71034F18(_695A6F0E, ((MethodInfo)_03270356).ReturnType));
		}
		else if (_434A476E == _2033602A._2D12373E._44365A08()._2B716D14)
		{
			_2033602A._36623427._3B33233E(++_18527838, _2E2B684F._71034F18(_695A6F0E, _03270356.DeclaringType));
		}
		_2033602A._36623427._2B3C1E53(_18527838);
		_2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._6021120D(_18527838);
		_22244079 = (_44070305)0;
	}

	private void _6E460D67(_213A146D _2033602A, MethodBase _03270356, byte _434A476E, ref uint _18527838, out _44070305 _22244079)
	{
		ParameterInfo[] parameters = _03270356.GetParameters();
		int num = parameters.Length;
		if (!_03270356.IsStatic && _434A476E != _2033602A._2D12373E._44365A08()._2B716D14)
		{
			num++;
		}
		Type type = null;
		if (_434A476E == _2033602A._2D12373E._44365A08()._540E4B1F)
		{
			type = (Type)_2033602A._3F6D326E._532E0B78()._5E112D18(_2033602A._36623427._64327137(_18527838--)._334C2A32());
		}
		if (!_03270356.IsStatic)
		{
			_ = _2033602A._2D12373E._44365A08()._2B716D14;
		}
		_5F794721[] array = new _5F794721[num];
		Type[] array2 = new Type[num];
		for (int num2 = num - 1; num2 >= 0; num2--)
		{
			Type type2;
			if (!_03270356.IsStatic && _434A476E != _2033602A._2D12373E._44365A08()._2B716D14)
			{
				if (num2 == 0)
				{
					if (!_03270356.IsStatic)
					{
						_2E2B684F _2E2B684F2 = _2033602A._36623427._64327137(_18527838);
						if (_2E2B684F2._0F09725F() is ValueType && !_03270356.DeclaringType.IsValueType)
						{
							type = _2E2B684F2._0F09725F().GetType();
						}
					}
					type2 = (((object)type != null) ? type.MakeByRefType() : ((!_03270356.DeclaringType.IsValueType) ? _03270356.DeclaringType : _03270356.DeclaringType.MakeByRefType()));
				}
				else
				{
					type2 = parameters[num2 - 1].ParameterType;
				}
			}
			else
			{
				type2 = parameters[num2].ParameterType;
			}
			array[num2] = _2D1C2F60(_2033602A, type2, ref _18527838);
			if (type2.IsByRef)
			{
				type2 = type2.GetElementType();
			}
			array2[num2] = type2;
		}
		OpCode _434A476E2;
		Type type3;
		if (_434A476E == _2033602A._2D12373E._44365A08()._61676700)
		{
			_434A476E2 = OpCodes.Call;
			type3 = ((_03270356 is MethodInfo) ? ((MethodInfo)_03270356).ReturnType : typeof(void));
		}
		else if (_434A476E == _2033602A._2D12373E._44365A08()._2B5B3A4B || _434A476E == _2033602A._2D12373E._44365A08()._540E4B1F)
		{
			_434A476E2 = OpCodes.Callvirt;
			type3 = ((_03270356 is MethodInfo) ? ((MethodInfo)_03270356).ReturnType : typeof(void));
		}
		else
		{
			if (_434A476E != _2033602A._2D12373E._44365A08()._2B716D14)
			{
				throw new InvalidProgramException();
			}
			_434A476E2 = OpCodes.Newobj;
			type3 = _03270356.DeclaringType;
		}
		object _695A6F0E = _3C0D1964._13451C3C(_03270356, _434A476E2, type)(_2033602A, array, array2);
		if ((object)type3 != typeof(void))
		{
			_2033602A._36623427._3B33233E(++_18527838, _2E2B684F._71034F18(_695A6F0E, type3));
		}
		else if (_434A476E == _2033602A._2D12373E._44365A08()._2B716D14)
		{
			_2033602A._36623427._3B33233E(++_18527838, _2E2B684F._71034F18(_695A6F0E, type3));
		}
		_2033602A._36623427._2B3C1E53(_18527838);
		_2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._6021120D(_18527838);
		_22244079 = (_44070305)0;
	}
}
