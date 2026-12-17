using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Explicit)]
public struct _2E2B684F
{
	[FieldOffset(0)]
	private ulong _3B3B651F;

	[FieldOffset(0)]
	private double _18026E3D;

	[FieldOffset(0)]
	private uint _4D222534;

	[FieldOffset(0)]
	private float _41575721;

	[FieldOffset(0)]
	private ushort _2E685C59;

	[FieldOffset(0)]
	private byte _0B0D355A;

	[FieldOffset(8)]
	private object _2E246F17;

	public static readonly _2E2B684F _5B235273;

	[SpecialName]
	public ulong _1F675637()
	{
		return _3B3B651F;
	}

	[SpecialName]
	public void _0A1B6275(ulong _122A0A53)
	{
		_3B3B651F = _122A0A53;
		_2E246F17 = null;
	}

	[SpecialName]
	public uint _334C2A32()
	{
		return _4D222534;
	}

	[SpecialName]
	public void _6021120D(uint _122A0A53)
	{
		_4D222534 = _122A0A53;
		_2E246F17 = null;
	}

	[SpecialName]
	public ushort _0A5E575F()
	{
		return _2E685C59;
	}

	[SpecialName]
	public void _200A385E(ushort _122A0A53)
	{
		_2E685C59 = _122A0A53;
		_2E246F17 = null;
	}

	[SpecialName]
	public byte _3C381609()
	{
		return _0B0D355A;
	}

	[SpecialName]
	public void _75224E00(byte _122A0A53)
	{
		_0B0D355A = _122A0A53;
		_2E246F17 = null;
	}

	[SpecialName]
	public double _201E0218()
	{
		return _18026E3D;
	}

	[SpecialName]
	public void _38532045(double _122A0A53)
	{
		_18026E3D = _122A0A53;
		_2E246F17 = null;
	}

	[SpecialName]
	public float _03005833()
	{
		return _41575721;
	}

	[SpecialName]
	public void _5C3E776A(float _122A0A53)
	{
		_41575721 = _122A0A53;
		_2E246F17 = null;
	}

	[SpecialName]
	public object _0F09725F()
	{
		return _2E246F17;
	}

	[SpecialName]
	public void _4546771A(object _122A0A53)
	{
		_2E246F17 = _122A0A53;
		_3B3B651F = 0uL;
	}

	public unsafe static _2E2B684F _71034F18(object _695A6F0E, Type _44561F1D)
	{
		if (_44561F1D.IsEnum)
		{
			Type underlyingType = Enum.GetUnderlyingType(_44561F1D);
			return _71034F18(Convert.ChangeType(_695A6F0E, underlyingType), underlyingType);
		}
		switch (Type.GetTypeCode(_44561F1D))
		{
		case TypeCode.Byte:
			return new _2E2B684F
			{
				_0B0D355A = (byte)_695A6F0E
			};
		case TypeCode.SByte:
			return new _2E2B684F
			{
				_0B0D355A = (byte)(sbyte)_695A6F0E
			};
		case TypeCode.Boolean:
			return new _2E2B684F
			{
				_0B0D355A = (byte)(((bool)_695A6F0E) ? 1u : 0u)
			};
		case TypeCode.UInt16:
			return new _2E2B684F
			{
				_2E685C59 = (ushort)_695A6F0E
			};
		case TypeCode.Int16:
			return new _2E2B684F
			{
				_2E685C59 = (ushort)(short)_695A6F0E
			};
		case TypeCode.Char:
			return new _2E2B684F
			{
				_2E685C59 = (char)_695A6F0E
			};
		case TypeCode.UInt32:
			return new _2E2B684F
			{
				_4D222534 = (uint)_695A6F0E
			};
		case TypeCode.Int32:
			return new _2E2B684F
			{
				_4D222534 = (uint)(int)_695A6F0E
			};
		case TypeCode.UInt64:
			return new _2E2B684F
			{
				_3B3B651F = (ulong)_695A6F0E
			};
		case TypeCode.Int64:
			return new _2E2B684F
			{
				_3B3B651F = (ulong)(long)_695A6F0E
			};
		case TypeCode.Single:
			return new _2E2B684F
			{
				_41575721 = (float)_695A6F0E
			};
		case TypeCode.Double:
			return new _2E2B684F
			{
				_18026E3D = (double)_695A6F0E
			};
		default:
			if (_695A6F0E is Pointer)
			{
				return new _2E2B684F
				{
					_3B3B651F = (ulong)Pointer.Unbox(_695A6F0E)
				};
			}
			if (_695A6F0E is IntPtr)
			{
				return new _2E2B684F
				{
					_3B3B651F = (ulong)(long)(IntPtr)_695A6F0E
				};
			}
			if (_695A6F0E is UIntPtr)
			{
				return new _2E2B684F
				{
					_3B3B651F = (ulong)(UIntPtr)_695A6F0E
				};
			}
			if (_44561F1D.IsValueType)
			{
				return new _2E2B684F
				{
					_2E246F17 = _5A694566._1F361D0F(_695A6F0E, _44561F1D)
				};
			}
			return new _2E2B684F
			{
				_2E246F17 = _695A6F0E
			};
		}
	}

	public unsafe void _0E0B554A(_3E084337 _6034600D)
	{
		*(TypedReference*)_3E084337._222D6A4B(_6034600D) = __makeref(_4D222534);
	}

	public unsafe void _4F625323(_3E084337 _6034600D, Type _44561F1D)
	{
		if (_2E246F17 is ValueType && _44561F1D.IsValueType)
		{
			_3E736D26._3644441E(_2E246F17, _6034600D);
		}
		else
		{
			*(TypedReference*)_3E084337._222D6A4B(_6034600D) = __makeref(_2E246F17);
		}
	}

	public unsafe object _06552D29(Type _44561F1D)
	{
		if (_44561F1D.IsEnum)
		{
			return Enum.ToObject(_44561F1D, _06552D29(Enum.GetUnderlyingType(_44561F1D)));
		}
		switch (Type.GetTypeCode(_44561F1D))
		{
		case TypeCode.Byte:
			return _0B0D355A;
		case TypeCode.SByte:
			return (sbyte)_0B0D355A;
		case TypeCode.Boolean:
			return _0B0D355A != 0;
		case TypeCode.UInt16:
			return _2E685C59;
		case TypeCode.Int16:
			return (short)_2E685C59;
		case TypeCode.Char:
			return (char)_2E685C59;
		case TypeCode.UInt32:
			return _4D222534;
		case TypeCode.Int32:
			return (int)_4D222534;
		case TypeCode.UInt64:
			return _3B3B651F;
		case TypeCode.Int64:
			return (long)_3B3B651F;
		case TypeCode.Single:
			return _41575721;
		case TypeCode.Double:
			return _18026E3D;
		default:
			if (_44561F1D.IsPointer)
			{
				return Pointer.Box((void*)_3B3B651F, _44561F1D);
			}
			if ((object)_44561F1D == typeof(IntPtr))
			{
				return (IntPtr.Size == 8) ? new IntPtr((long)_3B3B651F) : new IntPtr((int)_4D222534);
			}
			if ((object)_44561F1D == typeof(UIntPtr))
			{
				return (IntPtr.Size == 8) ? new UIntPtr(_3B3B651F) : new UIntPtr(_4D222534);
			}
			return _5A694566._490C2C6B(_2E246F17);
		}
	}
}
