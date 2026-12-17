using System;
using System.Runtime.InteropServices;
using System.Text;

namespace WinMM;

internal sealed class NativeMethods
{
	public delegate void waveOutProc(IntPtr hwo, WAVEOUTMESSAGE uMsg, IntPtr dwInstance, IntPtr dwParam1, IntPtr dwParam2);

	public delegate void waveInProc(IntPtr hwi, WAVEINMESSAGE uMsg, IntPtr dwInstance, IntPtr dwParam1, IntPtr dwParam2);

	[Flags]
	public enum WAVEOPENFLAGS
	{
		CALLBACK_NULL = 0,
		CALLBACK_WINDOW = 0x10000,
		CALLBACK_THREAD = 0x20000,
		[Obsolete]
		CALLBACK_TASK = 0x20000,
		CALLBACK_FUNCTION = 0x30000,
		WAVE_FORMAT_QUERY = 1,
		WAVE_ALLOWSYNC = 2,
		WAVE_MAPPED = 4,
		WAVE_FORMAT_DIRECT = 8
	}

	public enum WAVEHDRFLAGS
	{
		WHDR_BEGINLOOP = 4,
		WHDR_DONE = 1,
		WHDR_ENDLOOP = 8,
		WHDR_INQUEUE = 16,
		WHDR_PREPARED = 2
	}

	public enum WAVEOUTMESSAGE
	{
		WOM_OPEN = 955,
		WOM_CLOSE,
		WOM_DONE
	}

	public enum WAVEINMESSAGE
	{
		MM_WIM_OPEN = 958,
		MM_WIM_CLOSE,
		MM_WIM_DATA
	}

