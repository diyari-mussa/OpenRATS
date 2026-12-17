using System;
using System.IO;

internal static class _47574F3A
{
	private struct _54267240
	{
		private uint _49622E5C;

		public void _4E0D2103()
		{
			_49622E5C = 1024u;
		}

		public uint _4F025F71(_4345611D _0927305E)
		{
			uint num = (_0927305E._504E6B2C >> 11) * _49622E5C;
			if (_0927305E._28722623 < num)
			{
				_0927305E._504E6B2C = num;
				_49622E5C += 2048 - _49622E5C >> 5;
				if (_0927305E._504E6B2C < 16777216)
				{
					_0927305E._28722623 = (_0927305E._28722623 << 8) | (byte)_0927305E._2E6E4523.ReadByte();
					_0927305E._504E6B2C <<= 8;
				}
				return 0u;
			}
			_0927305E._504E6B2C -= num;
			_0927305E._28722623 -= num;
			_49622E5C -= _49622E5C >> 5;
			if (_0927305E._504E6B2C < 16777216)
			{
				_0927305E._28722623 = (_0927305E._28722623 << 8) | (byte)_0927305E._2E6E4523.ReadByte();
				_0927305E._504E6B2C <<= 8;
			}
			return 1u;
		}
	}

	private struct _1955666E
	{
		private readonly _54267240[] _01667669;

		private readonly int _11253B79;

		public _1955666E(int _00064903)
		{
			_11253B79 = _00064903;
			_01667669 = new _54267240[1 << _00064903];
		}

		public void _4E0D2103()
		{
			for (uint num = 1u; num < 1 << _11253B79; num++)
			{
				_01667669[num]._4E0D2103();
			}
		}

		public uint _4F025F71(_4345611D _0927305E)
		{
			uint num = 1u;
			for (int num2 = _11253B79; num2 > 0; num2--)
			{
				num = (num << 1) + _01667669[num]._4F025F71(_0927305E);
			}
			return num - (uint)(1 << _11253B79);
		}

		public uint _3F1C1779(_4345611D _0927305E)
		{
			uint num = 1u;
			uint num2 = 0u;
			for (int i = 0; i < _11253B79; i++)
			{
				uint num3 = _01667669[num]._4F025F71(_0927305E);
				num <<= 1;
				num += num3;
				num2 |= num3 << i;
			}
			return num2;
		}

		public static uint _3F1C1779(_54267240[] _01667669, uint _6D54014C, _4345611D _0927305E, int _11253B79)
		{
			uint num = 1u;
			uint num2 = 0u;
			for (int i = 0; i < _11253B79; i++)
			{
				uint num3 = _01667669[_6D54014C + num]._4F025F71(_0927305E);
				num <<= 1;
				num += num3;
				num2 |= num3 << i;
			}
			return num2;
		}
	}

	private class _4345611D
	{
		public uint _28722623;

		public uint _504E6B2C;

		public Stream _2E6E4523;

		public void _4E0D2103(Stream _20290C3F)
		{
			_2E6E4523 = _20290C3F;
			_28722623 = 0u;
			_504E6B2C = uint.MaxValue;
			for (int i = 0; i < 5; i++)
			{
				_28722623 = (_28722623 << 8) | (byte)_2E6E4523.ReadByte();
			}
		}

		public void _5A71596A()
		{
			_2E6E4523 = null;
		}

		public void _03712817()
		{
			while (_504E6B2C < 16777216)
			{
				_28722623 = (_28722623 << 8) | (byte)_2E6E4523.ReadByte();
				_504E6B2C <<= 8;
			}
		}

		public uint _01221C07(int _4D092F0B)
		{
			uint num = _504E6B2C;
			uint num2 = _28722623;
			uint num3 = 0u;
			for (int num4 = _4D092F0B; num4 > 0; num4--)
			{
				num >>= 1;
				uint num5 = num2 - num >> 31;
				num2 -= num & (num5 - 1);
				num3 = (num3 << 1) | (1 - num5);
				if (num < 16777216)
				{
					num2 = (num2 << 8) | (byte)_2E6E4523.ReadByte();
					num <<= 8;
				}
			}
			_504E6B2C = num;
			_28722623 = num2;
			return num3;
		}
	}

