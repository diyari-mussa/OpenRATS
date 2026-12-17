using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using Mono.Cecil.PE;
using Mono.Collections.Generic;

namespace Mono.Cecil;

internal sealed class ImmediateModuleReader : Mono.Cecil.ModuleReader
{
	private bool resolve_attributes;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ImmediateModuleReader(Mono.Cecil.PE.Image image)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void ReadModule()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ReadModule(ModuleDefinition module, bool resolve_attributes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadTypes(Collection<TypeDefinition> types)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadType(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadInterfaces(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadGenericParameters(IGenericParameterProvider provider)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadGenericParameterConstraints(GenericParameter parameter)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadSecurityDeclarations(Mono.Cecil.ISecurityDeclarationProvider provider)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadCustomAttributes(ICustomAttributeProvider provider)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadFields(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadMethods(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadParameters(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadProperties(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadEvents(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void ReadSymbols(ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadTypesSymbols(Collection<TypeDefinition> types, ISymbolReader symbol_reader)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadMethodsSymbols(TypeDefinition type, ISymbolReader symbol_reader)
	{
		throw new Exception("禁");
	}

	static ImmediateModuleReader()
	{
		NETShieldRT.Execute();
	}
}
