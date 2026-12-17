using System;

namespace WinMM;

public sealed class WaveOutMessageReceivedEventArgs : EventArgs
{
	private WaveOutMessage message;

	public WaveOutMessage Message => message;

	public WaveOutMessageReceivedEventArgs(WaveOutMessage message)
	{
		this.message = message;
	}
}