	public class _39010649
	{
		private class _510B4D4D
		{
			private readonly _1955666E[] _4549514B = new _1955666E[16];

			private readonly _1955666E[] _55677406 = new _1955666E[16];

			private _54267240 _69216138;

			private _54267240 _3D582D52;

			private _1955666E _2F42136D = new _1955666E(8);

			private uint _29771714;

			public void _4911384F(uint _24074752)
			{
				for (uint num = _29771714; num < _24074752; num++)
				{
					_4549514B[num] = new _1955666E(3);
					_55677406[num] = new _1955666E(3);
				}
				_29771714 = _24074752;
			}

			public void _4E0D2103()
			{
				_69216138._4E0D2103();
				for (uint num = 0u; num < _29771714; num++)
				{
					_4549514B[num]._4E0D2103();
					_55677406[num]._4E0D2103();
				}
				_3D582D52._4E0D2103();
				_2F42136D._4E0D2103();
			}

			public uint _4F025F71(_4345611D _0927305E, uint _635D4557)
			{
				if (_69216138._4F025F71(_0927305E) == 0)
				{
					return _4549514B[_635D4557]._4F025F71(_0927305E);
				}
				uint num = 8u;
				if (_3D582D52._4F025F71(_0927305E) == 0)
				{
					return num + _55677406[_635D4557]._4F025F71(_0927305E);
				}
				num += 8;
				return num + _2F42136D._4F025F71(_0927305E);
			}
		}

		private class _59382860
		{
			private struct _09103C17
			{
				private _54267240[] _2302155D;

				public void _4911384F()
				{
					_2302155D = new _54267240[768];
				}

				public void _4E0D2103()
				{
					for (int i = 0; i < 768; i++)
					{
						_2302155D[i]._4E0D2103();
					}
				}

				public byte _71175409(_4345611D _0927305E)
				{
					uint num = 1u;
					do
					{
						num = (num << 1) | _2302155D[num]._4F025F71(_0927305E);
					}
					while (num < 256);
					return (byte)num;
				}

				public byte _120E2A0E(_4345611D _0927305E, byte _5B1D6D6C)
				{
					uint num = 1u;
					do
					{
						uint num2 = (uint)((_5B1D6D6C >> 7) & 1);
						_5B1D6D6C <<= 1;
						uint num3 = _2302155D[(1 + num2 << 8) + num]._4F025F71(_0927305E);
						num = (num << 1) | num3;
						if (num2 != num3)
						{
							while (num < 256)
							{
								num = (num << 1) | _2302155D[num]._4F025F71(_0927305E);
							}
							break;
						}
					}
					while (num < 256);
					return (byte)num;
				}
			}

			private _09103C17[] _451E184C;

			private int _63277774;

			private int _37185965;

			private uint _1469412A;

			public void _4911384F(int _28045C09, int _4D56572B)
			{
				if (_451E184C == null || _37185965 != _4D56572B || _63277774 != _28045C09)
				{
					_63277774 = _28045C09;
					_1469412A = (uint)((1 << _28045C09) - 1);
					_37185965 = _4D56572B;
					uint num = (uint)(1 << _37185965 + _63277774);
					_451E184C = new _09103C17[num];
					for (uint num2 = 0u; num2 < num; num2++)
					{
						_451E184C[num2]._4911384F();
					}
				}
			}

			public void _4E0D2103()
			{
				uint num = (uint)(1 << _37185965 + _63277774);
				for (uint num2 = 0u; num2 < num; num2++)
				{
					_451E184C[num2]._4E0D2103();
				}
			}

			private uint _0E3B571A(uint _3F3F4F0F, byte _2345393E)
			{
				return ((_3F3F4F0F & _1469412A) << _37185965) + (uint)(_2345393E >> 8 - _37185965);
			}

			public byte _71175409(_4345611D _0927305E, uint _3F3F4F0F, byte _2345393E)
			{
				return _451E184C[_0E3B571A(_3F3F4F0F, _2345393E)]._71175409(_0927305E);
			}

