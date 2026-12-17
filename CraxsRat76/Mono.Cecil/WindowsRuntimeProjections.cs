using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mono.Collections.Generic;

namespace Mono.Cecil;

internal sealed class WindowsRuntimeProjections
{
	private struct ProjectionInfo
	{
		public readonly string WinRTNamespace;

		public readonly string ClrNamespace;

		public readonly string ClrName;

		public readonly string ClrAssembly;

		public readonly bool Attribute;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public ProjectionInfo(string winrt_namespace, string clr_namespace, string clr_name, string clr_assembly, bool attribute = false)
		{
			throw new Exception("禁");
		}

		static ProjectionInfo()
		{
			NETShieldRT.Execute();
		}
	}

	private static readonly Version version = new Version(4, 0, 0, 0);

	private static readonly byte[] contract_pk_token = new byte[8] { 176, 63, 95, 127, 17, 213, 10, 58 };

	private static readonly byte[] contract_pk = new byte[160]
	{
		0, 36, 0, 0, 4, 128, 0, 0, 148, 0,
		0, 0, 6, 2, 0, 0, 0, 36, 0, 0,
		82, 83, 65, 49, 0, 4, 0, 0, 1, 0,
		1, 0, 7, 209, 250, 87, 196, 174, 217, 240,
		163, 46, 132, 170, 15, 174, 253, 13, 233, 232,
		253, 106, 236, 143, 135, 251, 3, 118, 108, 131,
		76, 153, 146, 30, 178, 59, 231, 154, 217, 213,
		220, 193, 221, 154, 210, 54, 19, 33, 2, 144,
		11, 114, 60, 249, 128, 149, 127, 196, 225, 119,
		16, 143, 198, 7, 119, 79, 41, 232, 50, 14,
		146, 234, 5, 236, 228, 232, 33, 192, 165, 239,
		232, 241, 100, 92, 76, 12, 147, 193, 171, 153,
		40, 93, 98, 44, 170, 101, 44, 29, 250, 214,
		61, 116, 93, 111, 45, 229, 241, 126, 94, 175,
		15, 196, 150, 61, 38, 28, 138, 18, 67, 101,
		24, 32, 109, 192, 147, 52, 77, 90, 210, 147
	};

	private static Dictionary<string, ProjectionInfo> projections;

	private readonly ModuleDefinition module;

	private Version corlib_version;

	private AssemblyNameReference[] virtual_references;

	private static Dictionary<string, ProjectionInfo> Projections
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	private AssemblyNameReference[] VirtualReferences
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public WindowsRuntimeProjections(ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Project(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Mono.Cecil.TypeDefinitionTreatment GetWellKnownTypeDefinitionTreatment(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Mono.Cecil.TypeDefinitionTreatment GenerateRedirectionInformation(TypeDefinition type, out Collection<MethodDefinition> redirectedMethods, out Collection<KeyValuePair<InterfaceImplementation, InterfaceImplementation>> redirectedInterfaces)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void CollectImplementedInterfaces(TypeReference type, HashSet<TypeReference> results)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void RedirectInterfaceMethods(TypeReference interfaceType, Collection<MethodDefinition> redirectedMethods)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool IsRedirectedType(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool NeedsWindowsRuntimePrefix(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsClrImplementationType(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ApplyProjection(TypeDefinition type, Mono.Cecil.TypeDefinitionProjection projection)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.TypeDefinitionProjection RemoveProjection(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Project(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Mono.Cecil.TypeReferenceTreatment GetSpecialTypeReferenceTreatment(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool IsAttribute(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool IsEnum(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ApplyProjection(TypeReference type, Mono.Cecil.TypeReferenceProjection projection)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.TypeReferenceProjection RemoveProjection(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Project(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Mono.Cecil.MethodDefinitionTreatment GetMethodDefinitionTreatmentFromCustomAttributes(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ApplyProjection(MethodDefinition method, Mono.Cecil.MethodDefinitionProjection projection)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.MethodDefinitionProjection RemoveProjection(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Project(FieldDefinition field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ApplyProjection(FieldDefinition field, Mono.Cecil.FieldDefinitionProjection projection)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.FieldDefinitionProjection RemoveProjection(FieldDefinition field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool ImplementsRedirectedInterface(MemberReference member)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddVirtualReferences(Collection<AssemblyNameReference> references)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemoveVirtualReferences(Collection<AssemblyNameReference> references)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static AssemblyNameReference[] GetAssemblyReferences(AssemblyNameReference corlib)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static AssemblyNameReference GetCoreLibrary(Collection<AssemblyNameReference> references)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private AssemblyNameReference GetAssemblyReference(string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Project(ICustomAttributeProvider owner, CustomAttribute attribute)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool IsWindowsAttributeUsageAttribute(ICustomAttributeProvider owner, CustomAttribute attribute)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool HasAttribute(TypeDefinition type, string @namespace, string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ApplyProjection(CustomAttribute attribute, Mono.Cecil.CustomAttributeValueProjection projection)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Mono.Cecil.CustomAttributeValueProjection RemoveProjection(CustomAttribute attribute)
	{
		throw new Exception("禁");
	}
}
