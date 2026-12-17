using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.IO;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;

namespace Craxs_Rat.My;

[EditorBrowsable(EditorBrowsableState.Never)]
[GeneratedCode("MyTemplate", "11.0.0.0")]
internal class MyApplication : WindowsFormsApplicationBase
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	[STAThread]
	[DebuggerHidden]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static void Main(string[] Args)
	{
		var log = Path.Combine(Path.GetTempPath(), "netshield.err");
		// A few payload tokens cannot resolve in a recompiled image (MethodSpec
		// rows among them). Surface those as log lines instead of a modal dialog
		// that stalls the whole UI thread.
		Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
		Application.ThreadException += delegate (object s, System.Threading.ThreadExceptionEventArgs te)
		{
			File.AppendAllText(log, "UI exception (continuing): " +
				te.Exception.GetType().Name + ": " + te.Exception.Message + "\r\n");
		};
		try
		{
			NETShieldRT.Execute();
			File.AppendAllText(log, "execute done\r\n");
			// Diagnostic probes are opt-in: they call into the interpreter before the UI
			// is built, and re-entering it that early perturbs the global VM state the
			// main window constructor then trips over.
			if (Environment.GetEnvironmentVariable("CRAXS_PROBE") == "1")
			try
			{
				// Dispatch through NETShieldRT rather than the 594D2B27::3A000B78 hook
				// delegate: that field only exists in the shipped craxs.dll, while the
				// reconstructed VM in Craxs_Rat.VM/ exposes the same entry point here.
				Func<object[], RuntimeMethodHandle, object> dispatch = global::NETShieldRT.Dispatch;
				System.Reflection.BindingFlags anyM = System.Reflection.BindingFlags.Public |
					System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static;
				System.Collections.Generic.List<System.Reflection.MethodInfo> probeList =
					new System.Collections.Generic.List<System.Reflection.MethodInfo>();
				System.Collections.Generic.List<object[]> argList =
					new System.Collections.Generic.List<object[]>();
				AddProbe(probeList, argList, typeof(global::BlindaggioCodiceer), "Startup", new object[0], anyM);
				AddProbe(probeList, argList, typeof(global::Craxs_Rat.Codes), "IsValidPackageName",
					new object[] { "com.x.y" }, anyM);
				AddProbe(probeList, argList, typeof(global::Craxs_Rat.GetCountryName), "Lookup",
					new object[] { "8.8.8.8" }, anyM);
				System.Reflection.MethodInfo[] probes = probeList.ToArray();
				object[][] probeArgs = argList.ToArray();
				for (int i = 0; i < probes.Length; i++)
				{
					string label = probes[i].DeclaringType.Name + "." + probes[i].Name;
					try
					{
						object r = dispatch(probeArgs[i], probes[i].MethodHandle);
						File.AppendAllText(log, "probe[" + i + "] " + label + " => " + (r ?? "<null>") + "\r\n");
					}
					catch (Exception pd)
					{
						Exception inner = pd;
						while (inner.InnerException != null) { inner = inner.InnerException; }
						File.AppendAllText(log, "probe[" + i + "] " + label + " FAIL " +
							inner.GetType().Name + ": " + inner.Message + "\r\n" +
							(inner.StackTrace ?? "") + "\r\n");
					}
				}
			}
			catch (Exception px)
			{
				Exception inner = px;
				while (inner.InnerException != null) { inner = inner.InnerException; }
				File.AppendAllText(log, "probe FAIL " + inner.GetType().Name + ": " +
					inner.Message + "\r\n" + inner.StackTrace + "\r\n");
			}
			try
			{
				File.AppendAllText(log, "lookup=" + global::Craxs_Rat.GetCountryName.Lookup("8.8.8.8") + "\r\n");
			}
			catch (Exception e2) { File.AppendAllText(log, "lookup FAIL " + e2.GetType().Name + ": " + e2.Message + "\r\n"); }
			try
			{
				File.AppendAllText(log, "port ok=" + global::Craxs_Rat.Codes.IsValidPackageName("com.x.y") + "\r\n");
			}
			catch (Exception e3) { File.AppendAllText(log, "port FAIL " + e3.GetType().Name + ": " + e3.Message + "\r\n"); }
			var main = new global::Craxs_Rat.CraxsRatMain();
			File.AppendAllText(log, "form constructed\r\n");
			Application.Run(main);
			File.AppendAllText(log, "run returned\r\n");
		}
		catch (Exception ex) { File.AppendAllText(log, "MAIN: " + ex + "\r\n"); }
	}

	private static void AddProbe(System.Collections.Generic.List<System.Reflection.MethodInfo> methods,
		System.Collections.Generic.List<object[]> args, Type owner, string name, object[] callArgs,
		System.Reflection.BindingFlags flags)
	{
		System.Reflection.MethodInfo m = owner.GetMethod(name, flags);
		if (m == null)
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "netshield.err"),
				"probe: no method " + owner.Name + "." + name + "\r\n");
			return;
		}
		methods.Add(m);
		args.Add(callArgs);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string ExceptionToString(Exception ex)	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void MyApplication_Startup(object sender, StartupEventArgs e)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void MyApplication_UnhandledException(object sender, Microsoft.VisualBasic.ApplicationServices.UnhandledExceptionEventArgs e)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerStepThrough]
	public MyApplication()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerStepThrough]
	protected override void OnCreateMainForm()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerStepThrough]
	protected override bool OnInitialize(ReadOnlyCollection<string> commandLineArgs)
	{
		throw new Exception("禁");
	}

	static MyApplication()
	{
		NETShieldRT.Execute();
	}
}
