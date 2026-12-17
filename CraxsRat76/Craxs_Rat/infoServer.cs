using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Craxs_Rat.sockets;
using Microsoft.VisualBasic.CompilerServices;

namespace Craxs_Rat;

[StandardModule]
internal sealed class infoServer
{
	public static string PORTS;

	public static int KeySize;

	public static int Microseconds;

	public static List<Client> WorkerRemove;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static infoServer()
	{
		/*calli with instance method signature not supportd*/;
	}
}
