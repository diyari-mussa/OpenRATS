using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

internal static class _6E22325E
{
	private static byte[] _2D12373E;

	private static _723B2A60 _46190461/* Not supported: data(C7 21 67 14 51 6E 0C A0 6B 54 26 57 DF D5 93 68 64 76 4C EF 7F 6C 3B 24 64 A3 54 C3 47 31 3C B7 59 73 3E D0 C9 BC 52 BA 07 5D E3 2D 1C CF 5A 2E A9 7D 77 A6 07 91 D3 39 9D 22 27 0A 17 EA AB 26 50 83 41 D5 06 CF D2 9E C0 33 F5 39 C1 F7 E6 A3 2A 1F 57 F2 FB A5 41 CC 5C 6E 5C 45 47 32 FC B6 68 F6 9E C6 AB 75 70 C2 98 3E 89 B2 42 76 E3 4C D1 B3 D4 4B 39 41 3E 64 6E 82 CB D2 1B 9B FB 09) */;


	// ILSpy dropped the FieldRVA payloads, so the initial data is supplied from
	// the embedded resources below (extracted from the shipped image).
	private static readonly uint[] _2D12373E_DATA = _2D12373E_Load();

	private static uint[] _2D12373E_Load()
	{
		return _Data.load("vmkey.bin");
	}