			public byte _120E2A0E(_4345611D _0927305E, uint _3F3F4F0F, byte _2345393E, byte _5B1D6D6C)
			{
				return _451E184C[_0E3B571A(_3F3F4F0F, _2345393E)]._120E2A0E(_0927305E, _5B1D6D6C);
			}
		}

		private readonly _54267240[] _0439720E = new _54267240[192];

		private readonly _54267240[] _1E312F73 = new _54267240[192];

		private readonly _54267240[] _0B2B1309 = new _54267240[12];

		private readonly _54267240[] _574C424C = new _54267240[12];

		private readonly _54267240[] _2B595E38 = new _54267240[12];

		private readonly _54267240[] _3F3D6208 = new _54267240[12];

		private readonly _510B4D4D _16200033 = new _510B4D4D();

		private readonly _59382860 _1B3F2E2E = new _59382860();

		private readonly _533B453E _5E646935 = new _533B453E();

		private readonly _54267240[] _49485357 = new _54267240[114];

		private readonly _1955666E[] _14733642 = new _1955666E[4];

		private readonly _4345611D _1C2B276F = new _4345611D();

		private readonly _510B4D4D _2D3F5348 = new _510B4D4D();

		private bool _4F475C77;

		private uint _072A710A;

		private uint _20501270;

		private _1955666E _44252F12 = new _1955666E(4);

		private uint _65426A0F;

		public _39010649()
		{
			_072A710A = uint.MaxValue;
			for (int i = 0; (long)i < 4L; i++)
			{
				_14733642[i] = new _1955666E(6);
			}
		}

		private void _00272641(uint _62700245)
		{
			if (_072A710A != _62700245)
			{
				_072A710A = _62700245;
				_20501270 = Math.Max(_072A710A, 1u);
				uint _21381C = Math.Max(_20501270, 4096u);
				_5E646935._4911384F(_21381C);
			}
		}

		private void _52216002(int _1311644C, int _002A454F)
		{
			_1B3F2E2E._4911384F(_1311644C, _002A454F);
		}

		private void _796E3F55(int _16263831)
		{
			uint num = (uint)(1 << _16263831);
			_16200033._4911384F(num);
			_2D3F5348._4911384F(num);
			_65426A0F = num - 1;
		}

		private void _4E0D2103(Stream _1E14361E, Stream _51451D04)
		{
			_1C2B276F._4E0D2103(_1E14361E);
			_5E646935._4E0D2103(_51451D04, _4F475C77);
			for (uint num = 0u; num < 12; num++)
			{
				for (uint num2 = 0u; num2 <= _65426A0F; num2++)
				{
					uint num3 = (num << 4) + num2;
					_0439720E[num3]._4E0D2103();
					_1E312F73[num3]._4E0D2103();
				}
				_0B2B1309[num]._4E0D2103();
				_574C424C[num]._4E0D2103();
				_2B595E38[num]._4E0D2103();
				_3F3D6208[num]._4E0D2103();
			}
			_1B3F2E2E._4E0D2103();
			for (uint num = 0u; num < 4; num++)
			{
				_14733642[num]._4E0D2103();
			}
			for (uint num = 0u; num < 114; num++)
			{
				_49485357[num]._4E0D2103();
			}
			_16200033._4E0D2103();
			_2D3F5348._4E0D2103();
			_44252F12._4E0D2103();
		}

