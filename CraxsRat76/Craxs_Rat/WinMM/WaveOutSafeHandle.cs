using System;
using Microsoft.Win32.SafeHandles;

namespace WinMM;

internal sealed class WaveOutSafeHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	public WaveOutSafeHandle()
		: base(ownsHandle: true)
	{
	}

	public WaveOutSafeHandle(IntPtr tempHandle)
		: base(ownsHandle: true)
	{
		handle = tempHandle;
	}

	protected override bool ReleaseHandle()
	{
		if (!base.IsClosed)
		{
			NativeMethods.MMSYSERROR mMSYSERROR = NativeMethods.waveOutClose(this);
			return mMSYSERROR == NativeMethods.MMSYSERROR.MMSYSERR_NOERROR;
		}
		return true;
	}
}
