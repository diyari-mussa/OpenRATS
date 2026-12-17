using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using Mono.Collections.Generic;

namespace Mono.Cecil.Rocks;

public static class ILParser
{
	private class ParseContext
	{
		public Mono.Cecil.Cil.CodeReader Code
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public int Position
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public Mono.Cecil.MetadataReader Metadata
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public Collection<VariableDefinition> Variables
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public IILVisitor Visitor
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public ParseContext()
		{
			throw new Exception("禁");
		}

		static ParseContext()
		{
			NETShieldRT.Execute();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Parse(MethodDefinition method, IILVisitor visitor)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ParseMethod(MethodDefinition method, IILVisitor visitor)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static ParseContext CreateContext(MethodDefinition method, IILVisitor visitor)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ParseFatMethod(ParseContext context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ParseCode(int code_size, ParseContext context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static VariableDefinition GetVariable(ParseContext context, int index)
	{
		throw new Exception("禁");
	}

	static ILParser()
	{
		NETShieldRT.Execute();
	}
}
