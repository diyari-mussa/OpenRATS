using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using Mono.Cecil.Cil;
using Mono.Cecil.Metadata;
using Mono.Collections.Generic;

namespace Mono.Cecil;

internal static class Mixin
{
	public enum Argument
	{
		name,
		fileName,
		fullName,
		stream,
		type,
		method,
		field,
		parameters,
		module,
		modifierType,
		eventType,
		fieldType,
		declaringType,
		returnType,
		propertyType,
		interfaceType,
		constraintType
	}

	public static Version ZeroVersion = new Version(0, 0, 0, 0);

	public const int NotResolvedMarker = -2;

	public const int NoDataMarker = -1;

	internal static object NoValue = new object();

	internal static object NotResolved = new object();

	public const string mscorlib = "mscorlib";

	public const string system_runtime = "System.Runtime";

	public const string system_private_corelib = "System.Private.CoreLib";

	public const string netstandard = "netstandard";

	public const int TableCount = 58;

	public const int CodedIndexCount = 14;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsNullOrEmpty<T>(this T[] self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsNullOrEmpty<T>(this Collection<T> self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static T[] Resize<T>(this T[] self, int length)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static T[] Add<T>(this T[] self, T item)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Version CheckVersion(Version version)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool TryGetUniqueDocument(this MethodDebugInformation info, out Document document)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ResolveConstant(this Mono.Cecil.IConstantProvider self, ref object constant, ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool GetHasCustomAttributes(this ICustomAttributeProvider self, ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Collection<CustomAttribute> GetCustomAttributes(this ICustomAttributeProvider self, ref Collection<CustomAttribute> variable, ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool ContainsGenericParameter(this Mono.Cecil.IGenericInstance self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void GenericInstanceFullName(this Mono.Cecil.IGenericInstance self, StringBuilder builder)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool GetHasGenericParameters(this IGenericParameterProvider self, ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Collection<GenericParameter> GetGenericParameters(this IGenericParameterProvider self, ref Collection<GenericParameter> collection, ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool GetHasMarshalInfo(this Mono.Cecil.IMarshalInfoProvider self, ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MarshalInfo GetMarshalInfo(this Mono.Cecil.IMarshalInfoProvider self, ref MarshalInfo variable, ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool GetAttributes(this uint self, uint attributes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static uint SetAttributes(this uint self, uint attributes, bool value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool GetMaskedAttributes(this uint self, uint mask, uint attributes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static uint SetMaskedAttributes(this uint self, uint mask, uint attributes, bool value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool GetAttributes(this ushort self, ushort attributes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ushort SetAttributes(this ushort self, ushort attributes, bool value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool GetMaskedAttributes(this ushort self, ushort mask, uint attributes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ushort SetMaskedAttributes(this ushort self, ushort mask, uint attributes, bool value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool HasImplicitThis(this IMethodSignature self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void MethodSignatureFullName(this IMethodSignature self, StringBuilder builder)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CheckModule(ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool TryGetAssemblyNameReference(this ModuleDefinition module, AssemblyNameReference name_reference, out AssemblyNameReference assembly_reference)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool Equals(byte[] a, byte[] b)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool Equals<T>(T a, T b) where T : class, IEquatable<T>
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool Equals(AssemblyNameReference a, AssemblyNameReference b)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ParameterDefinition GetParameter(this MethodBody self, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static VariableDefinition GetVariable(this MethodBody self, int index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool GetSemantics(this MethodDefinition self, MethodSemanticsAttributes semantics)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void SetSemantics(this MethodDefinition self, MethodSemanticsAttributes semantics, bool value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsVarArg(this IMethodSignature self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int GetSentinelPosition(this IMethodSignature self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CheckName(object name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CheckName(string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CheckFileName(string fileName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CheckFullName(string fullName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CheckStream(object stream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CheckWriteSeek(Stream stream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CheckReadSeek(Stream stream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CheckType(object type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CheckType(object type, Argument argument)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CheckField(object field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CheckMethod(object method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CheckParameters(object parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static uint GetTimestamp()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool HasImage(this ModuleDefinition self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GetFileName(this Stream self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static TargetRuntime ParseRuntime(this string self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string RuntimeVersionString(this TargetRuntime runtime)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsWindowsMetadata(this ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static byte[] ReadAll(this Stream self)
	{
		throw new Exception("禁");
	}

	public static void Read(object o)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool GetHasSecurityDeclarations(this Mono.Cecil.ISecurityDeclarationProvider self, ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Collection<SecurityDeclaration> GetSecurityDeclarations(this Mono.Cecil.ISecurityDeclarationProvider self, ref Collection<SecurityDeclaration> variable, ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static TypeReference GetEnumUnderlyingType(this TypeDefinition self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static TypeDefinition GetNestedType(this TypeDefinition self, string fullname)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsPrimitive(this Mono.Cecil.Metadata.ElementType self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string TypeFullName(this TypeReference self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsTypeOf(this TypeReference self, string @namespace, string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsTypeSpecification(this TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static TypeDefinition CheckedResolve(this TypeReference self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool TryGetCoreLibraryReference(this ModuleDefinition module, out AssemblyNameReference reference)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsCoreLibrary(this ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void KnownValueType(this TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool IsCoreLibrary(AssemblyNameReference reference)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ImageDebugHeaderEntry GetCodeViewEntry(this ImageDebugHeader header)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ImageDebugHeaderEntry GetDeterministicEntry(this ImageDebugHeader header)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ImageDebugHeader AddDeterministicEntry(this ImageDebugHeader header)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ImageDebugHeaderEntry GetEmbeddedPortablePdbEntry(this ImageDebugHeader header)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static ImageDebugHeaderEntry GetEntry(this ImageDebugHeader header, ImageDebugType type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GetPdbFileName(string assemblyFileName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GetMdbFileName(string assemblyFileName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsPortablePdb(string fileName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsPortablePdb(Stream stream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static uint ReadCompressedUInt32(this byte[] data, ref int position)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MetadataToken GetMetadataToken(this Mono.Cecil.Metadata.CodedIndex self, uint data)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static uint CompressMetadataToken(this Mono.Cecil.Metadata.CodedIndex self, MetadataToken token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int GetSize(this Mono.Cecil.Metadata.CodedIndex self, Func<Mono.Cecil.Metadata.Table, int> counter)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static RSA CreateRSA(this WriterParameters writer_parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryGetKeyContainer(ISerializable key_pair, out byte[] key, out string key_container)
	{
		throw new Exception("禁");
	}
}
