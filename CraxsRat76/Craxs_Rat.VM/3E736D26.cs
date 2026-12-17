using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

internal static class _3E736D26
{
	private delegate void _12655029(_3E084337 _6034600D);

	private unsafe delegate void _055B2366(void* _652B462A, _3E084337 _6034600D);

	private delegate void _490C2C6B(object _49461A2C, _3E084337 _6034600D);

	private delegate void _4E740C56(object _122A0A53, _3E084337 _6034600D);

	private delegate void _383C2159(_3E084337 _122A0A53, _3E084337 _6034600D);

	private static Hashtable _14504867 = new Hashtable();

	private static Hashtable _5E3B7630 = new Hashtable();

	private static Hashtable _385E1016 = new Hashtable();

	private static Hashtable _3A514A6E = new Hashtable();

	private static Hashtable _0B0D5020 = new Hashtable();

	private static FieldInfo _416E6B2C = typeof(_3E084337).GetFields()[0];

	public unsafe static void _67571A56(_3E084337 _6034600D, Type _746B1F60)
	{
		Type targetType = TypedReference.GetTargetType(*(TypedReference*)_3E084337._222D6A4B(_6034600D));
		KeyValuePair<Type, Type> keyValuePair = new KeyValuePair<Type, Type>(targetType, _746B1F60);
		object obj = _14504867[keyValuePair];
		if (obj == null)
		{
			lock (_14504867)
			{
				obj = _14504867[keyValuePair];
				if (obj == null)
				{
					obj = _1F4A460F(targetType, _746B1F60);
					_14504867[keyValuePair] = obj;
				}
			}
		}
		((_12655029)obj)(_6034600D);
	}

	public unsafe static void _00056C3D(void* _652B462A, _3E084337 _6034600D, Type _746B1F60)
	{
		object obj = _5E3B7630[_746B1F60];
		if (obj == null)
		{
			lock (_5E3B7630)
			{
				obj = _5E3B7630[_746B1F60];
				if (obj == null)
				{
					obj = _0E6A0308(_746B1F60);
					_5E3B7630[_746B1F60] = obj;
				}
			}
		}
		((_055B2366)obj)(_652B462A, _6034600D);
	}

	public static void _3644441E(object _49461A2C, _3E084337 _6034600D)
	{
		_3644441E(_49461A2C, _6034600D, _49461A2C.GetType());
		if (_49461A2C is _4D5B1000)
		{
			_67571A56(_6034600D, ((_4D5B1000)_49461A2C)._3E4A2035());
		}
	}

	public static void _3644441E(object _49461A2C, _3E084337 _6034600D, Type _673C2F36)
	{
		object obj = _385E1016[_673C2F36];
		if (obj == null)
		{
			lock (_385E1016)
			{
				obj = _385E1016[_673C2F36];
				if (obj == null)
				{
					obj = _68013C19(_673C2F36);
					_385E1016[_673C2F36] = obj;
				}
			}
		}
		((_490C2C6B)obj)(_49461A2C, _6034600D);
	}

	public unsafe static void _496C3F61(object _122A0A53, _3E084337 _6034600D)
	{
		Type targetType = TypedReference.GetTargetType(*(TypedReference*)_3E084337._222D6A4B(_6034600D));
		object obj = _3A514A6E[targetType];
		if (obj == null)
		{
			lock (_3A514A6E)
			{
				obj = _3A514A6E[targetType];
				if (obj == null)
				{
					obj = _48476E48(targetType);
					_3A514A6E[targetType] = obj;
				}
			}
		}
		((_4E740C56)obj)(_122A0A53, _6034600D);
	}

	public unsafe static void _475B4A42(_213A146D _21354279, object _695A6F0E, FieldInfo _1A785743, _3E084337 _6034600D)
	{
		object obj = _0B0D5020[_1A785743];
		if (obj == null)
		{
			lock (_0B0D5020)
			{
				obj = _0B0D5020[_1A785743];
				if (obj == null)
				{
					obj = _6D6E4117(_1A785743);
					_0B0D5020[_1A785743] = obj;
				}
			}
		}
		TypedReference typedReference = default(TypedReference);
		if (_695A6F0E == null)
		{
			typedReference = default(TypedReference);
		}
		else if (_695A6F0E is _5F794721)
		{
			((_5F794721)_695A6F0E)._50254311(_21354279, _3E084337._222D6A4B(&typedReference), _1A785743.DeclaringType);
		}
		else
		{
			typedReference = __makeref(_695A6F0E);
			_67571A56(_3E084337._222D6A4B(&typedReference), _695A6F0E.GetType());
		}
		((_383C2159)obj)(_3E084337._222D6A4B(&typedReference), _6034600D);
	}