	public enum MMSYSERROR
	{
		MMSYSERR_NOERROR = 0,
		MMSYSERR_ERROR = 1,
		MMSYSERR_BADDEVICEID = 2,
		MMSYSERR_NOTENABLED = 3,
		MMSYSERR_ALLOCATED = 4,
		MMSYSERR_INVALHANDLE = 5,
		MMSYSERR_NODRIVER = 6,
		MMSYSERR_NOMEM = 7,
		MMSYSERR_NOTSUPPORTED = 8,
		MMSYSERR_BADERRNUM = 9,
		MMSYSERR_INVALFLAG = 10,
		MMSYSERR_INVALPARAM = 11,
		MMSYSERR_HANDLEBUSY = 12,
		MMSYSERR_INVALIDALIAS = 13,
		MMSYSERR_BADDB = 14,
		MMSYSERR_KEYNOTFOUND = 15,
		MMSYSERR_READERROR = 16,
		MMSYSERR_WRITEERROR = 17,
		MMSYSERR_DELETEERROR = 18,
		MMSYSERR_VALNOTFOUND = 19,
		MMSYSERR_NODRIVERCB = 20,
		MMSYSERR_MOREDATA = 21,
		WAVERR_BADFORMAT = 32,
		WAVERR_STILLPLAYING = 33,
		WAVERR_UNPREPARED = 34,
		WAVERR_SYNC = 35,
		MIDIERR_UNPREPARED = 64,
		MIDIERR_STILLPLAYING = 65,
		MIDIERR_NOMAP = 66,
		MIDIERR_NOTREADY = 67,
		MIDIERR_NODEVICE = 68,
		MIDIERR_INVALIDSETUP = 69,
		MIDIERR_BADOPENMODE = 70,
		MIDIERR_DONT_CONTINUE = 71,
		TIMERR_NOCANDO = 97,
		TIMERR_STRUCT = 129,
		JOYERR_PARMS = 165,
		JOYERR_NOCANDO = 166,
		JOYERR_UNPLUGGED = 167,
		MCIERR_INVALID_DEVICE_ID = 257,
		MCIERR_UNRECOGNIZED_KEYWORD = 259,
		MCIERR_UNRECOGNIZED_COMMAND = 261,
		MCIERR_HARDWARE = 262,
		MCIERR_INVALID_DEVICE_NAME = 263,
		MCIERR_OUT_OF_MEMORY = 264,
		MCIERR_DEVICE_OPEN = 265,
		MCIERR_CANNOT_LOAD_DRIVER = 266,
		MCIERR_MISSING_COMMAND_STRING = 267,
		MCIERR_PARAM_OVERFLOW = 268,
		MCIERR_MISSING_STRING_ARGUMENT = 269,
		MCIERR_BAD_INTEGER = 270,
		MCIERR_PARSER_INTERNAL = 271,
		MCIERR_DRIVER_INTERNAL = 272,
		MCIERR_MISSING_PARAMETER = 273,
		MCIERR_UNSUPPORTED_FUNCTION = 274,
		MCIERR_FILE_NOT_FOUND = 275,
		MCIERR_DEVICE_NOT_READY = 276,
		MCIERR_INTERNAL = 277,
		MCIERR_DRIVER = 278,
		MCIERR_CANNOT_USE_ALL = 279,
		MCIERR_MULTIPLE = 280,
		MCIERR_EXTENSION_NOT_FOUND = 281,
		MCIERR_OUTOFRANGE = 282,
		MCIERR_FLAGS_NOT_COMPATIBLE = 284,
		MCIERR_FILE_NOT_SAVED = 286,
		MCIERR_DEVICE_TYPE_REQUIRED = 287,
		MCIERR_DEVICE_LOCKED = 288,
		MCIERR_DUPLICATE_ALIAS = 289,
		MCIERR_BAD_CONSTANT = 290,
		MCIERR_MUST_USE_SHAREABLE = 291,
		MCIERR_MISSING_DEVICE_NAME = 292,
		MCIERR_BAD_TIME_FORMAT = 293,
		MCIERR_NO_CLOSING_QUOTE = 294,
		MCIERR_DUPLICATE_FLAGS = 295,
		MCIERR_INVALID_FILE = 296,
		MCIERR_NULL_PARAMETER_BLOCK = 297,
		MCIERR_UNNAMED_RESOURCE = 298,
		MCIERR_NEW_REQUIRES_ALIAS = 299,
		MCIERR_NOTIFY_ON_AUTO_OPEN = 300,
		MCIERR_NO_ELEMENT_ALLOWED = 301,
		MCIERR_NONAPPLICABLE_FUNCTION = 302,
		MCIERR_ILLEGAL_FOR_AUTO_OPEN = 303,
		MCIERR_FILENAME_REQUIRED = 304,
		MCIERR_EXTRA_CHARACTERS = 305,
		MCIERR_DEVICE_NOT_INSTALLED = 306,
		MCIERR_GET_CD = 307,
		MCIERR_SET_CD = 308,
		MCIERR_SET_DRIVE = 309,
		MCIERR_DEVICE_LENGTH = 310,
		MCIERR_DEVICE_ORD_LENGTH = 311,
		MCIERR_NO_INTEGER = 312,
		MCIERR_WAVE_OUTPUTSINUSE = 320,
		MCIERR_WAVE_SETOUTPUTINUSE = 321,
		MCIERR_WAVE_INPUTSINUSE = 322,
		MCIERR_WAVE_SETINPUTINUSE = 323,
		MCIERR_WAVE_OUTPUTUNSPECIFIED = 324,
		MCIERR_WAVE_INPUTUNSPECIFIED = 325,
		MCIERR_WAVE_OUTPUTSUNSUITABLE = 326,
		MCIERR_WAVE_SETOUTPUTUNSUITABLE = 327,
		MCIERR_WAVE_INPUTSUNSUITABLE = 328,
		MCIERR_WAVE_SETINPUTUNSUITABLE = 329,
		MCIERR_SEQ_DIV_INCOMPATIBLE = 336,
		MCIERR_SEQ_PORT_INUSE = 337,
		MCIERR_SEQ_PORT_NONEXISTENT = 338,
		MCIERR_SEQ_PORT_MAPNODEVICE = 339,
		MCIERR_SEQ_PORT_MISCERROR = 340,
		MCIERR_SEQ_TIMER = 341,
		MCIERR_SEQ_PORTUNSPECIFIED = 342,
		MCIERR_SEQ_NOMIDIPRESENT = 343,
		MCIERR_NO_WINDOW = 346,
		MCIERR_CREATEWINDOW = 347,
		MCIERR_FILE_READ = 348,
		MCIERR_FILE_WRITE = 349,
		MCIERR_NO_IDENTITY = 350,
		MIXERR_INVALLINE = 1024,
		MIXERR_INVALCONTROL = 1025,
		MIXERR_INVALVALUE = 1026,
		MIXERR_LASTERROR = 1026
	}

