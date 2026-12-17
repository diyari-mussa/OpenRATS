using System;
using System.Collections.Generic;

internal static class _5C1C620E
{
	private static readonly Dictionary<byte, _661D0257> _785B6D17;

	static _5C1C620E()
	{
		_785B6D17 = new Dictionary<byte, _661D0257>();
		Type[] types = typeof(_5C1C620E).Assembly.GetTypes();
		foreach (Type type in types)
		{
			if (typeof(_661D0257).IsAssignableFrom(type) && !type.IsAbstract)
			{
				_661D0257 _661D258 = (_661D0257)Activator.CreateInstance(type);
				_785B6D17[_661D258._73040C5C()] = _661D258;
			}
		}
	}

	public static _661D0257 _06524D65(byte _01526E29)
	{
		return _785B6D17[_01526E29];
	}
}
