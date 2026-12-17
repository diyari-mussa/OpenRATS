using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MonoMod.RuntimeDetour.Platforms;

public class DetourRuntimeNETCore30Platform : DetourRuntimeNETCorePlatform
{
	protected enum CorJitResult
	{
		CORJIT_OK
	}

	protected struct CORINFO_SIG_INST
	{
		public uint classInstCount;

		public unsafe IntPtr* classInst;

		public uint methInstCount;

		public unsafe IntPtr* methInst;
	}

	protected struct CORINFO_SIG_INFO
	{
		public int callConv;

		public IntPtr retTypeClass;

		public IntPtr retTypeSigClass;

		public byte retType;

		public byte flags;

		public ushort numArgs;

		public CORINFO_SIG_INST sigInst;

		public IntPtr args;

		public IntPtr pSig;

		public uint sbSig;

		public IntPtr scope;

		public uint token;
	}

	protected struct CORINFO_METHOD_INFO
	{
		public IntPtr ftn;

		public IntPtr scope;

		public unsafe byte* ILCode;

		public uint ILCodeSize;

		public uint maxStack;

		public uint EHcount;

		public int options;

		public int regionKind;

		public CORINFO_SIG_INFO args;

		public CORINFO_SIG_INFO locals;
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private unsafe delegate CorJitResult d_compileMethod(IntPtr thisPtr, IntPtr corJitInfo, in CORINFO_METHOD_INFO methodInfo, uint flags, out byte* nativeEntry, out uint nativeSizeOfCode);

	protected delegate object d_MethodHandle_GetLoaderAllocator(IntPtr methodHandle);

	protected delegate object d_CreateRuntimeMethodInfoStub(IntPtr methodHandle, object loaderAllocator);

	protected delegate RuntimeMethodHandle d_CreateRuntimeMethodHandle(object runtimeMethodInfo);

	protected delegate Type d_GetDeclaringTypeOfMethodHandle(IntPtr methodHandle);

	protected delegate Type d_GetTypeFromNativeHandle(IntPtr handle);

	public static readonly Guid JitVersionGuid = new Guid("d609bed1-7831-49fc-bd49-b6f054dd4d46");

	private d_compileMethod our_compileMethod;

	private IntPtr real_compileMethodPtr;

	private d_compileMethod real_compileMethod;

	[ThreadStatic]
	private static int hookEntrancy = 0;

	protected d_MethodHandle_GetLoaderAllocator MethodHandle_GetLoaderAllocator;

	protected d_CreateRuntimeMethodInfoStub CreateRuntimeMethodInfoStub;

	protected d_CreateRuntimeMethodHandle CreateRuntimeMethodHandle;

	protected d_GetDeclaringTypeOfMethodHandle GetDeclaringTypeOfMethodHandle;

	protected d_GetTypeFromNativeHandle GetTypeFromNativeHandle;

	private MethodInfo _getTypeFromHandleUnsafeMethod;

	private static FieldInfo _runtimeAssemblyPtrField = Type.GetType("System.Reflection.RuntimeAssembly").GetField("m_assembly", BindingFlags.Instance | BindingFlags.NonPublic);

	public override bool OnMethodCompiledWillBeCalled => true;

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void DisableInlining(MethodBase method, RuntimeMethodHandle handle)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private IntPtr GetCompileMethod(IntPtr jit)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected unsafe virtual CorJitResult InvokeRealCompileMethod(IntPtr thisPtr, IntPtr corJitInfo, in CORINFO_METHOD_INFO methodInfo, uint flags, out byte* nativeEntry, out uint nativeSizeOfCode)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual IntPtr GetCompileMethodHook(IntPtr real)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void InstallJitHooks(IntPtr jit)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static MonoMod.RuntimeDetour.NativeDetourData CreateNativeTrampolineTo(IntPtr target)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static void FreeNativeTrampoline(MonoMod.RuntimeDetour.NativeDetourData data)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected unsafe CorJitResult CompileMethodHook(IntPtr jit, IntPtr corJitInfo, in CORINFO_METHOD_INFO methodInfo, uint flags, out byte* nativeEntry, out uint nativeSizeOfCode)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected RuntimeMethodHandle CreateHandleForHandlePointer(IntPtr handle)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void SetupJitHookHelpers()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private MethodInfo GetOrCreateGetTypeFromHandleUnsafe()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void MakeAssemblySystemAssembly(Assembly assembly)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void HookPermanent(MethodBase from, MethodBase to)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void HookPermanent(IntPtr from, IntPtr to)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DetourRuntimeNETCore30Platform()
	{
		throw new Exception("禁");
	}
}