		public void _28722623(Stream _1E14361E, Stream _51451D04, long _456A3F79, long _700D081A)
		{
			_4E0D2103(_1E14361E, _51451D04);
			_34263C76 _34263C = default(_34263C76);
			_34263C._4E0D2103();
			uint num = 0u;
			uint num2 = 0u;
			uint num3 = 0u;
			uint num4 = 0u;
			ulong num5 = 0uL;
			if (num5 < (ulong)_700D081A)
			{
				_0439720E[_34263C._255F3378 << 4]._4F025F71(_1C2B276F);
				_34263C._05166D00();
				byte _09731D = _1B3F2E2E._71175409(_1C2B276F, 0u, 0);
				_5E646935._19451362(_09731D);
				num5++;
			}
			while (num5 < (ulong)_700D081A)
			{
				uint num6 = (uint)(int)num5 & _65426A0F;
				if (_0439720E[(_34263C._255F3378 << 4) + num6]._4F025F71(_1C2B276F) == 0)
				{
					byte _2345393E = _5E646935._1E43536F(0u);
					byte _09731D2 = (_34263C._670A332C() ? _1B3F2E2E._71175409(_1C2B276F, (uint)num5, _2345393E) : _1B3F2E2E._120E2A0E(_1C2B276F, (uint)num5, _2345393E, _5E646935._1E43536F(num)));
					_5E646935._19451362(_09731D2);
					_34263C._05166D00();
					num5++;
					continue;
				}
				uint num8;
				if (_0B2B1309[_34263C._255F3378]._4F025F71(_1C2B276F) == 1)
				{
					if (_574C424C[_34263C._255F3378]._4F025F71(_1C2B276F) == 0)
					{
						if (_1E312F73[(_34263C._255F3378 << 4) + num6]._4F025F71(_1C2B276F) == 0)
						{
							_34263C._00760467();
							_5E646935._19451362(_5E646935._1E43536F(num));
							num5++;
							continue;
						}
					}
					else
					{
						uint num7;
						if (_2B595E38[_34263C._255F3378]._4F025F71(_1C2B276F) == 0)
						{
							num7 = num2;
						}
						else
						{
							if (_3F3D6208[_34263C._255F3378]._4F025F71(_1C2B276F) == 0)
							{
								num7 = num3;
							}
							else
							{
								num7 = num4;
								num4 = num3;
							}
							num3 = num2;
						}
						num2 = num;
						num = num7;
					}
					num8 = _2D3F5348._4F025F71(_1C2B276F, num6) + 2;
					_34263C._19505B5B();
				}
				else
				{
					num4 = num3;
					num3 = num2;
					num2 = num;
					num8 = 2 + _16200033._4F025F71(_1C2B276F, num6);
					_34263C._71286252();
					uint num9 = _14733642[_42465F2C(num8)]._4F025F71(_1C2B276F);
					if (num9 >= 4)
					{
						int num10 = (int)((num9 >> 1) - 1);
						num = (2 | (num9 & 1)) << num10;
						if (num9 < 14)
						{
							num += _1955666E._3F1C1779(_49485357, num - num9 - 1, _1C2B276F, num10);
						}
						else
						{
							num += _1C2B276F._01221C07(num10 - 4) << 4;
							num += _44252F12._3F1C1779(_1C2B276F);
						}
					}
					else
					{
						num = num9;
					}
				}
				if ((num >= num5 || num >= _20501270) && num == uint.MaxValue)
				{
					break;
				}
				_5E646935._7658243B(num, num8);
				num5 += num8;
			}
			_5E646935._484D084B();
			_5E646935._5A71596A();
			_1C2B276F._5A71596A();
		}

		public void _5D5B4526(byte[] _06663736)
		{
			int _002A454F = _06663736[0] % 9;
			int num = _06663736[0] / 9;
			int _1311644C = num % 5;
			int _74497964 = num / 5;
			uint num2 = 0u;
			for (int i = 0; i < 4; i++)
			{
				num2 += (uint)(_06663736[1 + i] << i * 8);
			}
			_00272641(num2);
			_52216002(_1311644C, _002A454F);
			_796E3F55(_74497964);
		}

		private static uint _42465F2C(uint _26002460)
		{
			_26002460 -= 2;
			if (_26002460 < 4)
			{
				return _26002460;
			}
			return 3u;
		}
	}

	private class _533B453E
	{
		private byte[] _13767314;

		private uint _1E5E622E;

		private Stream _2C4E621B;

		private uint _2E276551;

		private uint _48577711;

		public void _4911384F(uint _21381C46)
		{
			if (_48577711 != _21381C46)
			{
				_13767314 = new byte[_21381C46];
			}
			_48577711 = _21381C46;
			_1E5E622E = 0u;
			_2E276551 = 0u;
		}

