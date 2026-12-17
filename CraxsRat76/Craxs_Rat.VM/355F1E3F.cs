using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

internal class _355F1E3F : _56601364
{
	[SpecialName]
	public byte _73040C5C()
	{
		return _2A45355C._4256135E._532E0B78()._44365A08()._17701A28;
	}

	public void _4C162417(_213A146D _2033602A, out _44070305 _22244079)
	{
		uint num = _2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._334C2A32();
		_2E2B684F _2E2B684F2 = _2033602A._36623427._64327137(num--);
		_2E2B684F _2E2B684F3 = _2033602A._36623427._64327137(num);
		if (_2E2B684F3._0F09725F() != null)
		{
			MethodInfo methodInfo = (MethodInfo)_2033602A._3F6D326E._532E0B78()._5E112D18(_2E2B684F2._334C2A32());
			Type type = _2E2B684F3._0F09725F().GetType();
			List<Type> list = new List<Type>();
			do
			{
				list.Add(type);
				type = type.BaseType;
			}
			while ((object)type != null && (object)type != methodInfo.DeclaringType);
			list.Reverse();
			MethodInfo methodInfo2 = methodInfo;
			foreach (Type item in list)
			{
				MethodInfo[] methods = item.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (MethodInfo methodInfo3 in methods)
				{
					if ((object)methodInfo3.GetBaseDefinition() == methodInfo2)
					{
						methodInfo2 = methodInfo3;
						break;
					}
				}
			}
			_18221B25 _74497964 = _2033602A._36623427;
			uint _3F3F4F0F = num;
			_2E2B684F _122A0A = default(_2E2B684F);
			_122A0A._0A1B6275((ulong)(long)methodInfo2.MethodHandle.GetFunctionPointer());
			_74497964._3B33233E(_3F3F4F0F, _122A0A);
		}
		else
		{
			MethodBase methodBase = (MethodBase)_2033602A._3F6D326E._532E0B78()._5E112D18(_2E2B684F2._334C2A32());
			_18221B25 _74497965 = _2033602A._36623427;
			uint _3F3F4F0F2 = num;
			_2E2B684F _122A0A = default(_2E2B684F);
			_122A0A._0A1B6275((ulong)(long)methodBase.MethodHandle.GetFunctionPointer());
			_74497965._3B33233E(_3F3F4F0F2, _122A0A);
		}
		_2033602A._36623427._2B3C1E53(num);
		_2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._6021120D(num);
		_22244079 = (_44070305)0;
	}
}
