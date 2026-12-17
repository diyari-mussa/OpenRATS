using System;
using System.Runtime.CompilerServices;
using Mono.Cecil.Metadata;

namespace Mono.Cecil;

public abstract class TypeSystem
{
	private sealed class CoreTypeSystem : TypeSystem
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		public CoreTypeSystem(ModuleDefinition module)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal override TypeReference LookupType(string @namespace, string name)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private TypeReference LookupTypeDefinition(string @namespace, string name)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private TypeReference LookupTypeForwarded(string @namespace, string name)
		{
			throw new Exception("禁");
		}

		private static void Initialize(object obj)
		{
		}

		static CoreTypeSystem()
		{
			NETShieldRT.Execute();
		}
	}

	private sealed class CommonTypeSystem : TypeSystem
	{
		private AssemblyNameReference core_library;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public CommonTypeSystem(ModuleDefinition module)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal override TypeReference LookupType(string @namespace, string name)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public AssemblyNameReference GetCoreLibraryReference()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private Version GetCorlibVersion()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private TypeReference CreateTypeReference(string @namespace, string name)
		{
			throw new Exception("禁");
		}

		static CommonTypeSystem()
		{
			NETShieldRT.Execute();
		}
	}

	private readonly ModuleDefinition module;

	private TypeReference type_object;

	private TypeReference type_void;

	private TypeReference type_bool;

	private TypeReference type_char;

	private TypeReference type_sbyte;

	private TypeReference type_byte;

	private TypeReference type_int16;

	private TypeReference type_uint16;

	private TypeReference type_int32;

	private TypeReference type_uint32;

	private TypeReference type_int64;

	private TypeReference type_uint64;

	private TypeReference type_single;

	private TypeReference type_double;

	private TypeReference type_intptr;

	private TypeReference type_uintptr;

	private TypeReference type_string;

	private TypeReference type_typedref;

	[Obsolete("Use CoreLibrary")]
	public IMetadataScope Corlib
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public IMetadataScope CoreLibrary
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference Object
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference Void
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference Boolean
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference Char
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference SByte
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference Byte
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference Int16
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference UInt16
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference Int32
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference UInt32
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference Int64
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference UInt64
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference Single
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference Double
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference IntPtr
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference UIntPtr
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference String
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	public TypeReference TypedReference
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeSystem(ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static TypeSystem CreateTypeSystem(ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	internal abstract TypeReference LookupType(string @namespace, string name);

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference LookupSystemType(ref TypeReference reference, string name, Mono.Cecil.Metadata.ElementType element_type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private TypeReference LookupSystemValueType(ref TypeReference typeRef, string name, Mono.Cecil.Metadata.ElementType element_type)
	{
		throw new Exception("禁");
	}

	static TypeSystem()
	{
		NETShieldRT.Execute();
	}
}