	private static _12655029 _1F4A460F(Type _64127839, Type _746B1F60)
	{
		DynamicMethod dynamicMethod = new DynamicMethod("", typeof(void), new Type[1] { typeof(_3E084337) }, typeof(_3E736D26).Module, skipVisibility: true);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		iLGenerator.Emit(OpCodes.Ldarga, 0);
		iLGenerator.Emit(OpCodes.Ldfld, _416E6B2C);
		iLGenerator.Emit(OpCodes.Dup);
		iLGenerator.Emit(OpCodes.Ldobj, typeof(TypedReference));
		iLGenerator.Emit(OpCodes.Refanyval, _64127839);
		iLGenerator.Emit(OpCodes.Mkrefany, _746B1F60);
		iLGenerator.Emit(OpCodes.Stobj, typeof(TypedReference));
		iLGenerator.Emit(OpCodes.Ret);
		return (_12655029)dynamicMethod.CreateDelegate(typeof(_12655029));
	}

	private unsafe static _055B2366 _0E6A0308(Type _746B1F60)
	{
		DynamicMethod dynamicMethod = new DynamicMethod("", typeof(void), new Type[2]
		{
			typeof(void*),
			typeof(_3E084337)
		}, typeof(_3E736D26).Module, skipVisibility: true);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		iLGenerator.Emit(OpCodes.Ldarga, 1);
		iLGenerator.Emit(OpCodes.Ldfld, _416E6B2C);
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Mkrefany, _746B1F60);
		iLGenerator.Emit(OpCodes.Stobj, typeof(TypedReference));
		iLGenerator.Emit(OpCodes.Ret);
		return (_055B2366)dynamicMethod.CreateDelegate(typeof(_055B2366));
	}

	private static _490C2C6B _68013C19(Type _673C2F36)
	{
		DynamicMethod dynamicMethod = new DynamicMethod("", typeof(void), new Type[2]
		{
			typeof(object),
			typeof(_3E084337)
		}, typeof(_3E736D26).Module, skipVisibility: true);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		iLGenerator.Emit(OpCodes.Ldarga, 1);
		iLGenerator.Emit(OpCodes.Ldfld, _416E6B2C);
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Unbox, _673C2F36);
		iLGenerator.Emit(OpCodes.Mkrefany, _673C2F36);
		iLGenerator.Emit(OpCodes.Stobj, typeof(TypedReference));
		iLGenerator.Emit(OpCodes.Ret);
		return (_490C2C6B)dynamicMethod.CreateDelegate(typeof(_490C2C6B));
	}

	private static _4E740C56 _48476E48(Type _00420243)
	{
		DynamicMethod dynamicMethod = new DynamicMethod("", typeof(void), new Type[2]
		{
			typeof(object),
			typeof(_3E084337)
		}, typeof(_3E736D26).Module, skipVisibility: true);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		iLGenerator.Emit(OpCodes.Ldarga, 1);
		iLGenerator.Emit(OpCodes.Ldfld, _416E6B2C);
		iLGenerator.Emit(OpCodes.Ldobj, typeof(TypedReference));
		iLGenerator.Emit(OpCodes.Refanyval, _00420243);
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Unbox_Any, _00420243);
		iLGenerator.Emit(OpCodes.Stobj, _00420243);
		iLGenerator.Emit(OpCodes.Ret);
		return (_4E740C56)dynamicMethod.CreateDelegate(typeof(_4E740C56));
	}

	private static _383C2159 _6D6E4117(FieldInfo _1A785743)
	{
		DynamicMethod dynamicMethod = new DynamicMethod("", typeof(void), new Type[2]
		{
			typeof(_3E084337),
			typeof(_3E084337)
		}, typeof(_3E736D26).Module, skipVisibility: true);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		if (_1A785743.IsStatic)
		{
			iLGenerator.Emit(OpCodes.Ldarga, 1);
			iLGenerator.Emit(OpCodes.Ldfld, _416E6B2C);
			iLGenerator.Emit(OpCodes.Ldsflda, _1A785743);
			iLGenerator.Emit(OpCodes.Mkrefany, _1A785743.FieldType);
			iLGenerator.Emit(OpCodes.Stobj, typeof(TypedReference));
			iLGenerator.Emit(OpCodes.Ret);
		}
		else
		{
			iLGenerator.Emit(OpCodes.Ldarga, 1);
			iLGenerator.Emit(OpCodes.Ldfld, _416E6B2C);
			iLGenerator.Emit(OpCodes.Ldarga, 0);
			iLGenerator.Emit(OpCodes.Ldfld, _416E6B2C);
			iLGenerator.Emit(OpCodes.Ldobj, typeof(TypedReference));
			iLGenerator.Emit(OpCodes.Refanyval, _1A785743.DeclaringType);
			if (!_1A785743.DeclaringType.IsValueType)
			{
				iLGenerator.Emit(OpCodes.Ldobj, _1A785743.DeclaringType);
			}
			iLGenerator.Emit(OpCodes.Ldflda, _1A785743);
			iLGenerator.Emit(OpCodes.Mkrefany, _1A785743.FieldType);
			iLGenerator.Emit(OpCodes.Stobj, typeof(TypedReference));
			iLGenerator.Emit(OpCodes.Ret);
		}
		return (_383C2159)dynamicMethod.CreateDelegate(typeof(_383C2159));
	}
}
