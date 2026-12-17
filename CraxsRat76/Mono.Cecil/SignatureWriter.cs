using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using Mono.Cecil.Metadata;
using Mono.Cecil.PE;
using Mono.Collections.Generic;

namespace Mono.Cecil;

internal sealed class SignatureWriter : Mono.Cecil.PE.ByteBuffer
{
	private readonly Mono.Cecil.MetadataBuilder metadata;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SignatureWriter(Mono.Cecil.MetadataBuilder metadata)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteElementType(Mono.Cecil.Metadata.ElementType element_type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteUTF8String(string @string)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteMethodSignature(IMethodSignature method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint MakeTypeDefOrRefCodedRID(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteTypeToken(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteTypeSignature(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteArrayTypeSignature(Mono.Cecil.ArrayType array)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteGenericInstanceSignature(Mono.Cecil.IGenericInstance instance)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteModifierSignature(Mono.Cecil.Metadata.ElementType element_type, Mono.Cecil.IModifierType type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool TryWriteElementType(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteConstantString(string value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteConstantPrimitive(object value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteCustomAttributeConstructorArguments(CustomAttribute attribute)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteCustomAttributeFixedArgument(TypeReference type, CustomAttributeArgument argument)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteCustomAttributeFixedArrayArgument(Mono.Cecil.ArrayType type, CustomAttributeArgument argument)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteCustomAttributeElement(TypeReference type, CustomAttributeArgument argument)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteCustomAttributeValue(TypeReference type, object value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteCustomAttributeTypeValue(TypeReference value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WritePrimitiveValue(object value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteCustomAttributeEnumValue(TypeReference enum_type, object value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteCustomAttributeFieldOrPropType(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteCustomAttributeNamedArguments(CustomAttribute attribute)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int GetNamedArgumentCount(Mono.Cecil.ICustomAttribute attribute)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteICustomAttributeNamedArguments(Mono.Cecil.ICustomAttribute attribute)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteCustomAttributeNamedArguments(byte kind, Collection<CustomAttributeNamedArgument> named_arguments)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteCustomAttributeNamedArgument(byte kind, CustomAttributeNamedArgument named_argument)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteSecurityAttribute(SecurityAttribute attribute)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteSecurityDeclaration(SecurityDeclaration declaration)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteXmlSecurityDeclaration(SecurityDeclaration declaration)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string GetXmlSecurityDeclaration(SecurityDeclaration declaration)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteTypeReference(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteMarshalInfo(MarshalInfo marshal_info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteNativeType(NativeType native)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteVariantType(Mono.Cecil.VariantType variant)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteSequencePoints(MethodDebugInformation info)
	{
		throw new Exception("禁");
	}

	static SignatureWriter()
	{
		NETShieldRT.Execute();
	}
}
