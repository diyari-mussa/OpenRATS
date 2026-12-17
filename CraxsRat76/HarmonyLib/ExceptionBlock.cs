using System;
using System.Runtime.CompilerServices;

namespace HarmonyLib;

public class ExceptionBlock
{
	public ExceptionBlockType blockType;

	public Type catchType;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ExceptionBlock(ExceptionBlockType blockType, Type catchType = null)
	{
		throw new Exception("禁");
	}

	static ExceptionBlock()
	{
		NETShieldRT.Execute();
	}
}
