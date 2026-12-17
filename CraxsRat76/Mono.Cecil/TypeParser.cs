using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Mono.Cecil;

internal class TypeParser
{
	private class Type
	{
		public const int Ptr = -1;

		public const int ByRef = -2;

		public const int SzArray = -3;

		public string type_fullname;

		public string[] nested_names;

		public int arity;

		public int[] specs;

		public Type[] generic_arguments;

		public string assembly;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public Type()
		{
			throw new Exception("禁");
		}

		static Type()
		{
			NETShieldRT.Execute();
		}
	}

	private readonly string fullname;

	private readonly int length;

	private int position;

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeParser(string fullname)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Type ParseType(bool fq_name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryGetArity(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryGetArity(string name, out int arity)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool ParseInt32(string value, out int result)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void TryAddArity(string name, ref int arity)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string ParsePart()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool IsDelimiter(char chr)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void TryParseWhiteSpace()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string[] ParseNestedNames()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool TryParse(char chr)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void Add<T>(ref T[] array, T item)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int[] ParseSpecs()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Type[] ParseGenericArguments(int arity)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string ParseAssemblyName()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static TypeReference ParseType(ModuleDefinition module, string fullname, bool typeDefinitionOnly = false)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TypeReference GetTypeReference(ModuleDefinition module, Type type_info, bool type_def_only)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TypeReference CreateSpecs(TypeReference type, Type type_info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TypeReference TryCreateGenericInstanceType(TypeReference type, Type type_info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void SplitFullName(string fullname, out string @namespace, out string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TypeReference CreateReference(Type type_info, ModuleDefinition module, IMetadataScope scope)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void AdjustGenericParameters(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static IMetadataScope GetMetadataScope(ModuleDefinition module, Type type_info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryGetDefinition(ModuleDefinition module, Type type_info, out TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryCurrentModule(ModuleDefinition module, Type type_info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string ToParseable(TypeReference type, bool top_level = true)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void AppendNamePart(string part, StringBuilder name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void AppendType(TypeReference type, StringBuilder name, bool fq_name, bool top_level)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string GetScopeFullName(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void AppendTypeSpecification(Mono.Cecil.TypeSpecification type, StringBuilder name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool RequiresFullyQualifiedName(TypeReference type, bool top_level)
	{
		throw new Exception("禁");
	}

	static TypeParser()
	{
		NETShieldRT.Execute();
	}
}
