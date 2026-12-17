using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using Mono.Cecil.Metadata;
using Mono.Cecil.PE;
using Mono.Collections.Generic;

namespace Mono.Cecil;

internal sealed class MetadataBuilder
{
	private sealed class GenericParameterComparer : IComparer<GenericParameter>
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		public int Compare(GenericParameter a, GenericParameter b)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public GenericParameterComparer()
		{
			throw new Exception("禁");
		}

		static GenericParameterComparer()
		{
			NETShieldRT.Execute();
		}
	}

	internal readonly ModuleDefinition module;

	internal readonly ISymbolWriterProvider symbol_writer_provider;

	internal ISymbolWriter symbol_writer;

	internal readonly Mono.Cecil.PE.TextMap text_map;

	internal readonly string fq_name;

	internal readonly uint timestamp;

	private readonly Dictionary<Mono.Cecil.Metadata.Row<uint, uint, uint>, MetadataToken> type_ref_map;

	private readonly Dictionary<uint, MetadataToken> type_spec_map;

	private readonly Dictionary<Mono.Cecil.Metadata.Row<uint, uint, uint>, MetadataToken> member_ref_map;

	private readonly Dictionary<Mono.Cecil.Metadata.Row<uint, uint>, MetadataToken> method_spec_map;

	private readonly Collection<GenericParameter> generic_parameters;

	internal readonly Mono.Cecil.Cil.CodeWriter code;

	internal readonly Mono.Cecil.Metadata.DataBuffer data;

	internal readonly Mono.Cecil.Metadata.ResourceBuffer resources;

	internal readonly Mono.Cecil.Metadata.StringHeapBuffer string_heap;

	internal readonly Mono.Cecil.Metadata.GuidHeapBuffer guid_heap;

	internal readonly Mono.Cecil.Metadata.UserStringHeapBuffer user_string_heap;

	internal readonly Mono.Cecil.Metadata.BlobHeapBuffer blob_heap;

	internal readonly Mono.Cecil.Metadata.TableHeapBuffer table_heap;

	internal readonly Mono.Cecil.Metadata.PdbHeapBuffer pdb_heap;

	internal MetadataToken entry_point;

	internal uint type_rid;

	internal uint field_rid;

	internal uint method_rid;

	internal uint param_rid;

	internal uint property_rid;

	internal uint event_rid;

	internal uint local_variable_rid;

	internal uint local_constant_rid;

	private readonly Mono.Cecil.TypeRefTable type_ref_table;

	private readonly Mono.Cecil.TypeDefTable type_def_table;

	private readonly Mono.Cecil.FieldTable field_table;

	private readonly Mono.Cecil.MethodTable method_table;

	private readonly Mono.Cecil.ParamTable param_table;

	private readonly Mono.Cecil.InterfaceImplTable iface_impl_table;

	private readonly Mono.Cecil.MemberRefTable member_ref_table;

	private readonly Mono.Cecil.ConstantTable constant_table;

	private readonly Mono.Cecil.CustomAttributeTable custom_attribute_table;

	private readonly Mono.Cecil.DeclSecurityTable declsec_table;

	private readonly Mono.Cecil.StandAloneSigTable standalone_sig_table;

	private readonly Mono.Cecil.EventMapTable event_map_table;

	private readonly Mono.Cecil.EventTable event_table;

	private readonly Mono.Cecil.PropertyMapTable property_map_table;

	private readonly Mono.Cecil.PropertyTable property_table;

	private readonly Mono.Cecil.TypeSpecTable typespec_table;

	private readonly Mono.Cecil.MethodSpecTable method_spec_table;

	internal Mono.Cecil.MetadataBuilder metadata_builder;

	private readonly Mono.Cecil.DocumentTable document_table;

	private readonly Mono.Cecil.MethodDebugInformationTable method_debug_information_table;

	private readonly Mono.Cecil.LocalScopeTable local_scope_table;

	private readonly Mono.Cecil.LocalVariableTable local_variable_table;

	private readonly Mono.Cecil.LocalConstantTable local_constant_table;

	private readonly Mono.Cecil.ImportScopeTable import_scope_table;

	private readonly Mono.Cecil.StateMachineMethodTable state_machine_method_table;

	private readonly Mono.Cecil.CustomDebugInformationTable custom_debug_information_table;

	private readonly Dictionary<Mono.Cecil.Metadata.Row<uint, uint>, MetadataToken> import_scope_map;

	private readonly Dictionary<string, MetadataToken> document_map;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MetadataBuilder(ModuleDefinition module, string fq_name, uint timestamp, ISymbolWriterProvider symbol_writer_provider)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MetadataBuilder(ModuleDefinition module, Mono.Cecil.Cil.PortablePdbWriterProvider writer_provider)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetSymbolWriter(ISymbolWriter writer)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.PE.TextMap CreateTextMap()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TTable GetTable<TTable>(Mono.Cecil.Metadata.Table table) where TTable : Mono.Cecil.MetadataTable, new()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint GetStringIndex(string @string)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint GetGuidIndex(Guid guid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint GetBlobIndex(Mono.Cecil.PE.ByteBuffer blob)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint GetBlobIndex(byte[] blob)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void BuildMetadata()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void BuildModule()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void BuildAssembly()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void BuildModules()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string GetModuleFileName(string name)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddAssemblyReferences()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddModuleReferences()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddResources()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint AddLinkedResource(Mono.Cecil.LinkedResource resource)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint AddEmbeddedResource(Mono.Cecil.EmbeddedResource resource)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddExportedTypes()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MetadataToken GetExportedTypeScope(ExportedType exported_type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void BuildTypes()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AttachTokens()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AttachTypeToken(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AttachNestedTypesToken(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AttachFieldsToken(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AttachMethodsToken(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MetadataToken GetTypeToken(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MetadataToken GetTypeSpecToken(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MetadataToken AddTypeSpecification(TypeReference type, uint row)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MetadataToken GetTypeRefToken(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.Metadata.Row<uint, uint, uint> CreateTypeRefRow(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MetadataToken GetScopeToken(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint MakeCodedRID(IMetadataTokenProvider provider, Mono.Cecil.Metadata.CodedIndex index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint MakeCodedRID(MetadataToken token, Mono.Cecil.Metadata.CodedIndex index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MetadataToken AddTypeReference(TypeReference type, Mono.Cecil.Metadata.Row<uint, uint, uint> row)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddTypes()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddType(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddGenericParameters(IGenericParameterProvider owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddGenericParameters()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddConstraints(GenericParameter generic_parameter, Mono.Cecil.GenericParamConstraintTable table)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddInterfaces(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddLayoutInfo(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddNestedTypes(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddFields(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddField(FieldDefinition field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddFieldRVA(FieldDefinition field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddFieldLayout(FieldDefinition field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddMethods(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddMethod(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddParameters(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddPInvokeInfo(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddOverrides(MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool RequiresParameterRow(ParameterDefinition parameter)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddParameter(ushort sequence, ParameterDefinition parameter, Mono.Cecil.ParamTable table)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddMarshalInfo(Mono.Cecil.IMarshalInfoProvider owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddProperties(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddProperty(PropertyDefinition property)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddOtherSemantic(IMetadataTokenProvider owner, Collection<MethodDefinition> others)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddEvents(TypeDefinition type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddEvent(EventDefinition @event)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddSemantic(MethodSemanticsAttributes semantics, IMetadataTokenProvider provider, MethodDefinition method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddConstant(Mono.Cecil.IConstantProvider owner, TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Mono.Cecil.Metadata.ElementType GetConstantType(TypeReference constant_type, object constant)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Mono.Cecil.Metadata.ElementType GetConstantType(Type type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddCustomAttributes(ICustomAttributeProvider owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddSecurityDeclarations(Mono.Cecil.ISecurityDeclarationProvider owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MetadataToken GetMemberRefToken(MemberReference member)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.Metadata.Row<uint, uint, uint> CreateMemberRefRow(MemberReference member)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MetadataToken AddMemberReference(MemberReference member, Mono.Cecil.Metadata.Row<uint, uint, uint> row)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MetadataToken GetMethodSpecToken(Mono.Cecil.MethodSpecification method_spec)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddMethodSpecification(Mono.Cecil.MethodSpecification method_spec, Mono.Cecil.Metadata.Row<uint, uint> row)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.Metadata.Row<uint, uint> CreateMethodSpecRow(Mono.Cecil.MethodSpecification method_spec)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.SignatureWriter CreateSignatureWriter()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.SignatureWriter GetMethodSpecSignature(Mono.Cecil.MethodSpecification method_spec)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public uint AddStandAloneSignature(uint signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public uint GetLocalVariableBlobIndex(Collection<VariableDefinition> variables)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public uint GetCallSiteBlobIndex(CallSite call_site)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public uint GetConstantTypeBlobIndex(TypeReference constant_type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.SignatureWriter GetVariablesSignature(Collection<VariableDefinition> variables)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.SignatureWriter GetConstantTypeSignature(TypeReference constant_type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.SignatureWriter GetFieldSignature(FieldReference field)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.SignatureWriter GetMethodSignature(IMethodSignature method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.SignatureWriter GetMemberRefSignature(MemberReference member)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.SignatureWriter GetPropertySignature(PropertyDefinition property)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.SignatureWriter GetTypeSpecSignature(TypeReference type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.SignatureWriter GetConstantSignature(Mono.Cecil.Metadata.ElementType type, object value)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.SignatureWriter GetCustomAttributeSignature(CustomAttribute attribute)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.SignatureWriter GetSecurityDeclarationSignature(SecurityDeclaration declaration)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.SignatureWriter GetMarshalInfoSignature(Mono.Cecil.IMarshalInfoProvider owner)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateForeignMemberException(MemberReference member)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MetadataToken LookupToken(IMetadataTokenProvider provider)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddMethodDebugInformation(MethodDebugInformation method_info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddStateMachineMethod(MethodDebugInformation method_info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddLocalScope(MethodDebugInformation method_info, ScopeDebugInformation scope)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddLocalVariables(ScopeDebugInformation scope)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddLocalConstants(ScopeDebugInformation scope)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.SignatureWriter GetConstantSignature(ConstantDebugInformation constant)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddCustomDebugInformations(Mono.Cecil.Cil.ICustomDebugInformationProvider provider)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddStateMachineScopeDebugInformation(Mono.Cecil.Cil.ICustomDebugInformationProvider provider, Mono.Cecil.Cil.StateMachineScopeDebugInformation state_machine_scope)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddAsyncMethodBodyDebugInformation(Mono.Cecil.Cil.ICustomDebugInformationProvider provider, Mono.Cecil.Cil.AsyncMethodBodyDebugInformation async_method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddEmbeddedSourceDebugInformation(Mono.Cecil.Cil.ICustomDebugInformationProvider provider, Mono.Cecil.Cil.EmbeddedSourceDebugInformation embedded_source)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddSourceLinkDebugInformation(Mono.Cecil.Cil.ICustomDebugInformationProvider provider, Mono.Cecil.Cil.SourceLinkDebugInformation source_link)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddCustomDebugInformation(Mono.Cecil.Cil.ICustomDebugInformationProvider provider, CustomDebugInformation custom_info, Mono.Cecil.SignatureWriter signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddCustomDebugInformation(Mono.Cecil.Cil.ICustomDebugInformationProvider provider, CustomDebugInformation custom_info, uint blob_index)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint AddImportScope(ImportDebugInformation import)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddImportTarget(ImportTarget target, Mono.Cecil.SignatureWriter signature)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private uint GetUTF8StringBlobIndex(string s)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MetadataToken GetDocumentToken(Document document)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Mono.Cecil.SignatureWriter GetDocumentNameSignature(Document document)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryGetDocumentNameSeparator(string path, out char separator)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddSequencePoints(MethodDebugInformation info)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ComputeDeterministicMvid()
	{
		throw new Exception("禁");
	}

	static MetadataBuilder()
	{
		NETShieldRT.Execute();
	}
}
