using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

internal static class _4A2F7739
{
	internal enum _083A7700
	{

	}

	internal enum _1E2B3534
	{

	}

	internal enum _5D79175C : uint
	{

	}

	internal enum _74396C6B : uint
	{

	}

	internal enum _1C293C78 : uint
	{

	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall, SetLastError = true)]
	internal unsafe delegate int _60306A49(IntPtr _6A6E730F, IntPtr _2F4D551E, _6D330265* _2E483D4A, [MarshalAs(UnmanagedType.U4)] _756D1315 _1E2B0631, IntPtr _6258074B, IntPtr _4A651713);

	[UnmanagedFunctionPointer(CallingConvention.StdCall, SetLastError = true)]
	internal unsafe delegate IntPtr* _3A6C685D();

	[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 136)]
	internal struct _6D330265
	{
		public IntPtr _0C041343;

		public IntPtr _45582049;

		public IntPtr _21094305;

		public uint _50720B69;

		public uint _74170003;
	}

	public enum _756D1315 : uint
	{

	}

	internal static readonly IntPtr _2A0C385E = IntPtr.Zero;

	[DllImport("crypt32.dll", EntryPoint = "CryptProtectMemory", SetLastError = true)]
	private static extern bool _2D23535D(IntPtr _05061D52, uint _34774B52, uint _3D761130);

	[DllImport("crypt32.dll", EntryPoint = "CryptUnprotectMemory", SetLastError = true)]
	private static extern bool _1C240D63(IntPtr _05061D52, uint _34774B52, uint _3D761130);

	[DllImport("kernel32.dll", EntryPoint = "LocalAlloc")]
	private unsafe static extern void* _050E4636(int _305E655A, ulong _436A6B70);

	[DllImport("kernel32.dll", EntryPoint = "LocalFree", SetLastError = true)]
	private static extern IntPtr _4E672971(IntPtr _00076A70);

	[DllImport("user32.dll", EntryPoint = "MessageBoxA")]
	private static extern int _013D1740(IntPtr _3B471116, string _58087744, string _49311D2C, uint _1B385401);

	[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Unicode, EntryPoint = "VirtualProtect", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal unsafe static extern bool _10024E3E(void* _54296757, uint _694C3752, uint _0206072B, out uint _63007556);

	[DllImport("kernel32.dll", EntryPoint = "VirtualProtect", SetLastError = true)]
	internal static extern bool _10024E3E(IntPtr _54296757, uint _694C3752, uint _0206072B, out uint _63007556);

	[DllImport("kernel32.dll", EntryPoint = "VirtualProtect", SetLastError = true)]
	internal static extern IntPtr _10024E3E(IntPtr _54296757, IntPtr _694C3752, IntPtr _0206072B, ref IntPtr _63007556);

	[DllImport("msvcrt.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "memcpy")]
	internal static extern IntPtr _3F397916(IntPtr _79495E0F, IntPtr _476E1B66, int _3A75205C);

	[DllImport("Kernel32.dll", EntryPoint = "RtlSecureZeroMemory")]
	internal unsafe static extern void _451D6228(byte* _79495E0F, int _2B14516E);

	[DllImport("kernel32.dll", EntryPoint = "CheckRemoteDebuggerPresent", ExactSpelling = true, SetLastError = true)]
	internal static extern bool _234C2652(IntPtr _1113681D, ref bool _470C5E08);

	[DllImport("kernel32.dll", EntryPoint = "ZeroMemory", SetLastError = true)]
	internal static extern IntPtr _760F2332(IntPtr _6936355A, IntPtr _2B14516E);

	[DllImport("kernel32.dll", EntryPoint = "ZeroMemory", SetLastError = true)]
	internal unsafe static extern bool _760F2332(byte* _1145326A, int _302F3A08);

	[DllImport("kernel32.dll", EntryPoint = "LoadLibrary", SetLastError = true)]
	internal static extern IntPtr _2E3B2968(string _6E057469);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "LoadLibrary", SetLastError = true)]
	internal static extern IntPtr _2E3B2968(IntPtr _6303194B);

	[DllImport("kernel32.dll", EntryPoint = "FreeLibrary", SetLastError = true)]
	internal static extern bool _0943706D(IntPtr _51042043);

	[DllImport("kernel32.dll", EntryPoint = "GetProcAddress", SetLastError = true)]
	internal unsafe static extern void* _1E6F1654(IntPtr _6E057469, string _1E031320);

	[DllImport("kernel32.dll", EntryPoint = "GetProcAddress", SetLastError = true)]
	internal static extern IntPtr _415E1F3C(IntPtr _6E057469, string _1E031320);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "GetProcAddress", ExactSpelling = true, SetLastError = true)]
	internal static extern IntPtr _415E1F3C(IntPtr _51042043, IntPtr _4346461F);

	[DllImport("msvcrt.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "memset")]
	internal static extern IntPtr _3E3F4774(IntPtr _79495E0F, int _4604433C, UIntPtr _3A75205C);

	[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Unicode, EntryPoint = "GetModuleHandle", SetLastError = true)]
	public unsafe static extern void* _2950085C(string _76246360);

	[DllImport("kernel32.dll", EntryPoint = "Wow64DisableWow64FsRedirection", SetLastError = true)]
	public static extern bool _5A50274C(ref IntPtr _652B462A);

	[DllImport("kernel32.dll", EntryPoint = "Wow64RevertWow64FsRedirection", SetLastError = true)]
	public static extern bool _23481223(IntPtr _652B462A);

	[DllImport("kernel32.dll", EntryPoint = "SwitchToThread", SetLastError = true)]
	internal static extern bool _48365E24();

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static _1E2B3534 _6755170C(string _0B501B0C)
	{
		_ = -107089170;
		return (_1E2B3534)_013D1740(IntPtr.Zero, _0B501B0C, _6E22325E._5E09453B(1861030226, 1, System.Reflection.MethodBase.GetCurrentMethod().MethodHandle), 0u);
	}

	internal static _1E2B3534 _6755170C(string _0B501B0C, string _75085754)
	{
		return (_1E2B3534)_013D1740(IntPtr.Zero, _0B501B0C, _75085754, 0u);
	}

	internal static _1E2B3534 _6755170C(string _0B501B0C, string _75085754, _083A7700 _392A2E65 = (_083A7700)0)
	{
		return (_1E2B3534)_013D1740(IntPtr.Zero, _0B501B0C, _75085754, (uint)_392A2E65);
	}

	internal static _1E2B3534 _6755170C(string _0B501B0C, string _75085754, _083A7700 _392A2E65, _1C293C78 _7628111D)
	{
		return (_1E2B3534)_013D1740(IntPtr.Zero, _0B501B0C, _75085754, (uint)_392A2E65 | (uint)_7628111D);
	}

	internal static _1E2B3534 _6755170C(string _0B501B0C, string _75085754, _083A7700 _392A2E65, _1C293C78 _7628111D, _5D79175C _3D2F6B2D)
	{
		return (_1E2B3534)_013D1740(IntPtr.Zero, _0B501B0C, _75085754, (uint)_392A2E65 | (uint)_7628111D | (uint)_3D2F6B2D);
	}

	internal static _1E2B3534 _6755170C(string _0B501B0C, string _75085754, _083A7700 _392A2E65, _1C293C78 _7628111D, _5D79175C _3D2F6B2D, _74396C6B _5518180E)
	{
		return (_1E2B3534)_013D1740(IntPtr.Zero, _0B501B0C, _75085754, (uint)_392A2E65 | (uint)_7628111D | (uint)_3D2F6B2D | (uint)_5518180E);
	}

	internal unsafe static void* _5C463B50(ulong _436A6B70)
	{
		return _050E4636(0, _436A6B70);
	}

	internal static bool _33675139(IntPtr _59056E0D)
	{
		if (_2A0C385E == _4E672971(_59056E0D))
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void _2D23535D(IntPtr _583F6E30, uint _39140472)
	{
		_2D23535D(_583F6E30, _39140472, 0u);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void _1C240D63(IntPtr _583F6E30, uint _39140472)
	{
		_1C240D63(_583F6E30, _39140472, 0u);
	}
}
