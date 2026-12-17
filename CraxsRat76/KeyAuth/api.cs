using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;

namespace KeyAuth;

public class api
{
	[DataContract]
	private class response_structure
	{
		[DataMember]
		public bool success
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public bool newSession
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public string sessionid
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public string contents
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public string response
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public string message
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public string download
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember(IsRequired = false, EmitDefaultValue = false)]
		public user_data_structure info
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember(IsRequired = false, EmitDefaultValue = false)]
		public app_data_structure appinfo
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public List<msg> messages
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public List<users> users
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public response_structure()
		{
			throw new Exception("禁");
		}

		static response_structure()
		{
			NETShieldRT.Execute();
		}
	}

	public class msg
	{
		public string message
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public string author
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public string timestamp
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public msg()
		{
			throw new Exception("禁");
		}

		static msg()
		{
			NETShieldRT.Execute();
		}
	}

	public class users
	{
		public string credential
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public users()
		{
			throw new Exception("禁");
		}

		static users()
		{
			NETShieldRT.Execute();
		}
	}

	[DataContract]
	private class user_data_structure
	{
		[DataMember]
		public string username
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public string ip
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public string hwid
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public string createdate
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public string lastlogin
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public List<Data> subscriptions
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public user_data_structure()
		{
			throw new Exception("禁");
		}

		static user_data_structure()
		{
			NETShieldRT.Execute();
		}
	}

	[DataContract]
	private class app_data_structure
	{
		[DataMember]
		public string numUsers
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public string numOnlineUsers
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public string numKeys
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public string version
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public string customerPanelLink
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[DataMember]
		public string downloadLink
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public app_data_structure()
		{
			throw new Exception("禁");
		}

		static app_data_structure()
		{
			NETShieldRT.Execute();
		}
	}

	public class app_data_class
	{
		public string numUsers
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public string numOnlineUsers
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public string numKeys
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public string version
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public string customerPanelLink
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public string downloadLink
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public app_data_class()
		{
			throw new Exception("禁");
		}

		static app_data_class()
		{
			NETShieldRT.Execute();
		}
	}

	public class user_data_class
	{
		public string username
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public string ip
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public string hwid
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public string createdate
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public string lastlogin
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public List<Data> subscriptions
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public user_data_class()
		{
			throw new Exception("禁");
		}

		static user_data_class()
		{
			NETShieldRT.Execute();
		}
	}

	public class Data
	{
		public string subscription
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public string expiry
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public string timeleft
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public Data()
		{
			throw new Exception("禁");
		}

		static Data()
		{
			NETShieldRT.Execute();
		}
	}

	public class response_class
	{
		public bool success
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		public string message
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				throw new Exception("禁");
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public response_class()
		{
			throw new Exception("禁");
		}

		static response_class()
		{
			NETShieldRT.Execute();
		}
	}

	public string name;

	public string ownerid;

	public string secret;

	public string version;

	public static long responseTime;

	private static string sessionid;

	private static string enckey;

	private bool initialized;

	public app_data_class app_data;

	public user_data_class user_data;

	public response_class response;

	private json_wrapper response_decoder;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public api(string name, string ownerid, string secret, string version)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void init()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CheckInit()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string expirydaysleft(string Type, int subscription)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void register(string username, string pass, string key, string email = "")
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void forgot(string username, string email)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void login(string username, string pass)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void logout()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void web_login()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void button(string button)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void upgrade(string username, string key)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void license(string key)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void check()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void setvar(string var, string data)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string getvar(string var)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ban(string reason = null)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string var(string varid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<users> fetchOnline()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void fetchStats()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<msg> chatget(string channelname)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool chatsend(string msg, string channelname)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool checkblack()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string webhook(string webid, string param, string body = "", string conttype = "")
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public byte[] download(string fileid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void log(string message)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void changeUsername(string username)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string checksum(string filename)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void error(string message)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string req(NameValueCollection post_data)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool assertSSL(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void sigCheck(string resp, string signature, string type)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void load_app_data(app_data_structure data)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void load_user_data(user_data_structure data)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void load_response_struct(response_structure data)
	{
		throw new Exception("禁");
	}

	static api()
	{
		NETShieldRT.Execute();
	}
}
