using System;
using System.Collections;
using System.Reflection.Emit;

internal class _6E175406
{
	private static Hashtable _0A303D73 = new Hashtable();

	public static int _7641642A(Type _44561F1D)
	{
		object obj = _0A303D73[_44561F1D];
		if (obj == null)
		{
			lock (_0A303D73)
			{
				obj = _0A303D73[_44561F1D];
				if (obj == null)
				{
					obj = _57121F2A(_44561F1D);
					_0A303D73[_44561F1D] = obj;
				}
			}
		}
		return (int)obj;
	}

	private static int _57121F2A(Type _44561F1D)
	{
		DynamicMethod dynamicMethod = new DynamicMethod("", typeof(int), Type.EmptyTypes, typeof(_6E175406).Module, skipVisibility: true);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		iLGenerator.Emit(OpCodes.Sizeof, _44561F1D);
		iLGenerator.Emit(OpCodes.Ret);
		return (int)dynamicMethod.Invoke(null, null);
	}
}
