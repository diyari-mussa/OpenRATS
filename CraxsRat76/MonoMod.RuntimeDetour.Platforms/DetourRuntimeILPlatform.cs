using System;
using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace MonoMod.RuntimeDetour.Platforms;

public abstract class DetourRuntimeILPlatform : MonoMod.RuntimeDetour.IDetourRuntimePlatform
{
	private struct _SelftestStruct
	{
		private readonly short Value;

		private readonly byte E1;

		private readonly byte E2;

		private readonly byte E3;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public short _SelftestGetInStruct()
		{
			throw new Exception("禁");
		}

		static _SelftestStruct()
		{
			NETShieldRT.Execute();
		}
	}

	protected class PrivateMethodPin
	{
		public MethodPinInfo Pin;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public PrivateMethodPin()
		{
			throw new Exception("禁");
		}

		static PrivateMethodPin()
		{
			NETShieldRT.Execute();
		}
	}

	public struct MethodPinInfo
	{
		public int Count;

		public MethodBase Method;

		public RuntimeMethodHandle Handle;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public override string ToString()
		{
			throw new Exception("禁");
		}

		static MethodPinInfo()
		{
			NETShieldRT.Execute();
		}
	}

	protected enum GlueThiscallStructRetPtrOrder
	{
		Original,
		ThisRetArgs,
		RetThisArgs
	}

	protected GlueThiscallStructRetPtrOrder GlueThiscallStructRetPtr;

	protected GlueThiscallStructRetPtrOrder GlueThiscallInStructRetPtr;

	protected ConcurrentDictionary<MethodBase, PrivateMethodPin> PinnedMethods;

	protected ConcurrentDictionary<RuntimeMethodHandle, PrivateMethodPin> PinnedHandles;

	private IntPtr ReferenceNonDynamicPoolPtr;

	private IntPtr ReferenceDynamicPoolPtr;

	protected static readonly uint _MemAllocScratchDummySafeSize = 16u;

	protected static readonly MethodInfo _MemAllocScratchDummy = typeof(DetourRuntimeILPlatform).GetMethod("MemAllocScratchDummy", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

	public abstract bool OnMethodCompiledWillBeCalled { get; }

	public abstract event OnMethodCompiledEvent OnMethodCompiled;

	protected abstract RuntimeMethodHandle GetMethodHandle(MethodBase method);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DetourRuntimeILPlatform()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void _HookSelftest(MethodInfo from, MethodInfo to)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private IntPtr _SelftestGetRefPtr()
	{
		throw new Exception("禁");
	}

	private static IntPtr _SelftestGetRefPtrHook(IntPtr self)
	{
		return self;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private _SelftestStruct _SelftestGetStruct(IntPtr x, IntPtr y, IntPtr thisPtr)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void _SelftestGetStructHook(IntPtr a, IntPtr b, IntPtr c, IntPtr d, IntPtr e)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static short _SelftestGetInStructHook(IntPtr a)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual IntPtr GetFunctionPointer(MethodBase method, RuntimeMethodHandle handle)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void PrepareMethod(MethodBase method, RuntimeMethodHandle handle)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void PrepareMethod(MethodBase method, RuntimeMethodHandle handle, RuntimeTypeHandle[] instantiation)
	{
		throw new Exception("禁");
	}

	protected virtual void DisableInlining(MethodBase method, RuntimeMethodHandle handle)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual MethodBase GetIdentifiable(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual MethodPinInfo GetPin(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual MethodPinInfo GetPin(RuntimeMethodHandle handle)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual MethodPinInfo[] GetPins()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual IntPtr GetNativeStart(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Pin(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Unpin(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodInfo CreateCopy(MethodBase method)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryCreateCopy(MethodBase method, out MethodInfo dm)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MethodBase GetDetourTarget(MethodBase from, MethodBase to)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public uint TryMemAllocScratchCloseTo(IntPtr target, out IntPtr ptr, int size)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int MemAllocScratchDummy(int a, int b)
	{
		throw new Exception("禁");
	}
}
