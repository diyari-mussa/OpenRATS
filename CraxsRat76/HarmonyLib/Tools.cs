using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

internal class Tools
{
	internal struct TypeAndName
	{
		internal Type type;

		internal string name;
	}

	internal static readonly bool isWindows = Environment.OSVersion.Platform.Equals(PlatformID.Win32NT);

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static TypeAndName TypColonName(string typeColonName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void ValidateFieldType<F>(FieldInfo fieldInfo)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static AccessTools.FieldRef<T, F> FieldRefAccess<T, F>(FieldInfo fieldInfo, bool needCastclass)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static AccessTools.StructFieldRef<T, F> StructFieldRefAccess<T, F>(FieldInfo fieldInfo) where T : struct
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static AccessTools.FieldRef<F> StaticFieldRefAccess<F>(FieldInfo fieldInfo)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static FieldInfo GetInstanceField(Type type, string fieldName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool FieldRefNeedsClasscast(Type delegateInstanceType, Type declaringType)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void ValidateStructField<T, F>(FieldInfo fieldInfo) where T : struct
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Tools()
	{
		throw new Exception("禁");
	}
}
