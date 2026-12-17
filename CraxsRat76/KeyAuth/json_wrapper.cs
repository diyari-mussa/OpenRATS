using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Json;

namespace KeyAuth;

public class json_wrapper
{
	private DataContractJsonSerializer serializer;

	private object current_object;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool is_serializable(Type to_check)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public json_wrapper(object obj_to_work_with)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public object string_to_object(string json)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public T string_to_generic<T>(string json)
	{
		throw new Exception("禁");
	}

	static json_wrapper()
	{
		NETShieldRT.Execute();
	}
}
