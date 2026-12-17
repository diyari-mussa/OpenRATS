using System;
using Microsoft.Win32.SafeHandles;

namespace WinMM;

internal sealed class WaveInSafeHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	public WaveInSafeHandle()
		: base(ownsHandle: true)
	{
	}

	public WaveInSafeHandle(IntPtr tempHandle)
		: base(ownsHandle: true)
	{
		handle = tempHandle;
	}

	protected override bool ReleaseHandle()
	{
		if (!base.IsClosed)
		{
			NativeMethods.MMSYSERROR mMSYSERROR = NativeMethods.waveInClose(this);
			return mMSYSERROR == NativeMethods.MMSYSERROR.MMSYSERR_NOERROR;
		}
		return true;
	}
}
