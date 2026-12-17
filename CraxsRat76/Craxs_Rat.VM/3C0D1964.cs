using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

internal static class _3C0D1964
{
	public delegate object _1E59115F(_213A146D _2033602A, _5F794721[] _13761767, Type[] _174D6C22);

	private static Hashtable _716E1E29;

	private static Hashtable _0F002853;

	private static Hashtable _6C401E61;

	private static MethodInfo _340A4564;

	private static MethodInfo _634C3C3B;

	private static ConstructorInfo _751E0833;

	static _3C0D1964()
	{
		_716E1E29 = new Hashtable();
		_0F002853 = new Hashtable();
		_6C401E61 = new Hashtable();
		MethodInfo[] methods = typeof(_5F794721).GetMethods();
		foreach (MethodInfo methodInfo in methods)
		{
			ParameterInfo[] parameters = methodInfo.GetParameters();
			for (int j = 0; j < parameters.Length; j++)
			{
				if ((object)parameters[j].ParameterType == typeof(_3E084337))
				{
					_340A4564 = methodInfo;
					break;
				}
			}
			if ((object)_340A4564 != null)
			{
				break;
			}
		}
		methods = typeof(_3E736D26).GetMethods();
		foreach (MethodInfo methodInfo2 in methods)
		{
			if ((object)methodInfo2.GetParameters()[0].ParameterType == typeof(_3E084337))
			{
				_634C3C3B = methodInfo2;
				break;
			}
		}
		ConstructorInfo[] constructors = typeof(_2F6E5B34).GetConstructors();
		foreach (ConstructorInfo constructorInfo in constructors)
		{
			ParameterInfo[] parameters = constructorInfo.GetParameters();
			for (int j = 0; j < parameters.Length; j++)
			{
				if ((object)parameters[j].ParameterType == typeof(TypedReference))
				{
					_751E0833 = constructorInfo;
					break;
				}
			}
			if ((object)_751E0833 != null)
			{
				break;
			}
		}
	}

	public static MethodBase _27022F1B(MethodBase _2F4A306E)
	{
		MethodBase methodBase = (MethodBase)_716E1E29[_2F4A306E];
		if ((object)methodBase != null)
		{
			return methodBase;
		}
		lock (_716E1E29)
		{
			methodBase = (MethodBase)_716E1E29[_2F4A306E];
			if ((object)methodBase != null)
			{
				return methodBase;
			}
			ParameterInfo[] parameters = _2F4A306E.GetParameters();
			Type[] array = new Type[parameters.Length + ((!_2F4A306E.IsStatic) ? 1 : 0)];
			for (int i = 0; i < array.Length; i++)
			{
				if (_2F4A306E.IsStatic)
				{
					array[i] = parameters[i].ParameterType;
				}
				else if (i == 0)
				{
					array[0] = _2F4A306E.DeclaringType;
				}
				else
				{
					array[i] = parameters[i - 1].ParameterType;
				}
			}
			Type returnType = ((_2F4A306E is MethodInfo) ? ((MethodInfo)_2F4A306E).ReturnType : typeof(void));
			DynamicMethod dynamicMethod = new DynamicMethod("", returnType, array, typeof(_3C0D1964).Module, skipVisibility: true);
			ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
			for (int j = 0; j < array.Length; j++)
			{
				if (!_2F4A306E.IsStatic && j == 0 && array[0].IsValueType)
				{
					iLGenerator.Emit(OpCodes.Ldarga, j);
				}
				else
				{
					iLGenerator.Emit(OpCodes.Ldarg, j);
				}
			}
			if (_2F4A306E is MethodInfo)
			{
				iLGenerator.Emit(OpCodes.Call, (MethodInfo)_2F4A306E);
			}
			else
			{
				iLGenerator.Emit(OpCodes.Call, (ConstructorInfo)_2F4A306E);
			}
			iLGenerator.Emit(OpCodes.Ret);
			_716E1E29[_2F4A306E] = dynamicMethod;
			return dynamicMethod;
		}
	}

