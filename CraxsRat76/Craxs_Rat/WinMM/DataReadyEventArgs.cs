using System;

namespace WinMM;

public class DataReadyEventArgs : EventArgs
{
	private byte[] data;

	public byte[] Data => data;

	public DataReadyEventArgs(byte[] data)
	{
		this.data = data;
	}
}
