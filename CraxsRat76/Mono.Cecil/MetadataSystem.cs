using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using Mono.Cecil.Metadata;
using Mono.Collections.Generic;

namespace Mono.Cecil;

internal sealed class MetadataSystem
{
	internal AssemblyNameReference[] AssemblyReferences;

	internal ModuleReference[] ModuleReferences;

	internal TypeDefinition[] Types;

	internal TypeReference[] TypeReferences;

	internal FieldDefinition[] Fields;

	internal MethodDefinition[] Methods;

	internal MemberReference[] MemberReferences;

	internal Dictionary<uint, Collection<uint>> NestedTypes;

	internal Dictionary<uint, uint> ReverseNestedTypes;

	internal Dictionary<uint, Collection<Mono.Cecil.Metadata.Row<uint, MetadataToken>>> Interfaces;

	internal Dictionary<uint, Mono.Cecil.Metadata.Row<ushort, uint>> ClassLayouts;

	internal Dictionary<uint, uint> FieldLayouts;

	internal Dictionary<uint, uint> FieldRVAs;

	internal Dictionary<MetadataToken, uint> FieldMarshals;

	internal Dictionary<MetadataToken, Mono.Cecil.Metadata.Row<Mono.Cecil.Metadata.ElementType, uint>> Constants;

	internal Dictionary<uint, Collection<MetadataToken>> Overrides;

	internal Dictionary<MetadataToken, Mono.Cecil.Range[]> CustomAttributes;

	internal Dictionary<MetadataToken, Mono.Cecil.Range[]> SecurityDeclarations;

	internal Dictionary<uint, Mono.Cecil.Range> Events;

	internal Dictionary<uint, Mono.Cecil.Range> Properties;

	internal Dictionary<uint, Mono.Cecil.Metadata.Row<MethodSemanticsAttributes, MetadataToken>> Semantics;

	internal Dictionary<uint, Mono.Cecil.Metadata.Row<PInvokeAttributes, uint, uint>> PInvokes;

	internal Dictionary<MetadataToken, Mono.Cecil.Range[]> GenericParameters;

	internal Dictionary<uint, Collection<Mono.Cecil.Metadata.Row<uint, MetadataToken>>> GenericConstraints;

	internal Document[] Documents;

	internal Dictionary<uint, Collection<Mono.Cecil.Metadata.Row<uint, Mono.Cecil.Range, Mono.Cecil.Range, uint, uint, uint>>> LocalScopes;

	internal ImportDebugInformation[] ImportScopes;

	internal Dictionary<uint, uint> StateMachineMethods;

	internal Dictionary<MetadataToken, Mono.Cecil.Metadata.Row<Guid, uint, uint>[]> CustomDebugInformations;

	private static Dictionary<string, Mono.Cecil.Metadata.Row<Mono.Cecil.Metadata.ElementType, bool>> primitive_value_types;

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void InitializePrimitives()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void TryProcessPrimitiveTypeReference(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool TryGetPrimitiveElementType(TypeDefinition type, out Mono.Cecil.Metadata.ElementType etype)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryGetPrimitiveData(TypeReference type, out Mono.Cecil.Metadata.Row<Mono.Cecil.Metadata.ElementType, bool> primitive_data)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Clear()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AssemblyNameReference GetAssemblyNameReference(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeDefinition GetTypeDefinition(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddTypeDefinition(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference GetTypeReference(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddTypeReference(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FieldDefinition GetFieldDefinition(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddFieldDefinition(FieldDefinition field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodDefinition GetMethodDefinition(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddMethodDefinition(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MemberReference GetMemberReference(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddMemberReference(MemberReference member)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetNestedTypeMapping(TypeDefinition type, out Collection<uint> mapping)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetNestedTypeMapping(uint type_rid, Collection<uint> mapping)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemoveNestedTypeMapping(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetReverseNestedTypeMapping(TypeDefinition type, out uint declaring)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetReverseNestedTypeMapping(uint nested, uint declaring)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemoveReverseNestedTypeMapping(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetInterfaceMapping(TypeDefinition type, out Collection<Mono.Cecil.Metadata.Row<uint, MetadataToken>> mapping)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetInterfaceMapping(uint type_rid, Collection<Mono.Cecil.Metadata.Row<uint, MetadataToken>> mapping)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemoveInterfaceMapping(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddPropertiesRange(uint type_rid, Mono.Cecil.Range range)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetPropertiesRange(TypeDefinition type, out Mono.Cecil.Range range)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemovePropertiesRange(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddEventsRange(uint type_rid, Mono.Cecil.Range range)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetEventsRange(TypeDefinition type, out Mono.Cecil.Range range)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemoveEventsRange(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetGenericParameterRanges(IGenericParameterProvider owner, out Mono.Cecil.Range[] ranges)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemoveGenericParameterRange(IGenericParameterProvider owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetCustomAttributeRanges(ICustomAttributeProvider owner, out Mono.Cecil.Range[] ranges)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemoveCustomAttributeRange(ICustomAttributeProvider owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetSecurityDeclarationRanges(Mono.Cecil.ISecurityDeclarationProvider owner, out Mono.Cecil.Range[] ranges)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemoveSecurityDeclarationRange(Mono.Cecil.ISecurityDeclarationProvider owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetGenericConstraintMapping(GenericParameter generic_parameter, out Collection<Mono.Cecil.Metadata.Row<uint, MetadataToken>> mapping)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetGenericConstraintMapping(uint gp_rid, Collection<Mono.Cecil.Metadata.Row<uint, MetadataToken>> mapping)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemoveGenericConstraintMapping(GenericParameter generic_parameter)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetOverrideMapping(MethodDefinition method, out Collection<MetadataToken> mapping)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetOverrideMapping(uint rid, Collection<MetadataToken> mapping)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemoveOverrideMapping(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Document GetDocument(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetLocalScopes(MethodDefinition method, out Collection<Mono.Cecil.Metadata.Row<uint, Mono.Cecil.Range, Mono.Cecil.Range, uint, uint, uint>> scopes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetLocalScopes(uint method_rid, Collection<Mono.Cecil.Metadata.Row<uint, Mono.Cecil.Range, Mono.Cecil.Range, uint, uint, uint>> records)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ImportDebugInformation GetImportScope(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetStateMachineKickOffMethod(MethodDefinition method, out uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeDefinition GetFieldDeclaringType(uint field_rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeDefinition GetMethodDeclaringType(uint method_rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TypeDefinition BinaryRangeSearch(TypeDefinition[] types, uint rid, bool field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MetadataSystem()
	{
		throw new Exception("禁");
	}

	static MetadataSystem()
	{
		NETShieldRT.Execute();
	}
}
