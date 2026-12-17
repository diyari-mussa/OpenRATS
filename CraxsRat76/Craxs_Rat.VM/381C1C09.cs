using System;
using System.Collections.Generic;

internal static class _381C1C09
{
	private static readonly Dictionary<byte, _56601364> _083D1369;

	static _381C1C09()
	{
		_083D1369 = new Dictionary<byte, _56601364>();
		Type[] types = typeof(_381C1C09).Assembly.GetTypes();
		foreach (Type type in types)
		{
			if (typeof(_56601364).IsAssignableFrom(type) && !type.IsAbstract)
			{
				_56601364 _74497964 = (_56601364)Activator.CreateInstance(type);
				_083D1369[_74497964._73040C5C()] = _74497964;
			}
		}
	}

	public static _56601364 _06524D65(byte _01526E29)
	{
		return _083D1369[_01526E29];
	}
}
