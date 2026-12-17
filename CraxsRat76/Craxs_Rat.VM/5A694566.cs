using System;

internal static class _5A694566
{
	public static _4D5B1000 _1F361D0F(object _73174F19, Type _11435367)
	{
		return (_4D5B1000)Activator.CreateInstance(typeof(global::_4258083A<>).MakeGenericType(_11435367), _73174F19);
	}

	public static object _490C2C6B(object _49461A2C)
	{
		if (_49461A2C is _4D5B1000)
		{
			return ((_4D5B1000)_49461A2C)._103A2E4F();
		}
		return _49461A2C;
	}
}
