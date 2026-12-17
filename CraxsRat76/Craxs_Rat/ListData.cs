using System;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading;
using Craxs_Rat.sockets;

namespace Craxs_Rat;

public sealed class ListData
{
	public bool wait;

	public ManualResetEvent WaitDataHandler;

	public byte[] bByte;

	public Client ClassClient;

	public object[] SizeData;

	public TcpClient TcpClient;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ListData(Client ParametersClient, byte[] ParametersByte, object[] ParametersObject, TcpClient ParametersTcpClient)
	{
		throw new Exception("禁");
	}

	static ListData()
	{
		NETShieldRT.Execute();
	}
}
