using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MonoMod.Utils.Cil;

public abstract class ILGeneratorShim
{
	internal static class ILGeneratorBuilder
	{
		public const string Namespace = "MonoMod.Utils.Cil";

		public const string Name = "ILGeneratorProxy";

		public const string FullName = "MonoMod.Utils.Cil.ILGeneratorProxy";

		public const string TargetName = "Target";

		private static Type ProxyType;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public static Type GenerateProxy()
		{
			throw new Exception("禁");
		}

		static ILGeneratorBuilder()
		{
			NETShieldRT.Execute();
		}
	}

	public abstract int ILOffset { get; }

	public static Type ProxyType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public abstract void BeginCatchBlock(Type exceptionType);

	public abstract void BeginExceptFilterBlock();

	public abstract Label BeginExceptionBlock();

	public abstract void BeginFaultBlock();

	public abstract void BeginFinallyBlock();

	public abstract void BeginScope();

	public abstract LocalBuilder DeclareLocal(Type localType);

	public abstract LocalBuilder DeclareLocal(Type localType, bool pinned);

	public abstract Label DefineLabel();

	public abstract void Emit(OpCode opcode);

	public abstract void Emit(OpCode opcode, byte arg);

	public abstract void Emit(OpCode opcode, double arg);

	public abstract void Emit(OpCode opcode, short arg);

	public abstract void Emit(OpCode opcode, int arg);

	public abstract void Emit(OpCode opcode, long arg);

	public abstract void Emit(OpCode opcode, ConstructorInfo con);

	public abstract void Emit(OpCode opcode, Label label);

	public abstract void Emit(OpCode opcode, Label[] labels);

	public abstract void Emit(OpCode opcode, LocalBuilder local);

	public abstract void Emit(OpCode opcode, SignatureHelper signature);

	public abstract void Emit(OpCode opcode, FieldInfo field);

	public abstract void Emit(OpCode opcode, MethodInfo meth);

	public abstract void Emit(OpCode opcode, sbyte arg);

	public abstract void Emit(OpCode opcode, float arg);

	public abstract void Emit(OpCode opcode, string str);

	public abstract void Emit(OpCode opcode, Type cls);

	public abstract void EmitCall(OpCode opcode, MethodInfo methodInfo, Type[] optionalParameterTypes);

	public abstract void EmitCalli(OpCode opcode, CallingConventions callingConvention, Type returnType, Type[] parameterTypes, Type[] optionalParameterTypes);

	public abstract void EmitCalli(OpCode opcode, CallingConvention unmanagedCallConv, Type returnType, Type[] parameterTypes);

	public abstract void EmitWriteLine(LocalBuilder localBuilder);

	public abstract void EmitWriteLine(FieldInfo fld);

	public abstract void EmitWriteLine(string value);

	public abstract void EndExceptionBlock();

	public abstract void EndScope();

	public abstract void MarkLabel(Label loc);

	public abstract void ThrowException(Type excType);

	public abstract void UsingNamespace(string usingNamespace);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ILGenerator GetProxy()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Type GetProxyType<TShim>() where TShim : ILGeneratorShim
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Type GetProxyType(Type tShim)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected ILGeneratorShim()
	{
		throw new Exception("禁");
	}

	static ILGeneratorShim()
	{
		NETShieldRT.Execute();
	}
}
