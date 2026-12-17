using System;
using System.Diagnostics;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace Craxs_Rat.Craxs_Rat.Security;

public class Inspector
{
	public static bool SelfDelete;

	public static bool ShowAlert;

	public static string AlertMessage;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Inspector()
	{
		/*calli with instance method signature not supportd*/;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Inspector()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool ValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Parse(Process CurrentProcess)
	{
		throw new Exception("禁");
	}
}
