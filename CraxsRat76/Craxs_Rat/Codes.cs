using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Craxs_Rat;

[StandardModule]
internal sealed class Codes
{
	private enum EXECUTION_STATE
	{
		ES_SYSTEM_REQUIRED = 1,
		ES_DISPLAY_REQUIRED = 2,
		ES_CONTINUOUS = int.MinValue
	}

	public const int WM_NCLBUTTONDOWN = 161;

	public const int HT_CAPTION = 2;

	private static WebClient webc;

	private static ImageAttributes imageAttributes;

	private const uint WDA_NONE = 0u;

	public const uint WDA_MONITOR = 1u;

	private const uint WDA_EXCLUDEFROMCAPTURE = 17u;

	public static string TempPathCache;

	public static string[] pngs;

	private static Random rshit;

	private static WebBrowser wb;

	[SpecialName]
	private static long _0024STATIC_0024UploadDownload_0024021281A1AA_0024LastUpload;

	[SpecialName]
	private static StaticLocalInitFlag _0024STATIC_0024UploadDownload_0024021281A1AA_0024LastUpload_0024Init;

	[SpecialName]
	private static long _0024STATIC_0024UploadDownload_0024021281A1AA_0024LastDownload;

	[SpecialName]
	private static StaticLocalInitFlag _0024STATIC_0024UploadDownload_0024021281A1AA_0024LastDownload_0024Init;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Codes()
	{
		/*calli with instance method signature not supportd*/;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsValidPackageName(string packageName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool CheckPort(int Port)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string ServerMessage(string url, bool ispost = false, string postParams = "")
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string ReadConfig(string childName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int nearstmulti(int v, int n)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Bitmap ReadBitmapFromFile(string s_Path)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GetDriv()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string hashmd5(string file_name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string FindActivityInSmali(string TheApkPath, string activityName, string smaliFolderPath)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool FileInUse(string sFile)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static List<string> GetActivityNames(string manifestPath, bool OnlyMain)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static object ComputeHash(byte[] array)
	{
		throw new Exception("禁");
	}

	[DllImport("user32.dll")]
	public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

	[DllImport("user32.dll")]
	public static extern bool ReleaseCapture();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Image Base64ToImage(string base64string)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string ProcessJson(string chromeJson)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static object inializeReg()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void GetKeyFromReg(string key)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string getuserkey()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Encoding Encoding()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Image ChangeImageOpacity(Bitmap originalImage)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GenerateRandomFolderName(string nam)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void DirectoryDeleteLong(string directoryPath)
	{
		throw new Exception("禁");
	}

	[DllImport("user32.dll")]
	public static extern uint SetWindowDisplayAffinity(IntPtr hWnd, uint dwAffinity);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GetSpeed(string speed)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string Duration(int Time)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string ToTime(long Value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	public static byte[] CGzip(byte[] b)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	private static bool IsCompressedGZip(byte[] data)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static byte[] DEgzip(ref byte[] b)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CopyStreamToStream(Stream input, Stream output)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static T InlineAssignHelper<T>(ref T target, T value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static object BSEN(string Str)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Image BlankImage()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string Translate(string inputtext, string fromlangid, string tolangid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool MyMsgBox(string title, string msg, bool useno, Bitmap ico)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string CheckForUpdates()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	public static string Excuteapkeditor_pro(string apkpath)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	public static string Excuteapkeditor(string apkpath)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	public static string ExecuteDecompile(string apkpath, string outdir)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	public static string ExecuteSign(string apkpath, string outfilepath)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	public static string ExecuteCompile(string apkfolderpath, string outfilepath)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static object RegexMatcher(string text, string match)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GetAndroidVersionName(string sdkNumber)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	public static string ProcessStartWithOutput(string FileName, string Arguments, int waitfor = 5000)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	public static string RealPath(string path = "")
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	public static string ExtractName(string apkpath)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string ExtractPackage(string apkpath)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string WhatNewupdate()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	public static void File_zip_Decompress(string zipPath, string pathfolder)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	public static Image ResizeImage(Image inputImage, Size size, bool preserveAspectRatio = false)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GetHWID()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	public static object[] SplitByte(byte[] b, Array s)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static object Formatpassdata(string msg)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string ExtractDomain(string input)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int FindIndex(byte[] source, byte[] pattern)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obfuscation(Exclude = true)]
	public static string BSDE(string Str)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Point FixSize(Form lc0, Form lc1)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Array BytesConverter(long bytes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Array UploadDownload(long ParametersLong0, long ParametersLong1)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static byte[] DE(byte[] by, string k)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static RijndaelManaged Rijndle(string secretKey)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static byte[] FormatPacket(string Strings, byte[] bByte)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string[] GetStatistics(string data)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GetIPAddress()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int RateConverter(int Value, int Totalsize)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static byte[] GenerateKey(string key)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string AccessibilityEvent(int v)
	{
		throw new Exception("禁");
	}

	[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern EXECUTION_STATE SetThreadExecutionState(EXECUTION_STATE esflags);

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static EXECUTION_STATE Power()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void AcquirePower()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string AES_Encrypt(string input, string pass)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string AES_Decrypt(string text, string password)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string Encrypt(string text, string password)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string AesDecrypt(string input, string pass)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool isVmw()
	{
		throw new Exception("禁");
	}
}