	public static void _20652A4E()
	{
		uint num = 32u;
		if (num == 0)
		{
			return;
		}
		uint[] array = new uint[num];
		array = _2D12373E_DATA;
		uint num2 = 123456u;
		uint[] array2 = new uint[16];
		for (int i = 0; i < 16; i++)
		{
			num2 ^= num2 >> 12;
			num2 ^= num2 << 25;
			num2 = (array2[i] = num2 ^ (num2 >> 27));
		}
		int j = 0;
		int num3 = 0;
		uint[] array3 = new uint[16];
		byte[] array4 = new byte[num * 4];
		for (; j < num; j += 16)
		{
			for (int k = 0; k < 16; k++)
			{
				array3[k] = array[j + k];
			}
			uint num4 = array3[8] * 43;
			uint num5 = array3[8] * 46;
			num4 += array3[3] << 5;
			num5 += array3[3] * 39;
			uint num6 = array3[8] * 13;
			num5 += array3[2] << 8;
			num5 += array3[2];
			num6 += array3[3] << 2;
			uint num7 = array3[8] * 46;
			num6 += array3[3] << 3;
			num5 += array3[1] * 133;
			num7 += array3[3] << 1;
			num7 += array3[3] << 5;
			num4 += array3[3];
			num4 += array3[2] * 232;
			num7 += array3[2] * 245;
			num4 += array3[1] * 116;
			num6 += array3[2] * 75;
			num6 += array3[1] << 3;
			array3[3] = num5;
			num6 += array3[1] << 5;
			num7 += array3[1] * 121;
			num5 = array3[3] << 3;
			array3[2] = num7;
			array3[1] = num4;
			array3[8] = num6;
			num7 = array3[3] << 5;
			array3[14] = array3[14] * 1202790997;
			num7 += array3[0] << 2;
			num4 = array3[3] * 27;
			num6 = array3[3] * 15;
			num5 += array3[0] << 3;
			num5 += array3[0];
			array3[9] = array3[9] ^ array3[11];
			array3[15] = array3[15] ^ array2[15];
			num7 += array3[0] << 5;
			num4 += array3[0] * 30;
			num4 += array3[4] << 1;
			num6 += array3[0] << 4;
			array3[8] = array3[8] ^ ~array3[10];
			num4 += array3[4] << 3;
			array3[14] = array3[14] - 3227531783u;
			array3[15] = array3[15] - array3[7];
			num5 += array3[4] << 2;
			num4 += array3[6] << 1;
			num6 += array3[0];
			array3[8] = array3[8] ^ array2[8];
			array3[12] = array3[12] ^ array2[12];
			num6 += array3[4] << 2;
			num6 += array3[4];
			num5 += array3[6] << 3;
			num7 += array3[4] * 11;
			num6 += array3[6] << 2;
			num6 += array3[6] << 4;
			num5 += array3[6];
			array3[9] = array3[9] ^ array2[9];
			array3[0] = num6;
			num7 += array3[6] * 42;
			array3[10] = array3[10] ^ array2[10];
			num4 += array3[6] << 5;
			array3[6] = num4;
			array3[4] = num7;
			num4 = array3[5] << 2;
			num6 = array3[5] << 5;
			num6 += array3[5];
			num6 += array3[11] * 82;
			array3[3] = num5;
			num5 = array3[5] * 14;
			num7 = array3[5] * 25;
			num5 += array3[11] << 1;
			num4 += array3[11] << 3;
			array3[1] = array3[1] ^ 0x9893024Au;
			num7 += array3[11] * 60;
			num5 += array3[11] << 5;
			num7 += array3[12] * 19;
			num7 += array3[13] * 87;
			num6 += array3[12] * 29;
			num4 += array3[11];
			num4 += array3[12] << 1;
			num4 += array3[13] * 13;
			array3[4] = array3[4] - array3[2];
			num6 += array3[13] * 118;
			num5 += array3[12] * 11;
			array3[9] = array3[9] ^ 0x13C38A0;
			num5 += array3[13] * 49;
			array3[5] = num4;
			array3[12] = num5;
			num5 = array3[15] * 43;
			num4 = array3[15] << 1;
			array3[9] = array3[9] ^ ~array3[6];
			array3[9] = array3[9] ^ 0xBB792CBAu;
			array3[11] = num7;
			array3[14] = array3[14] - array3[2];
			array3[13] = num6;
			num7 = array3[15] * 49;
			num5 += array3[1] * 7;
			num7 += array3[1] << 1;
			array3[14] = array3[14] ^ array2[14];
			num6 = array3[15] * 52;
			num5 += array3[11] * 62;
			num4 += array3[15] << 3;
			num6 += array3[1] << 2;
			num6 += array3[1];
			num4 += array3[1] << 1;
			num7 += array3[1];
			num4 += array3[11] * 13;
			array3[6] = array3[6] ^ array2[6];
			array3[14] = array3[14] ^ 0x9B698EEEu;
			array3[8] = array3[8] * 2710984749u;
			num4 += array3[13] * 15;
			num7 += array3[11] * 89;
			num5 += array3[13] * 63;
			array3[15] = num4;
			num7 += array3[13] * 67;
			num4 = array3[5] >> 1;
			num6 += array3[11] * 88;
			num6 += array3[13] * 73;
			array3[13] = num6;
			num6 = array3[10] >> 28;
			array3[11] = num7;
			array3[10] = array3[10] << 4;
			array3[10] = array3[10] | num6;
			num7 = array3[3] & 0x5C965630;
			array3[1] = num5;
			num6 = array3[12] << 23;
			array3[2] = array3[2] ^ array2[2];
			array3[4] = array3[4] ^ array2[4];
			array3[12] = array3[12] >> 9;
			array3[12] = array3[12] | num6;
			num6 = array3[13] >> 1;
			array3[13] = array3[13] << 31;
			array3[3] = array3[3] & 0xA369A9CFu;
			array3[13] = array3[13] | num6;
			num5 = array3[13] & 0xAB1DA850u;
			num6 = array3[1] & 0x34820BA8;
			array3[5] = array3[5] << 31;
			array3[5] = array3[5] | num4;
			array3[1] = array3[1] & 0xCB7DF457u;
			array3[13] = array3[13] & 0x54E257AF;
			array3[7] = array3[7] - 2258636445u;
			array3[1] = array3[1] | (array3[11] & 0x34820BA8);
			array3[14] = array3[14] ^ ~array3[8];
			num6 *= 718091647;
			array3[3] = array3[3] | (array3[0] & 0x5C965630);
			array3[13] = array3[13] | (array3[4] & 0xAB1DA850u);
			num7 *= 46496793;
			array3[8] = array3[8] ^ array3[6];
			num5 *= 970482447;
			array3[0] = array3[0] & 0xA369A9CFu;
			array3[5] = array3[5] ^ ~array3[10];
			array3[11] = array3[11] & 0xCB7DF457u;
			array3[13] = array3[13] ^ array2[13];
			array3[3] = array3[3] ^ array2[3];
			array3[0] = array3[0] | (num7 * 826023977);
			array3[11] = array3[11] | (num6 * 547654271);
			array3[1] = array3[1] ^ array2[1];
			num6 = array3[15] >> 11;
			array3[15] = array3[15] << 21;
			array3[15] = array3[15] | num6;
			array3[4] = array3[4] & 0x54E257AF;
			num7 = array3[7] << 23;
			array3[4] = array3[4] | (num5 * 338177007);
			array3[0] = array3[0] ^ 0x5F9D3C1C;
			array3[11] = array3[11] ^ ~array3[2];
			array3[7] = array3[7] >> 9;
			array3[11] = array3[11] ^ array2[11];
			num4 = array3[8] << 2;
			num6 = array3[10] << 17;
			array3[11] = array3[11] ^ array3[4];
			num4 += array3[8] << 3;
			array3[7] = array3[7] | num7;
			array3[10] = array3[10] >> 15;
			array3[6] = array3[6] - 98286703;
			array3[10] = array3[10] | num6;
			num5 = array3[14] >> 21;
			array3[14] = array3[14] << 11;
			array3[14] = array3[14] | num5;
			array3[15] = array3[15] ^ ~array3[1];
			num6 = array3[7] & 0xA8A774FAu;
			num7 = array3[8] * 29;
			array3[14] = array3[14] ^ 0x74FDC7A0;
			num6 *= 2174939625u;
			num5 = array3[1] * 3174726559u;
			array3[12] = array3[12] * 3036117159u;
			array3[1] = array3[13];
			num4 += array3[12] * 42;
			array3[13] = num5 * 1900011615;
			num5 = array3[2] & 0x657D32A6;
			array3[2] = array3[2] & 0x9A82CD59u;
			array3[0] = array3[0] ^ array2[0];
			array3[2] = array3[2] | (array3[9] & 0x657D32A6);
			array3[9] = array3[9] & 0x9A82CD59u;
			num5 *= 1006026943;
			array3[5] = array3[5] ^ array2[5];
			num4 += array3[15] * 31;
			array3[7] = array3[7] & 0x57588B05;
			array3[9] = array3[9] | (uint)((int)num5 * -864243905);
			array3[7] = array3[7] | (array3[0] & 0xA8A774FAu);
			num5 = array3[8] << 3;
			array3[0] = array3[0] & 0x57588B05;
			num7 += array3[12] * 102;
			num7 += array3[15] * 77;
			num5 += array3[8] << 4;
			num5 += array3[12] * 87;
			num5 += array3[15] * 69;
			num5 += array3[5] * 23;
			array3[0] = array3[0] | (num6 * 1480914521);
			num4 += array3[5] << 3;
			array3[3] = array3[3] * 3427857877u;
			num6 = array3[8] << 5;
			num6 += array3[12] * 116;
			num7 += array3[5] * 21;
			array3[8] = num4;
			array3[12] = num7;
			num6 += array3[15] * 89;
			num4 = array3[0] & 0xD6C5CDEEu;
			array3[15] = num5;
			num5 = array3[13] * 2491652195u;
			array3[13] = array3[3];
			array3[0] = array3[0] & 0x293A3211;
			num6 += array3[5] * 29;
			array3[3] = num5 * 2140383563;
			array3[0] = array3[0] | (array3[1] & 0xD6C5CDEEu);
			array3[1] = array3[1] & 0x293A3211;
			array3[5] = num6;
			num4 *= 3408898743u;
			array3[7] = array3[7] ^ array2[7];
			array3[1] = array3[1] | (uint)((int)num4 * -932228345);
			for (int l = 0; l < 16; l++)
			{
				uint num8 = array3[l];
				array4[num3++] = (byte)num8;
				array4[num3++] = (byte)(num8 >> 8);
				array4[num3++] = (byte)(num8 >> 16);
				array4[num3++] = (byte)(num8 >> 24);
				array2[l] ^= num8;
			}
		}
		_2D12373E = _47574F3A._12543945(array4);
	}

	public static string _5E09453B(int _24254049, int _2D132249, RuntimeMethodHandle _00076A70)
	{
		byte[] iLAsByteArray = MethodBase.GetMethodFromHandle(_00076A70).GetMethodBody().GetILAsByteArray();
		int num = iLAsByteArray[_2D132249] | (iLAsByteArray[_2D132249 + 1] << 8) | (iLAsByteArray[_2D132249 + 2] << 16) | (iLAsByteArray[_2D132249 + 3] << 24);
		_24254049 ^= num;
		_24254049 = (_24254049 * 761119877) ^ -1555152724;
		_24254049 = (_24254049 & 0x3FFFFFFF) << 2;
		int count = _2D12373E[_24254049] | (_2D12373E[_24254049 + 1] << 8) | (_2D12373E[_24254049 + 2] << 16) | (_2D12373E[_24254049 + 3] << 24);
		return string.Intern(Encoding.UTF8.GetString(_2D12373E, _24254049 + 4, count));
	}
}
