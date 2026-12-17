using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Mono.Cecil;

namespace MonoMod.Utils;

internal sealed class MMReflectionImporter : IReflectionImporter
{
	private class _Provider : IReflectionImporterProvider
	{
		public bool? UseDefault;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public IReflectionImporter GetReflectionImporter(ModuleDefinition module)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Provider()
		{
			throw new Exception("禁");
		}

		static _Provider()
		{
			NETShieldRT.Execute();
		}
	}

	private enum GenericImportKind
	{
		Open,
		Definition
	}

	public static readonly IReflectionImporterProvider Provider = new _Provider();

	public static readonly IReflectionImporterProvider ProviderNoDefault = new _Provider
	{
		UseDefault = false
	};

	private readonly ModuleDefinition Module;

	private readonly Mono.Cecil.DefaultReflectionImporter Default;

	private readonly Dictionary<Assembly, AssemblyNameReference> CachedAsms;

	private readonly Dictionary<Module, TypeReference> CachedModuleTypes;

	private readonly Dictionary<Type, TypeReference> CachedTypes;

	private readonly Dictionary<FieldInfo, FieldReference> CachedFields;

	private readonly Dictionary<MethodBase, MethodReference> CachedMethods;

	public bool UseDefault;

	private readonly Dictionary<Type, TypeReference> ElementTypes;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MMReflectionImporter(ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool TryGetCachedType(Type type, out TypeReference typeRef, GenericImportKind importKind)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference SetCachedType(Type type, TypeReference typeRef, GenericImportKind importKind)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("Please use the Assembly overload instead.")]
	public AssemblyNameReference ImportReference(AssemblyName asm)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AssemblyNameReference ImportReference(Assembly asm)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference ImportModuleType(Module module, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference ImportReference(Type type, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool _IsGenericInstance(Type type, GenericImportKind importKind)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.GenericInstanceType _ImportGenericInstance(Type type, IGenericParameterProvider context, TypeReference typeRef)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference _ImportReference(Type type, IGenericParameterProvider context, GenericImportKind importKind = GenericImportKind.Open)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TypeReference ImportGenericParameter(Type type, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FieldReference ImportReference(FieldInfo field, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodReference ImportReference(MethodBase method, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MethodReference _ImportReference(MethodBase method, IGenericParameterProvider context, GenericImportKind importKind)
	{
		throw new Exception("禁");
	}
}