	[Flags]
	public enum WAVECAPS
	{
		WAVECAPS_PITCH = 1,
		WAVECAPS_PLAYBACKRATE = 2,
		WAVECAPS_VOLUME = 4,
		WAVECAPS_LRVOLUME = 8,
		WAVECAPS_SYNC = 0x10,
		WAVECAPS_SAMPLEACCURATE = 0x20,
		WAVECAPS_DIRECTSOUND = 0x40
	}

	[Flags]
	public enum WAVEFORMATS
	{
		WAVE_FORMAT_1M08 = 1,
		WAVE_FORMAT_1S08 = 2,
		WAVE_FORMAT_1M16 = 4,
		WAVE_FORMAT_1S16 = 8,
		WAVE_FORMAT_2M08 = 0x10,
		WAVE_FORMAT_2S08 = 0x20,
		WAVE_FORMAT_2M16 = 0x40,
		WAVE_FORMAT_2S16 = 0x80,
		WAVE_FORMAT_4M08 = 0x100,
		WAVE_FORMAT_4S08 = 0x200,
		WAVE_FORMAT_4M16 = 0x400,
		WAVE_FORMAT_4S16 = 0x800,
		WAVE_FORMAT_48M08 = 0x1000,
		WAVE_FORMAT_48S08 = 0x2000,
		WAVE_FORMAT_48M16 = 0x4000,
		WAVE_FORMAT_48S16 = 0x8000,
		WAVE_FORMAT_96M08 = 0x10000,
		WAVE_FORMAT_96S08 = 0x20000,
		WAVE_FORMAT_96M16 = 0x40000,
		WAVE_FORMAT_96S16 = 0x80000
	}

	public enum WAVEFORMATTAG
	{
		WAVE_FORMAT_PCM = 1,
		WAVE_FORMAT_ADPCM
	}

	[Flags]
	public enum PLAYSOUNDFLAGS
	{
		SND_SYNC = 0,
		SND_ASYNC = 1,
		SND_NODEFAULT = 2,
		SND_MEMORY = 4,
		SND_LOOP = 8,
		SND_NOSTOP = 0x10,
		SND_PURGE = 0x40,
		SND_APPLICATION = 0x80,
		SND_NOWAIT = 0x2000,
		SND_ALIAS = 0x10000,
		SND_FILENAME = 0x20000,
		SND_RESOURCE = 0x40004,
		SND_ALIAS_ID = 0x110000
	}

