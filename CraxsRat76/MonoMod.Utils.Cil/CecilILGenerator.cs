using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace MonoMod.Utils.Cil;

public sealed class CecilILGenerator : ILGeneratorShim
{
	private class LabelInfo
	{
		public bool Emitted;

		public Instruction Instruction;

		public readonly List<Instruction> Branches;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public LabelInfo()
		{
			throw new Exception("禁");
		}

		static LabelInfo()
		{
			NETShieldRT.Execute();
		}
	}

	private class LabelledExceptionHandler
	{
		public Label TryStart;

		public Label TryEnd;

		public Label HandlerStart;

		public Label HandlerEnd;

		public Label FilterStart;

		public ExceptionHandlerType HandlerType;

		public TypeReference ExceptionType;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public LabelledExceptionHandler()
		{
			throw new Exception("禁");
		}

		static LabelledExceptionHandler()
		{
			NETShieldRT.Execute();
		}
	}

	private class ExceptionHandlerChain
	{
		private readonly CecilILGenerator IL;

		private readonly Label _Start;

		public readonly Label SkipAll;

		private Label _SkipHandler;

		private LabelledExceptionHandler _Prev;

		private LabelledExceptionHandler _Handler;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public ExceptionHandlerChain(CecilILGenerator il)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public LabelledExceptionHandler BeginHandler(ExceptionHandlerType type)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void EndHandler(LabelledExceptionHandler handler)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void End()
		{
			throw new Exception("禁");
		}

		static ExceptionHandlerChain()
		{
			NETShieldRT.Execute();
		}
	}

	private static readonly ConstructorInfo c_LocalBuilder;

	private static readonly FieldInfo f_LocalBuilder_position;

	private static readonly FieldInfo f_LocalBuilder_is_pinned;

	private static int c_LocalBuilder_params;

	private static readonly Dictionary<short, Mono.Cecil.Cil.OpCode> _MCCOpCodes;

	private static Label NullLabel;

	public readonly ILProcessor IL;

	private readonly Dictionary<Label, LabelInfo> _LabelInfos;

	private readonly List<LabelInfo> _LabelsToMark;

	private readonly List<LabelledExceptionHandler> _ExceptionHandlersToMark;

	private readonly Dictionary<LocalBuilder, VariableDefinition> _Variables;

	private readonly Stack<ExceptionHandlerChain> _ExceptionHandlers;

	private int labelCounter;

	private int _ILOffset;

	public override int ILOffset
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	unsafe static CecilILGenerator()
	{
		c_LocalBuilder = ((IEnumerable<ConstructorInfo>)typeof(LocalBuilder).GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)).OrderByDescending((Func<ConstructorInfo, int>)([MethodImpl(MethodImplOptions.NoInlining)] (ConstructorInfo c) =>
		{
			throw new Exception("禁");
		})).First();
		f_LocalBuilder_position = typeof(LocalBuilder).GetField("position", BindingFlags.Instance | BindingFlags.NonPublic);
		f_LocalBuilder_is_pinned = typeof(LocalBuilder).GetField("is_pinned", BindingFlags.Instance | BindingFlags.NonPublic);
		c_LocalBuilder_params = c_LocalBuilder.GetParameters().Length;
		_MCCOpCodes = new Dictionary<short, Mono.Cecil.Cil.OpCode>();
		FieldInfo[] fields = typeof(Mono.Cecil.Cil.OpCodes).GetFields(BindingFlags.Static | BindingFlags.Public);
		for (int num = 0; num < fields.Length; num++)
		{
			Mono.Cecil.Cil.OpCode value = (Mono.Cecil.Cil.OpCode)fields[num].GetValue(null);
			_MCCOpCodes[value.Value] = value;
		}
		Label nullLabel = default(Label);
		*(int*)(&nullLabel) = -1;
		NullLabel = nullLabel;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CecilILGenerator(ILProcessor il)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.Cil.OpCode _(System.Reflection.Emit.OpCode opcode)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private LabelInfo _(Label handle)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private VariableDefinition _(LocalBuilder handle)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference _(Type info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FieldReference _(FieldInfo info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MethodReference _(MethodBase info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Instruction ProcessLabels(Instruction ins)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override Label DefineLabel()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void MarkLabel(Label loc)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override LocalBuilder DeclareLocal(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override LocalBuilder DeclareLocal(Type type, bool pinned)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Emit(Instruction ins)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Emit(System.Reflection.Emit.OpCode opcode)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Emit(System.Reflection.Emit.OpCode opcode, byte arg)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Emit(System.Reflection.Emit.OpCode opcode, sbyte arg)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Emit(System.Reflection.Emit.OpCode opcode, short arg)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Emit(System.Reflection.Emit.OpCode opcode, int arg)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Emit(System.Reflection.Emit.OpCode opcode, long arg)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Emit(System.Reflection.Emit.OpCode opcode, float arg)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Emit(System.Reflection.Emit.OpCode opcode, double arg)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Emit(System.Reflection.Emit.OpCode opcode, string arg)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Emit(System.Reflection.Emit.OpCode opcode, Type arg)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Emit(System.Reflection.Emit.OpCode opcode, FieldInfo arg)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Emit(System.Reflection.Emit.OpCode opcode, ConstructorInfo arg)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Emit(System.Reflection.Emit.OpCode opcode, MethodInfo arg)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Emit(System.Reflection.Emit.OpCode opcode, Label label)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Emit(System.Reflection.Emit.OpCode opcode, Label[] labels)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Emit(System.Reflection.Emit.OpCode opcode, LocalBuilder local)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Emit(System.Reflection.Emit.OpCode opcode, SignatureHelper signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Emit(System.Reflection.Emit.OpCode opcode, ICallSiteGenerator signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void _EmitInlineVar(Mono.Cecil.Cil.OpCode opcode, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void EmitCall(System.Reflection.Emit.OpCode opcode, MethodInfo methodInfo, Type[] optionalParameterTypes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void EmitCalli(System.Reflection.Emit.OpCode opcode, CallingConventions callingConvention, Type returnType, Type[] parameterTypes, Type[] optionalParameterTypes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void EmitCalli(System.Reflection.Emit.OpCode opcode, CallingConvention unmanagedCallConv, Type returnType, Type[] parameterTypes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void EmitWriteLine(FieldInfo field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void EmitWriteLine(LocalBuilder localBuilder)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void EmitWriteLine(string value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void ThrowException(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override Label BeginExceptionBlock()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void BeginCatchBlock(Type exceptionType)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void BeginExceptFilterBlock()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void BeginFaultBlock()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void BeginFinallyBlock()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void EndExceptionBlock()
	{
		throw new Exception("禁");
	}

	public override void BeginScope()
	{
	}

	public override void EndScope()
	{
	}

	public override void UsingNamespace(string usingNamespace)
	{
	}
}
