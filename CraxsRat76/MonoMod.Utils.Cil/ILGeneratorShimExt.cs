using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils.Cil;

internal static class ILGeneratorShimExt
{
	private static readonly Dictionary<Type, MethodInfo> _Emitters;

	private static readonly Dictionary<Type, MethodInfo> _EmittersShim;

	static ILGeneratorShimExt()
	{
		_Emitters = new Dictionary<Type, MethodInfo>();
		_EmittersShim = new Dictionary<Type, MethodInfo>();
		MethodInfo[] methods = typeof(ILGenerator).GetMethods();
		foreach (MethodInfo methodInfo in methods)
		{
			if (!(methodInfo.Name != "Emit"))
			{
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (parameters.Length == 2 && !(parameters[0].ParameterType != typeof(OpCode)))
				{
					_Emitters[parameters[1].ParameterType] = methodInfo;
				}
			}
		}
		methods = typeof(ILGeneratorShim).GetMethods();
		foreach (MethodInfo methodInfo2 in methods)
		{
			if (!(methodInfo2.Name != "Emit"))
			{
				ParameterInfo[] parameters2 = methodInfo2.GetParameters();
				if (parameters2.Length == 2 && !(parameters2[0].ParameterType != typeof(OpCode)))
				{
					_EmittersShim[parameters2[1].ParameterType] = methodInfo2;
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ILGeneratorShim GetProxiedShim(this ILGenerator il)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static T GetProxiedShim<T>(this ILGenerator il) where T : ILGeneratorShim
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static object DynEmit(this ILGenerator il, OpCode opcode, object operand)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static object DynEmit(this ILGenerator il, object[] emitArgs)
	{
		throw new Exception("禁");
	}
}