	public enum ErrorSource
	{
		WaveIn,
		WaveOut
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	internal struct WAVEOUTCAPS
	{
		public ushort wMid;

		public ushort wPid;

		public uint vDriverVersion;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string szPname;

		public WAVEFORMATS dwFormats;

		public ushort wChannels;

		public ushort wReserved1;

		public WAVECAPS dwSupport;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	internal struct WAVEINCAPS
	{
		public ushort wMid;

		public ushort wPid;

		public uint vDriverVersion;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string szPname;

		public uint dwFormats;

		public ushort wChannels;

		public ushort wReserved1;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	internal struct WAVEHDR
	{
		public IntPtr lpData;

		public uint dwBufferLength;

		public uint dwBytesRecorded;

		public IntPtr dwUser;

		public WAVEHDRFLAGS dwFlags;

		public uint dwLoops;

		public IntPtr lpNext;

		public uint reserved;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	internal struct WAVEFORMATEX
	{
		public short wFormatTag;

		public short nChannels;

		public int nSamplesPerSec;

		public int nAvgBytesPerSec;

		public short nBlockAlign;

		public short wBitsPerSample;

		public short cbSize;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	internal struct WAVEFORMATEXTENSIBLE
	{
		public short wFormatTag;

		public short nChannels;

		public int nSamplesPerSec;

		public int nAvgBytesPerSec;

		public short nBlockAlign;

		public short wBitsPerSample;

		public short cbSize;

		public ushort wValidBitsPerSample;

		public uint dwChannelMask;

		public Guid SubFormat;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	internal struct MMTIME
	{
		public uint wType;

		public uint wData1;

		public uint wData2;
	}

	private NativeMethods()
	{
	}

	public static void Throw(MMSYSERROR error, ErrorSource source)
	{
	}

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern uint PlaySound(string lpszSound, IntPtr hmod, PLAYSOUNDFLAGS fuSound);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveInAddBuffer(WaveInSafeHandle hwi, IntPtr pwh, uint cbwh);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveInClose(WaveInSafeHandle hwi);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveInGetDevCaps(UIntPtr uDeviceID, ref WAVEINCAPS pwic, uint cbwic);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveInGetErrorText(MMSYSERROR mmrError, StringBuilder pszText, uint cchText);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern uint waveInGetNumDevs();

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveInOpen(ref IntPtr phwi, uint uDeviceID, ref WAVEFORMATEX pwfx, waveInProc dwCallback, IntPtr dwCallbackInstance, WAVEOPENFLAGS fdwOpen);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveInPrepareHeader(WaveInSafeHandle hwi, IntPtr pwh, uint cbwh);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveInReset(WaveInSafeHandle hwi);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveInStart(WaveInSafeHandle hwi);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveInUnprepareHeader(WaveInSafeHandle hwi, IntPtr pwh, uint cbwh);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutClose(WaveOutSafeHandle hwo);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutGetDevCaps(UIntPtr uDeviceID, ref WAVEOUTCAPS pwoc, uint cbwoc);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutGetErrorText(MMSYSERROR mmrError, StringBuilder pszText, uint cchText);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern uint waveOutGetNumDevs();

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutGetPitch(WaveOutSafeHandle hwo, ref uint pdwPitch);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutGetPlaybackRate(WaveOutSafeHandle hwo, ref uint pdwRate);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutGetVolume(WaveOutSafeHandle hwo, ref uint pdwVolume);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutGetVolume(UIntPtr uDeviceID, ref uint pdwVolume);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutOpen(ref IntPtr phwo, uint uDeviceID, ref WAVEFORMATEX pwfx, waveOutProc dwCallback, IntPtr dwCallbackInstance, WAVEOPENFLAGS dwFlags);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutPause(WaveOutSafeHandle hwo);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutPrepareHeader(WaveOutSafeHandle hwo, IntPtr pwh, uint cbwh);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutReset(WaveOutSafeHandle hwo);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutRestart(WaveOutSafeHandle hwo);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutSetPitch(WaveOutSafeHandle hwo, uint pdwPitch);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutSetPlaybackRate(WaveOutSafeHandle hwo, uint dwRate);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutSetVolume(WaveOutSafeHandle hwo, uint dwVolume);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutSetVolume(UIntPtr uDeviceID, uint dwVolume);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutUnprepareHeader(WaveOutSafeHandle hwo, IntPtr pwh, uint cbwh);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern MMSYSERROR waveOutWrite(WaveOutSafeHandle hwo, IntPtr pwh, uint cbwh);
}
