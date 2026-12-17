using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MonoMod.Utils;

internal static class DynDll
{
	public static class DlopenFlags
	{
		public const int RTLD_LAZY = 1;

		public const int RTLD_NOW = 2;

		public const int RTLD_LOCAL = 0;

		public const int RTLD_GLOBAL = 256;
	}

	public static Dictionary<string, List<MonoMod.Utils.DynDllMapping>> Mappings;

	private static int dlVersion;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static T AsDelegate<T>(this IntPtr s) where T : class
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ResolveDynDllImports(this Type type, Dictionary<string, List<MonoMod.Utils.DynDllMapping>> mappings = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ResolveDynDllImports(object instance, Dictionary<string, List<MonoMod.Utils.DynDllMapping>> mappings = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void InternalResolveDynDllImports(Type type, object instance, Dictionary<string, List<MonoMod.Utils.DynDllMapping>> mappings)
	{
		throw new Exception("禁");
	}

	[DllImport("kernel32", SetLastError = true)]
	private static extern IntPtr GetModuleHandle(string lpModuleName);

	[DllImport("kernel32", SetLastError = true)]
	private static extern IntPtr LoadLibrary(string lpFileName);

	[DllImport("kernel32", SetLastError = true)]
	private static extern bool FreeLibrary(IntPtr hLibModule);

	[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

	[DllImport("dl", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "dlopen")]
	private static extern IntPtr dl_dlopen(string filename, int flags);

	[DllImport("dl", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "dlclose")]
	private static extern bool dl_dlclose(IntPtr handle);

	[DllImport("dl", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "dlsym")]
	private static extern IntPtr dl_dlsym(IntPtr handle, string symbol);

	[DllImport("dl", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "dlerror")]
	private static extern IntPtr dl_dlerror();

	[DllImport("libdl.so.2", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "dlopen")]
	private static extern IntPtr dl2_dlopen(string filename, int flags);

	[DllImport("libdl.so.2", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "dlclose")]
	private static extern bool dl2_dlclose(IntPtr handle);

	[DllImport("libdl.so.2", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "dlsym")]
	private static extern IntPtr dl2_dlsym(IntPtr handle, string symbol);

	[DllImport("libdl.so.2", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "dlerror")]
	private static extern IntPtr dl2_dlerror();

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static IntPtr dlopen(string filename, int flags)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool dlclose(IntPtr handle)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static IntPtr dlsym(IntPtr handle, string symbol)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static IntPtr dlerror()
	{
		throw new Exception("禁");
	}

	static DynDll()
	{
		Mappings = new Dictionary<string, List<MonoMod.Utils.DynDllMapping>>();
		dlVersion = 1;
		if (!MonoMod.Utils.PlatformHelper.Is(MonoMod.Utils.Platform.Windows))
		{
			dlerror();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool CheckError(out Exception exception)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IntPtr OpenLibrary(string name, bool skipMapping = false, int? flags = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool TryOpenLibrary(string name, out IntPtr libraryPtr, bool skipMapping = false, int? flags = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool InternalTryOpenLibrary(string name, out IntPtr libraryPtr, bool skipMapping, int? flags)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool CloseLibrary(IntPtr lib)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IntPtr GetFunction(this IntPtr libraryPtr, string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool TryGetFunction(this IntPtr libraryPtr, string name, out IntPtr functionPtr)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool InternalTryGetFunction(IntPtr libraryPtr, string name, out IntPtr functionPtr)
	{
		throw new Exception("禁");
	}
}
