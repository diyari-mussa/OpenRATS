using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[DefaultMember("Item")]
internal class _18221B25
{
	private class _5A3D4D70
	{
		public uint _77476B12;

		public IntPtr _28514358;

		public _5A3D4D70 _3129453E;

		protected virtual void _25755612()
		{
			try
			{
				if (_28514358 != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(_28514358);
					_28514358 = IntPtr.Zero;
				}
			}
			finally
			{
			}
		}

		public _5A3D4D70 _510A674B()
		{
			if (_28514358 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(_28514358);
				_28514358 = IntPtr.Zero;
			}
			return _3129453E;
		}
	}

	private List<_2E2B684F[]> _55742125 = new List<_2E2B684F[]>();

	private uint _70274705;

	private _5A3D4D70 _366F7700;

	[SpecialName]
	public _2E2B684F _64327137(uint _3F3F4F0F)
	{
		if (_3F3F4F0F > _70274705)
		{
			return _2E2B684F._5B235273;
		}
		uint index = _3F3F4F0F >> 6;
		return _55742125[(int)index][_3F3F4F0F & 0x3F];
	}

	[SpecialName]
	public void _3B33233E(uint _3F3F4F0F, _2E2B684F _122A0A53)
	{
		if (_3F3F4F0F <= _70274705)
		{
			uint index = _3F3F4F0F >> 6;
			_55742125[(int)index][_3F3F4F0F & 0x3F] = _122A0A53;
		}
	}

	public void _2B3C1E53(uint _70274705)
	{
		if (_70274705 > int.MaxValue)
		{
			throw new StackOverflowException();
		}
		uint num = _70274705 >> 6;
		if (num >= _55742125.Count)
		{
			do
			{
				_55742125.Add(new _2E2B684F[64]);
			}
			while (num >= _55742125.Count);
		}
		else if (num < _55742125.Count - 2)
		{
			do
			{
				_55742125.RemoveAt(_55742125.Count - 1);
			}
			while (num < _55742125.Count - 2);
		}
		uint num2 = (_70274705 & 0x3F) + 1;
		_2E2B684F[] array = _55742125[(int)num];
		while (num2 < array.Length && array[num2]._0F09725F() != null)
		{
			array[num2++] = _2E2B684F._5B235273;
		}
		if (num2 == array.Length && num + 1 < _55742125.Count)
		{
			num2 = 0u;
			array = _55742125[(int)(num + 1)];
			while (num2 < array.Length && array[num2]._0F09725F() != null)
			{
				array[num2++] = _2E2B684F._5B235273;
			}
		}
		this._70274705 = _70274705;
		_2C3B290A();
	}

	private void _2C3B290A()
	{
		while (_366F7700 != null && _366F7700._77476B12 > _70274705)
		{
			_366F7700 = _366F7700._510A674B();
		}
	}

	public IntPtr _6D5A2542(uint _090B5E65, uint _2B14516E)
	{
		_5A3D4D70 _5A3D4D = new _5A3D4D70
		{
			_77476B12 = _090B5E65,
			_28514358 = Marshal.AllocHGlobal((int)_2B14516E)
		};
		_5A3D4D70 _3129453E = _366F7700;
		while (_3129453E != null && _3129453E._3129453E != null && _3129453E._3129453E._77476B12 >= _090B5E65)
		{
			_3129453E = _3129453E._3129453E;
		}
		if (_3129453E == null)
		{
			_366F7700 = _5A3D4D;
		}
		else
		{
			_5A3D4D._3129453E = _3129453E._3129453E;
			_3129453E._3129453E = _5A3D4D;
		}
		return _5A3D4D._28514358;
	}

	public void _39481938()
	{
		for (_5A3D4D70 _5A3D4D = _366F7700; _5A3D4D != null; _5A3D4D = _5A3D4D._510A674B())
		{
		}
		_366F7700 = null;
	}

	protected virtual void _25755612()
	{
		try
		{
			_39481938();
		}
		finally
		{
		}
	}

	public void _50254311(uint _3F3F4F0F, _3E084337 _6034600D, Type _44561F1D)
	{
		if (_3F3F4F0F > _70274705)
		{
			throw new ExecutionEngineException();
		}
		_2E2B684F[] array = _55742125[(int)(_3F3F4F0F >> 6)];
		uint num = _3F3F4F0F & 0x3F;
		if (_44561F1D.IsEnum)
		{
			_44561F1D = Enum.GetUnderlyingType(_44561F1D);
		}
		if (_44561F1D.IsPrimitive || _44561F1D.IsPointer)
		{
			array[num]._0E0B554A(_6034600D);
			_3E736D26._67571A56(_6034600D, _44561F1D);
		}
		else
		{
			array[num]._4F625323(_6034600D, _44561F1D);
		}
	}
}
