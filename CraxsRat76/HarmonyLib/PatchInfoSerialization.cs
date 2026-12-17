using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace HarmonyLib;

internal static class PatchInfoSerialization
{
	private class Binder : SerializationBinder
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		public override Type BindToType(string assemblyName, string typeName)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public Binder()
		{
			throw new Exception("禁");
		}

		static Binder()
		{
			NETShieldRT.Execute();
		}
	}

	internal static readonly BinaryFormatter binaryFormatter = new BinaryFormatter
	{
		Binder = new Binder()
	};

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] Serialize(this PatchInfo patchInfo)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static PatchInfo Deserialize(byte[] bytes)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int PriorityComparer(object obj, int index, int priority)
	{
		throw new Exception("禁");
	}
}
