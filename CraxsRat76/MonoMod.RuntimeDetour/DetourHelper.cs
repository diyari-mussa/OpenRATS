using System;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using MonoMod.Utils;

namespace MonoMod.RuntimeDetour;

internal static class DetourHelper
{
	private static readonly object _RuntimeLock = new object();

	private static bool _RuntimeInit = false;

	private static MonoMod.RuntimeDetour.IDetourRuntimePlatform _Runtime;

	private static readonly object _NativeLock = new object();

	private static bool _NativeInit = false;

	private static MonoMod.RuntimeDetour.IDetourNativePlatform _Native;

	private static readonly FieldInfo _f_Native = typeof(MonoMod.RuntimeDetour.DetourHelper).GetField("_Native", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly MethodInfo _m_ToNativeDetourData = typeof(MonoMod.RuntimeDetour.DetourHelper).GetMethod("ToNativeDetourData", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly MethodInfo _m_Copy = typeof(MonoMod.RuntimeDetour.IDetourNativePlatform).GetMethod("Copy");

	private static readonly MethodInfo _m_Apply = typeof(MonoMod.RuntimeDetour.IDetourNativePlatform).GetMethod("Apply");

	private static readonly ConstructorInfo _ctor_Exception = typeof(Exception).GetConstructor(new Type[1] { typeof(string) });

	public static MonoMod.RuntimeDetour.IDetourRuntimePlatform Runtime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	public static MonoMod.RuntimeDetour.IDetourNativePlatform Native
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void MakeWritable(this MonoMod.RuntimeDetour.IDetourNativePlatform plat, MonoMod.RuntimeDetour.NativeDetourData detour)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void MakeExecutable(this MonoMod.RuntimeDetour.IDetourNativePlatform plat, MonoMod.RuntimeDetour.NativeDetourData detour)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void FlushICache(this MonoMod.RuntimeDetour.IDetourNativePlatform plat, MonoMod.RuntimeDetour.NativeDetourData detour)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Write(this IntPtr to, ref int offs, byte value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Write(this IntPtr to, ref int offs, ushort value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Write(this IntPtr to, ref int offs, uint value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Write(this IntPtr to, ref int offs, ulong value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MethodBase GetIdentifiable(this MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IntPtr GetNativeStart(this MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IntPtr GetNativeStart(this Delegate method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IntPtr GetNativeStart(this Expression method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MethodInfo CreateILCopy(this MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool TryCreateILCopy(this MethodBase method, out MethodInfo dm)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static T Pin<T>(this T method) where T : MethodBase
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static T Unpin<T>(this T method) where T : MethodBase
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MethodInfo GenerateNativeProxy(IntPtr target, MethodBase signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static MonoMod.RuntimeDetour.NativeDetourData ToNativeDetourData(IntPtr method, IntPtr target, uint size, byte type, IntPtr extra)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static DynamicMethodDefinition StubCriticalDetour(this DynamicMethodDefinition dm)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void EmitDetourCopy(this ILProcessor il, IntPtr src, IntPtr dst, byte type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void EmitDetourApply(this ILProcessor il, MonoMod.RuntimeDetour.NativeDetourData data)
	{
		throw new Exception("禁");
	}
}