		public void _4E0D2103(Stream _20290C3F, bool _12113019)
		{
			_5A71596A();
			_2C4E621B = _20290C3F;
			if (!_12113019)
			{
				_2E276551 = 0u;
				_1E5E622E = 0u;
			}
		}

		public void _5A71596A()
		{
			_484D084B();
			_2C4E621B = null;
			Buffer.BlockCopy(new byte[_13767314.Length], 0, _13767314, 0, _13767314.Length);
		}

		public void _484D084B()
		{
			uint num = _1E5E622E - _2E276551;
			if (num != 0)
			{
				_2C4E621B.Write(_13767314, (int)_2E276551, (int)num);
				if (_1E5E622E >= _48577711)
				{
					_1E5E622E = 0u;
				}
				_2E276551 = _1E5E622E;
			}
		}

		public void _7658243B(uint _77141D5D, uint _26002460)
		{
			uint num = _1E5E622E - _77141D5D - 1;
			if (num >= _48577711)
			{
				num += _48577711;
			}
			while (_26002460 != 0)
			{
				if (num >= _48577711)
				{
					num = 0u;
				}
				_13767314[_1E5E622E++] = _13767314[num++];
				if (_1E5E622E >= _48577711)
				{
					_484D084B();
				}
				_26002460--;
			}
		}

		public void _19451362(byte _09731D29)
		{
			_13767314[_1E5E622E++] = _09731D29;
			if (_1E5E622E >= _48577711)
			{
				_484D084B();
			}
		}

		public byte _1E43536F(uint _77141D5D)
		{
			uint num = _1E5E622E - _77141D5D - 1;
			if (num >= _48577711)
			{
				num += _48577711;
			}
			return _13767314[num];
		}
	}

	private struct _34263C76
	{
		public uint _255F3378;

		public void _4E0D2103()
		{
			_255F3378 = 0u;
		}

		public void _05166D00()
		{
			if (_255F3378 < 4)
			{
				_255F3378 = 0u;
			}
			else if (_255F3378 < 10)
			{
				_255F3378 -= 3u;
			}
			else
			{
				_255F3378 -= 6u;
			}
		}

		public void _71286252()
		{
			_255F3378 = ((_255F3378 < 7) ? 7u : 10u);
		}

		public void _19505B5B()
		{
			_255F3378 = ((_255F3378 < 7) ? 8u : 11u);
		}

		public void _00760467()
		{
			_255F3378 = ((_255F3378 < 7) ? 9u : 11u);
		}

		public bool _670A332C()
		{
			return _255F3378 < 7;
		}
	}

	public static byte[] _12543945(byte[] _292E1A46)
	{
		MemoryStream memoryStream = new MemoryStream(_292E1A46);
		_39010649 _74497964 = new _39010649();
		byte[] array = new byte[5];
		for (int i = 0; i < 5; i += memoryStream.Read(array, i, 5 - i))
		{
		}
		_74497964._5D5B4526(array);
		for (int i = 0; i < 4; i += memoryStream.Read(array, i, 4 - i))
		{
		}
		if (!BitConverter.IsLittleEndian)
		{
			int num = array.GetLowerBound(0);
			int num2 = array.GetLowerBound(0) + 4 - 1;
			if (array.Length > 0)
			{
				while (num < num2)
				{
					byte b = array[num];
					array[num] = array[num2];
					array[num2] = b;
					num++;
					num2--;
				}
			}
			else
			{
				while (num < num2)
				{
					object value = array.GetValue(num);
					array.SetValue(array.GetValue(num2), num);
					array.SetValue(value, num2);
					num++;
					num2--;
				}
			}
		}
		int num3 = BitConverter.ToInt32(array, 0);
		byte[] array3 = new byte[num3];
		MemoryStream _51451D = new MemoryStream(array3, writable: true);
		long _456A3F = memoryStream.Length - 5 - 4;
		_74497964._28722623(memoryStream, _51451D, _456A3F, num3);
		return array3;
	}
}