	public static _1E59115F _13451C3C(MethodBase _2F4A306E, OpCode _434A476E, Type _6966232C)
	{
		object key;
		Hashtable hashtable;
		if ((object)_6966232C == null)
		{
			key = new KeyValuePair<MethodBase, OpCode>(_2F4A306E, _434A476E);
			hashtable = _0F002853;
		}
		else
		{
			key = new KeyValuePair<MethodBase, Type>(_2F4A306E, _6966232C);
			hashtable = _6C401E61;
		}
		_1E59115F _1E59115F = (_1E59115F)hashtable[key];
		if (_1E59115F != null)
		{
			return _1E59115F;
		}
		lock (_0F002853)
		{
			_1E59115F = (_1E59115F)hashtable[key];
			if (_1E59115F != null)
			{
				return _1E59115F;
			}
			ParameterInfo[] parameters = _2F4A306E.GetParameters();
			Type[] array;
			if (_434A476E != OpCodes.Newobj)
			{
				array = new Type[parameters.Length + ((!_2F4A306E.IsStatic) ? 1 : 0) + 1];
				for (int i = 0; i < array.Length - 1; i++)
				{
					if (_2F4A306E.IsStatic)
					{
						array[i] = parameters[i].ParameterType;
					}
					else if (i == 0)
					{
						if ((object)_6966232C != null)
						{
							array[0] = _6966232C.MakeByRefType();
						}
						else if (_2F4A306E.DeclaringType.IsValueType)
						{
							array[0] = _2F4A306E.DeclaringType.MakeByRefType();
						}
						else
						{
							array[0] = _2F4A306E.DeclaringType;
						}
					}
					else
					{
						array[i] = parameters[i - 1].ParameterType;
					}
				}
			}
			else
			{
				array = new Type[parameters.Length + 1];
				for (int j = 0; j < array.Length - 1; j++)
				{
					array[j] = parameters[j].ParameterType;
				}
			}
			Type type = ((_2F4A306E is MethodInfo) ? ((MethodInfo)_2F4A306E).ReturnType : typeof(void));
			if (_434A476E == OpCodes.Newobj)
			{
				type = _2F4A306E.DeclaringType;
			}
			DynamicMethod dynamicMethod = new DynamicMethod("", typeof(object), new Type[3]
			{
				typeof(_213A146D),
				typeof(_5F794721[]),
				typeof(Type[])
			}, typeof(_3C0D1964).Module, skipVisibility: true);
			ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
			for (int k = 0; k < array.Length - 1; k++)
			{
				Type type2 = array[k];
				bool isByRef = type2.IsByRef;
				if (isByRef)
				{
					type2 = type2.GetElementType();
				}
				LocalBuilder local = iLGenerator.DeclareLocal(typeof(TypedReference));
				iLGenerator.Emit(OpCodes.Ldarg_1);
				iLGenerator.Emit(OpCodes.Ldc_I4, k);
				iLGenerator.Emit(OpCodes.Ldelem_Ref);
				iLGenerator.Emit(OpCodes.Ldarg_0);
				iLGenerator.Emit(OpCodes.Ldloca, local);
				iLGenerator.Emit(OpCodes.Ldarg_2);
				iLGenerator.Emit(OpCodes.Ldc_I4, k);
				iLGenerator.Emit(OpCodes.Ldelem_Ref);
				iLGenerator.Emit(OpCodes.Callvirt, _340A4564);
				iLGenerator.Emit(OpCodes.Ldloca, local);
				iLGenerator.Emit(OpCodes.Ldarg_2);
				iLGenerator.Emit(OpCodes.Ldc_I4, k);
				iLGenerator.Emit(OpCodes.Ldelem_Ref);
				iLGenerator.Emit(OpCodes.Call, _634C3C3B);
				iLGenerator.Emit(OpCodes.Ldloc, local);
				iLGenerator.Emit(OpCodes.Refanyval, type2);
				if (!isByRef)
				{
					iLGenerator.Emit(OpCodes.Ldobj, type2);
				}
			}
			if ((object)_6966232C != null)
			{
				iLGenerator.Emit(OpCodes.Constrained, _6966232C);
			}
			if (_2F4A306E is MethodInfo)
			{
				iLGenerator.Emit(_434A476E, (MethodInfo)_2F4A306E);
			}
			else
			{
				iLGenerator.Emit(_434A476E, (ConstructorInfo)_2F4A306E);
			}
			if (type.IsByRef)
			{
				iLGenerator.Emit(OpCodes.Mkrefany, type.GetElementType());
				iLGenerator.Emit(OpCodes.Newobj, _751E0833);
			}
			else if ((object)type == typeof(void))
			{
				iLGenerator.Emit(OpCodes.Ldnull);
			}
			else if (type.IsValueType)
			{
				iLGenerator.Emit(OpCodes.Box, type);
			}
			iLGenerator.Emit(OpCodes.Ret);
			return (_1E59115F)(hashtable[key] = (_1E59115F)dynamicMethod.CreateDelegate(typeof(_1E59115F)));
		}
	}
}
