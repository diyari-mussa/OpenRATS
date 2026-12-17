using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Emit;

internal class _461F0C16
{
	private delegate void _144E721C(Array _3B10376E, int _2D132249, object _122A0A53);

	private static Hashtable _63454E09 = new Hashtable();

	public static void _356F742E(Array _3B10376E, int _2D132249, object _122A0A53, Type _676C2E0B, Type _4C3E2260)
	{
		KeyValuePair<Type, Type> keyValuePair = new KeyValuePair<Type, Type>(_676C2E0B, _4C3E2260);
		object obj = _63454E09[keyValuePair];
		if (obj == null)
		{
			lock (_63454E09)
			{
				obj = _63454E09[keyValuePair];
				if (obj == null)
				{
					obj = _5C782527(_676C2E0B, _4C3E2260);
					_63454E09[keyValuePair] = obj;
				}
			}
		}
		((_144E721C)obj)(_3B10376E, _2D132249, _122A0A53);
	}

	private static _144E721C _5C782527(Type _676C2E0B, Type _4C3E2260)
	{
		Type[] parameterTypes = new Type[3]
		{
			typeof(Array),
			typeof(int),
			typeof(object)
		};
		DynamicMethod dynamicMethod = new DynamicMethod("", typeof(void), parameterTypes, typeof(_461F0C16).Module, skipVisibility: true);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Ldarg_1);
		iLGenerator.Emit(OpCodes.Ldarg_2);
		if (_4C3E2260.IsValueType)
		{
			iLGenerator.Emit(OpCodes.Unbox_Any, _676C2E0B);
		}
		iLGenerator.Emit(OpCodes.Stelem, _4C3E2260);
		iLGenerator.Emit(OpCodes.Ret);
		return (_144E721C)dynamicMethod.CreateDelegate(typeof(_144E721C));
	}
}
