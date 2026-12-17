using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mono.Cecil.Cil;
using Mono.Cecil.Metadata;
using Mono.Cecil.PE;
using Mono.Collections.Generic;

namespace Mono.Cecil;

internal sealed class MetadataReader : Mono.Cecil.PE.ByteBuffer
{
	internal readonly Mono.Cecil.PE.Image image;

	internal readonly ModuleDefinition module;

	internal readonly Mono.Cecil.MetadataSystem metadata;

	internal Mono.Cecil.Cil.CodeReader code;

	internal Mono.Cecil.IGenericContext context;

	private readonly Mono.Cecil.MetadataReader metadata_reader;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MetadataReader(ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MetadataReader(Mono.Cecil.PE.Image image, ModuleDefinition module, Mono.Cecil.MetadataReader metadata_reader)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int GetCodedIndexSize(Mono.Cecil.Metadata.CodedIndex index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint ReadByIndexSize(int size)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] ReadBlob()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] ReadBlob(uint signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint ReadBlobIndex()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void GetBlobView(uint signature, out byte[] blob, out int index, out int count)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string ReadString()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint ReadStringIndex()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Guid ReadGuid()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint ReadTableIndex(Mono.Cecil.Metadata.Table table)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MetadataToken ReadMetadataToken(Mono.Cecil.Metadata.CodedIndex index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int MoveTo(Mono.Cecil.Metadata.Table table)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool MoveTo(Mono.Cecil.Metadata.Table table, uint row)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AssemblyNameDefinition ReadAssemblyNameDefinition()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ModuleDefinition Populate(ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeAssemblyReferences()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<AssemblyNameReference> ReadAssemblyReferences()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodDefinition ReadEntryPoint()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<ModuleDefinition> ReadModules()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string GetModuleFileName(string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeModuleReferences()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<ModuleReference> ReadModuleReferences()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HasFileResource()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<Resource> ReadResources()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.Metadata.Row<Mono.Cecil.FileAttributes, string, uint> ReadFileRecord(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public byte[] GetManagedResource(uint offset)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PopulateVersionAndFlags(AssemblyNameReference name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PopulateNameAndCulture(AssemblyNameReference name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Mono.Cecil.TypeDefinitionCollection ReadTypes()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void CompleteTypes()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeTypeDefinitions()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool IsNested(TypeAttributes attributes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HasNestedTypes(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<TypeDefinition> ReadNestedTypes(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeNestedTypes()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddNestedMapping(uint declaring, uint nested)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Collection<TValue> AddMapping<TKey, TValue>(Dictionary<TKey, Collection<TValue>> cache, TKey key, TValue value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeDefinition ReadType(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeDefinition GetNestedTypeDeclaringType(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.Range ReadListRange(uint current_index, Mono.Cecil.Metadata.Table current, Mono.Cecil.Metadata.Table target)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Mono.Cecil.Metadata.Row<short, int> ReadTypeLayout(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeTypeLayouts()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference GetTypeDefOrRef(MetadataToken token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeDefinition GetTypeDefinition(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeDefinition ReadTypeDefinition(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeTypeReferences()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference GetTypeReference(string scope, string full_name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference GetTypeReference(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference ReadTypeReference(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private IMetadataScope GetTypeReferenceScope(MetadataToken scope)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<TypeReference> GetTypeReferences()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference GetTypeSpecification(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.SignatureReader ReadSignature(uint signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HasInterfaces(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Mono.Cecil.InterfaceImplementationCollection ReadInterfaces(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeInterfaces()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddInterfaceMapping(uint type, Mono.Cecil.Metadata.Row<uint, MetadataToken> @interface)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<FieldDefinition> ReadFields(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadField(uint field_rid, Collection<FieldDefinition> fields)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeFields()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference ReadFieldType(uint signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int ReadFieldRVA(FieldDefinition field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] GetFieldInitializeValue(int size, uint rva)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int GetFieldTypeSize(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeFieldRVAs()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int ReadFieldLayout(FieldDefinition field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeFieldLayouts()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HasEvents(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<EventDefinition> ReadEvents(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadEvent(uint event_rid, Collection<EventDefinition> events)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeEvents()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HasProperties(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<PropertyDefinition> ReadProperties(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadProperty(uint property_rid, Collection<PropertyDefinition> properties)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeProperties()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MethodSemanticsAttributes ReadMethodSemantics(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static EventDefinition GetEvent(TypeDefinition type, MetadataToken token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static PropertyDefinition GetProperty(TypeDefinition type, MetadataToken token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TMember GetMember<TMember>(Collection<TMember> members, MetadataToken token) where TMember : IMemberDefinition
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeMethodSemantics()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ReadMethods(PropertyDefinition property)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ReadMethods(EventDefinition @event)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ReadAllSemantics(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadAllSemantics(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<MethodDefinition> ReadMethods(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadPointers<TMember>(Mono.Cecil.Metadata.Table ptr, Mono.Cecil.Metadata.Table table, Mono.Cecil.Range range, Collection<TMember> members, Action<uint, Collection<TMember>> reader) where TMember : IMemberDefinition
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool IsDeleted(IMemberDefinition member)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeMethods()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadMethod(uint method_rid, Collection<MethodDefinition> methods)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadParameters(MethodDefinition method, Mono.Cecil.Range param_range)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadParameterPointers(MethodDefinition method, Mono.Cecil.Range range)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadParameter(uint param_rid, MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadMethodSignature(uint signature, IMethodSignature method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PInvokeInfo ReadPInvokeInfo(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializePInvokes()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HasGenericParameters(IGenericParameterProvider provider)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<GenericParameter> ReadGenericParameters(IGenericParameterProvider provider)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadGenericParametersRange(Mono.Cecil.Range range, IGenericParameterProvider provider, Mono.Cecil.GenericParameterCollection generic_parameters)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeGenericParameters()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Dictionary<MetadataToken, Mono.Cecil.Range[]> InitializeRanges(Mono.Cecil.Metadata.Table table, Func<MetadataToken> get_next)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void AddRange(Dictionary<MetadataToken, Mono.Cecil.Range[]> ranges, MetadataToken owner, Mono.Cecil.Range range)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HasGenericConstraints(GenericParameter generic_parameter)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Mono.Cecil.GenericParameterConstraintCollection ReadGenericConstraints(GenericParameter generic_parameter)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeGenericConstraints()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddGenericConstraintMapping(uint generic_parameter, Mono.Cecil.Metadata.Row<uint, MetadataToken> constraint)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HasOverrides(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<MethodReference> ReadOverrides(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeOverrides()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddOverrideMapping(uint method_rid, MetadataToken @override)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodBody ReadMethodBody(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int ReadCodeSize(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CallSite ReadCallSite(MetadataToken token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Mono.Cecil.Cil.VariableDefinitionCollection ReadVariables(MetadataToken local_var_token, MethodDefinition method = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IMetadataTokenProvider LookupToken(MetadataToken token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FieldDefinition GetFieldDefinition(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FieldDefinition LookupField(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodDefinition GetMethodDefinition(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MethodDefinition LookupMethod(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.MethodSpecification GetMethodSpecification(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.MethodSpecification ReadMethodSpecSignature(uint signature, MethodReference method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MemberReference GetMemberReference(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MemberReference ReadMemberReference(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MemberReference ReadTypeMemberReference(MetadataToken type, string name, uint signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MemberReference ReadMemberReferenceSignature(uint signature, TypeReference declaring_type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MemberReference ReadMethodMemberReference(MetadataToken token, string name, uint signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeMemberReferences()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<MemberReference> GetMemberReferences()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeConstants()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TypeReference ReadConstantSignature(MetadataToken token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public object ReadConstant(Mono.Cecil.IConstantProvider owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private object ReadConstantValue(Mono.Cecil.Metadata.ElementType etype, uint signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string ReadConstantString(uint signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private object ReadConstantPrimitive(Mono.Cecil.Metadata.ElementType type, uint signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void InitializeCustomAttributes()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HasCustomAttributes(ICustomAttributeProvider owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<CustomAttribute> ReadCustomAttributes(ICustomAttributeProvider owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadCustomAttributeRange(Mono.Cecil.Range range, Collection<CustomAttribute> custom_attributes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int RangesSize(Mono.Cecil.Range[] ranges)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<CustomAttribute> GetCustomAttributes()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public byte[] ReadCustomAttributeBlob(uint signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ReadCustomAttributeSignature(CustomAttribute attribute)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeMarshalInfos()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HasMarshalInfo(Mono.Cecil.IMarshalInfoProvider owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MarshalInfo ReadMarshalInfo(Mono.Cecil.IMarshalInfoProvider owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeSecurityDeclarations()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool HasSecurityDeclarations(Mono.Cecil.ISecurityDeclarationProvider owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<SecurityDeclaration> ReadSecurityDeclarations(Mono.Cecil.ISecurityDeclarationProvider owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadSecurityDeclarationRange(Mono.Cecil.Range range, Collection<SecurityDeclaration> security_declarations)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public byte[] ReadSecurityDeclarationBlob(uint signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ReadSecurityDeclarationSignature(SecurityDeclaration declaration)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ReadXmlSecurityDeclaration(uint signature, SecurityDeclaration declaration)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<ExportedType> ReadExportedTypes()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private IMetadataScope GetExportedTypeScope(MetadataToken token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ModuleReference GetModuleReferenceFromFile(MetadataToken token)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeDocuments()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<SequencePoint> ReadSequencePoints(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Document GetDocument(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeLocalScopes()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ScopeDebugInformation ReadScope(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool AddScope(Collection<ScopeDebugInformation> scopes, ScopeDebugInformation scope)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ScopeDebugInformation ReadLocalScope(Mono.Cecil.Metadata.Row<uint, Mono.Cecil.Range, Mono.Cecil.Range, uint, uint, uint> record)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private VariableDebugInformation ReadLocalVariable(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ConstantDebugInformation ReadLocalConstant(uint rid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeImportScopes()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string ReadUTF8StringBlob(uint signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string ReadUnicodeStringBlob(uint signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string ReadStringBlob(uint signature, Encoding encoding)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ImportTarget ReadImportTarget(Mono.Cecil.SignatureReader signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeStateMachineMethods()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodDefinition ReadStateMachineKickoffMethod(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeCustomDebugInformations()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Collection<CustomDebugInformation> GetCustomDebugInformation(Mono.Cecil.Cil.ICustomDebugInformationProvider provider)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public byte[] ReadRawEmbeddedSourceDebugInformation(uint index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Mono.Cecil.Metadata.Row<byte[], bool> ReadEmbeddedSourceDebugInformation(uint index)
	{
		throw new Exception("禁");
	}

	static MetadataReader()
	{
		NETShieldRT.Execute();
	}
}
