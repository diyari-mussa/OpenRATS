using System;
using System.Net;
using System.Runtime.CompilerServices;

namespace Craxs_Rat;

public class MyWebClient : WebClient
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public MyWebClient()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override WebRequest GetWebRequest(Uri address)
	{
		throw new Exception("禁");
	}

	static MyWebClient()
	{
		NETShieldRT.Execute();
	}
}
