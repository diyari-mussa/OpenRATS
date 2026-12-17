using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using Mono.Cecil.PE;
using Mono.Collections.Generic;

namespace Mono.Cecil;

public sealed class ModuleDefinition : ModuleReference, IDisposable, ICustomAttributeProvider, IMetadataTokenProvider, Mono.Cecil.Cil.ICustomDebugInformationProvider
{
	internal Mono.Cecil.PE.Image Image;

	internal Mono.Cecil.MetadataSystem MetadataSystem;

	internal ReadingMode ReadingMode;

	internal ISymbolReaderProvider SymbolReaderProvider;

	internal ISymbolReader symbol_reader;

	internal Mono.Disposable<IAssemblyResolver> assembly_resolver;

	internal IMetadataResolver metadata_resolver;

	internal TypeSystem type_system;

	internal readonly Mono.Cecil.MetadataReader reader;

	private readonly string file_name;

	internal string runtime_version;

	internal ModuleKind kind;

	private Mono.Cecil.WindowsRuntimeProjections projections;

	private MetadataKind metadata_kind;

	private TargetRuntime runtime;

	private TargetArchitecture architecture;

	private ModuleAttributes attributes;

	private ModuleCharacteristics characteristics;

	private Guid mvid;

	internal ushort linker_version;

	internal ushort subsystem_major;

	internal ushort subsystem_minor;

	internal uint timestamp;

	internal AssemblyDefinition assembly;

	private MethodDefinition entry_point;

	private bool entry_point_set;

	internal IReflectionImporter reflection_importer;

	internal IMetadataImporter metadata_importer;

	private Collection<CustomAttribute> custom_attributes;

	private Collection<AssemblyNameReference> references;

	private Collection<ModuleReference> modules;

	private Collection<Resource> resources;

	private Collection<ExportedType> exported_types;

	private Mono.Cecil.TypeDefinitionCollection types;

	internal Collection<CustomDebugInformation> custom_infos;

	internal Mono.Cecil.MetadataBuilder metadata_builder;

	private readonly object module_lock;

	public bool IsMain
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public ModuleKind Kind
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	public MetadataKind MetadataKind
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	internal Mono.Cecil.WindowsRuntimeProjections Projections
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TargetRuntime Runtime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	public string RuntimeVersion
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	public TargetArchitecture Architecture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	public ModuleAttributes Attributes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	public ModuleCharacteristics Characteristics
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	[Obsolete("Use FileName")]
	public string FullyQualifiedName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public string FileName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Guid Mvid
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	internal bool HasImage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public bool HasSymbols
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public ISymbolReader SymbolReader
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public override MetadataScopeType MetadataScopeType => MetadataScopeType.ModuleDefinition;

	public AssemblyDefinition Assembly
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	internal IReflectionImporter ReflectionImporter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	internal IMetadataImporter MetadataImporter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public IAssemblyResolver AssemblyResolver
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public IMetadataResolver MetadataResolver
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeSystem TypeSystem
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public bool HasAssemblyReferences
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Collection<AssemblyNameReference> AssemblyReferences
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public bool HasModuleReferences
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Collection<ModuleReference> ModuleReferences
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public bool HasResources
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Collection<Resource> Resources
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public bool HasCustomAttributes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Collection<CustomAttribute> CustomAttributes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public bool HasTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Collection<TypeDefinition> Types
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public bool HasExportedTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Collection<ExportedType> ExportedTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public MethodDefinition EntryPoint
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("禁");
		}
	}

	public bool HasCustomDebugInformations
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public Collection<CustomDebugInformation> CustomDebugInformations
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	internal object SyncRoot
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public bool HasDebugHeader
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal ModuleDefinition()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal ModuleDefinition(Mono.Cecil.PE.Image image)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Dispose()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HasTypeReference(string fullName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HasTypeReference(string scope, string fullName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetTypeReference(string fullName, out TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetTypeReference(string scope, string fullName, out TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference GetTypeReference(string scope, string fullname)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<TypeReference> GetTypeReferences()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<MemberReference> GetMemberReferences()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<CustomAttribute> GetCustomAttributes()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference GetType(string fullName, bool runtimeName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeDefinition GetType(string fullName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeDefinition GetType(string @namespace, string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<TypeDefinition> GetTypes()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static IEnumerable<TypeDefinition> GetTypes(Collection<TypeDefinition> types)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeDefinition GetNestedType(string fullname)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal FieldDefinition Resolve(FieldReference field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal MethodDefinition Resolve(MethodReference method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal TypeDefinition Resolve(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void CheckContext(IGenericParameterProvider context, ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("Use ImportReference", false)]
	public TypeReference Import(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference ImportReference(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("Use ImportReference", false)]
	public TypeReference Import(Type type, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference ImportReference(Type type, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("Use ImportReference", false)]
	public FieldReference Import(FieldInfo field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("Use ImportReference", false)]
	public FieldReference Import(FieldInfo field, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FieldReference ImportReference(FieldInfo field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FieldReference ImportReference(FieldInfo field, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("Use ImportReference", false)]
	public MethodReference Import(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("Use ImportReference", false)]
	public MethodReference Import(MethodBase method, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodReference ImportReference(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodReference ImportReference(MethodBase method, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("Use ImportReference", false)]
	public TypeReference Import(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("Use ImportReference", false)]
	public TypeReference Import(TypeReference type, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference ImportReference(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference ImportReference(TypeReference type, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("Use ImportReference", false)]
	public FieldReference Import(FieldReference field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("Use ImportReference", false)]
	public FieldReference Import(FieldReference field, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FieldReference ImportReference(FieldReference field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FieldReference ImportReference(FieldReference field, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("Use ImportReference", false)]
	public MethodReference Import(MethodReference method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("Use ImportReference", false)]
	public MethodReference Import(MethodReference method, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodReference ImportReference(MethodReference method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodReference ImportReference(MethodReference method, IGenericParameterProvider context)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IMetadataTokenProvider LookupToken(int token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IMetadataTokenProvider LookupToken(MetadataToken token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ImmediateRead()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void Read<TItem>(TItem item, Action<TItem, Mono.Cecil.MetadataReader> read)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal TRet Read<TItem, TRet>(TItem item, Func<TItem, Mono.Cecil.MetadataReader, TRet> read)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal TRet Read<TItem, TRet>(ref TRet variable, TItem item, Func<TItem, Mono.Cecil.MetadataReader, TRet> read) where TRet : class
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ImageDebugHeader GetDebugHeader()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ModuleDefinition CreateModule(string name, ModuleKind kind)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ModuleDefinition CreateModule(string name, ModuleParameters parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static AssemblyNameDefinition CreateAssemblyName(string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ReadSymbols()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ReadSymbols(ISymbolReader reader)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ReadSymbols(ISymbolReader reader, bool throwIfSymbolsAreNotMaching)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ModuleDefinition ReadModule(string fileName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ModuleDefinition ReadModule(string fileName, ReaderParameters parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Stream GetFileStream(string fileName, FileMode mode, FileAccess access, FileShare share)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ModuleDefinition ReadModule(Stream stream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ModuleDefinition ReadModule(Stream stream, ReaderParameters parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static ModuleDefinition ReadModule(Mono.Disposable<Stream> stream, string fileName, ReaderParameters parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Write(string fileName)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Write(string fileName, WriterParameters parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Write()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Write(WriterParameters parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Write(Stream stream)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Write(Stream stream, WriterParameters parameters)
	{
		throw new Exception("禁");
	}

	static ModuleDefinition()
	{
		NETShieldRT.Execute();
	}
}
