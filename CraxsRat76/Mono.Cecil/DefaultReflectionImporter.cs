using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

internal class DefaultReflectionImporter : IReflectionImporter
{
	private enum ImportGenericKind
	{
		Definition,
		Open
	}

	protected readonly ModuleDefinition module;

	private static readonly Dictionary<Type, Mono.Cecil.Metadata.ElementType> type_etype_mapping = new Dictionary<Type, Mono.Cecil.Metadata.ElementType>(18)
	{
		{
			typeof(void),
			Mono.Cecil.Metadata.ElementType.Void
		},
		{
			typeof(bool),
			Mono.Cecil.Metadata.ElementType.Boolean
		},
		{
			typeof(char),
			Mono.Cecil.Metadata.ElementType.Char
		},
		{
			typeof(sbyte),
			Mono.Cecil.Metadata.ElementType.I1
		},
		{
			typeof(byte),
			Mono.Cecil.Metadata.ElementType.U1
		},
		{
			typeof(short),
			Mono.Cecil.Metadata.ElementType.I2
		},
		{
			typeof(ushort),
			Mono.Cecil.Metadata.ElementType.U2
		},
		{
			typeof(int),
			Mono.Cecil.Metadata.ElementType.I4
		},
		{
			typeof(uint),
			Mono.Cecil.Metadata.ElementType.U4
		},
		{
			typeof(long),
			Mono.Cecil.Metadata.ElementType.I8
		},
		{
			typeof(ulong),
			Mono.Cecil.Metadata.ElementType.U8
		},
		{
			typeof(float),
			Mono.Cecil.Metadata.ElementType.R4
		},
		{
			typeof(double),
			Mono.Cecil.Metadata.ElementType.R8
		},
		{
			typeof(string),
			Mono.Cecil.Metadata.ElementType.String
		},
		{
			typeof(TypedReference),
			Mono.Cecil.Metadata.ElementType.TypedByRef
		},
		{
			typeof(IntPtr),
			Mono.Cecil.Metadata.ElementType.I
		},
		{
			typeof(UIntPtr),
			Mono.Cecil.Metadata.ElementType.U
		},
		{
			typeof(object),
			Mono.Cecil.Metadata.ElementType.Object
		}
	};

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DefaultReflectionImporter(ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference ImportType(Type type, Mono.Cecil.ImportGenericContext context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference ImportType(Type type, Mono.Cecil.ImportGenericContext context, ImportGenericKind import_kind)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual IMetadataScope ImportScope(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool ImportOpenGenericType(Type type, ImportGenericKind import_kind)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool ImportOpenGenericMethod(MethodBase method, ImportGenericKind import_kind)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool IsNestedType(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference ImportTypeSpecification(Type type, Mono.Cecil.ImportGenericContext context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TypeReference ImportGenericParameter(Type type, Mono.Cecil.ImportGenericContext context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string NormalizeMethodName(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string NormalizeTypeFullName(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference ImportGenericInstance(Type type, Mono.Cecil.ImportGenericContext context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool IsTypeSpecification(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool IsGenericInstance(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Mono.Cecil.Metadata.ElementType ImportElementType(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected AssemblyNameReference ImportScope(Assembly assembly)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual AssemblyNameReference ImportReference(AssemblyName name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool TryGetAssemblyNameReference(AssemblyName name, out AssemblyNameReference assembly_reference)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FieldReference ImportField(FieldInfo field, Mono.Cecil.ImportGenericContext context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static FieldInfo ResolveFieldDefinition(FieldInfo field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static MethodBase ResolveMethodDefinition(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MethodReference ImportMethod(MethodBase method, Mono.Cecil.ImportGenericContext context, ImportGenericKind import_kind)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ImportGenericParameters(IGenericParameterProvider provider, Type[] arguments)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool IsMethodSpecification(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MethodReference ImportMethodSpecification(MethodBase method, Mono.Cecil.ImportGenericContext context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool HasCallingConvention(MethodBase method, CallingConventions conventions)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual TypeReference ImportReference(Type type, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual FieldReference ImportReference(FieldInfo field, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual MethodReference ImportReference(MethodBase method, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}
}
