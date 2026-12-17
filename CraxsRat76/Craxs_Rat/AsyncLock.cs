using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Craxs_Rat;

public class AsyncLock
{
	private class Releaser : IDisposable
	{
		private AsyncLock m_lock;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public Releaser(AsyncLock @lock)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void Dispose()
		{
			throw new Exception("禁");
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in Dispose
			this.Dispose();
		}

		static Releaser()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	private sealed class VB_0024StateMachine_2_LockAsync : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncTaskMethodBuilder<IDisposable> _0024Builder;

		internal AsyncLock _0024VB_0024Me;

		internal TaskAwaiter _0024A0;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public VB_0024StateMachine_2_LockAsync()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		internal void MoveNext()
		{
			throw new Exception("禁");
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerNonUserCode]
		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		static VB_0024StateMachine_2_LockAsync()
		{
			NETShieldRT.Execute();
		}
	}

	private SemaphoreSlim m_semaphore;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AsyncLock()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerStepThrough]
	[AsyncStateMachine(typeof(VB_0024StateMachine_2_LockAsync))]
	public Task<IDisposable> LockAsync()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Release()
	{
		throw new Exception("禁");
	}

	static AsyncLock()
	{
		NETShieldRT.Execute();
	}
}
