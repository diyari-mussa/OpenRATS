using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Craxs_Rat.My;

[GeneratedCode("MyTemplate", "11.0.0.0")]
[HideModuleName]
[StandardModule]
internal sealed class MyProject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	[MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
	internal sealed class MyForms
	{
		[ThreadStatic]
		private static Hashtable m_FormBeingCreated;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public AccountManager m_AccountManager;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public AddNumber m_AddNumber;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Apk_studio m_Apk_studio;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Apkinstaller m_Apkinstaller;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Applications m_Applications;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public AppsProperties m_AppsProperties;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Auto_Clicker m_Auto_Clicker;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Build m_Build;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public CallPhone m_CallPhone;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Calls_Records m_Calls_Records;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public CallsManager m_CallsManager;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public CameraManager m_CameraManager;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public ClipboardManager m_ClipboardManager;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Color_Box0 m_Color_Box0;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public comptableform m_comptableform;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public ContactsManager m_ContactsManager;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public CraxsAbout m_CraxsAbout;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public craxscallslog m_craxscallslog;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Craxspopup m_Craxspopup;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public CraxsRatMain m_CraxsRatMain;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public CraxsSettings m_CraxsSettings;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public CraxsStore m_CraxsStore;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Dialog1 m_Dialog1;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Dialog2 m_Dialog2;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public DialogPloice m_DialogPloice;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Download m_Download;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Drooper m_Drooper;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Editor m_Editor;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public EditSocket m_EditSocket;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Faker m_Faker;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public FileManager m_FileManager;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Icons m_Icons;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public information m_information;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public inp m_inp;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Jector m_Jector;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public KeyboardManager m_KeyboardManager;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Keylogger m_Keylogger;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public LanguageSelector m_LanguageSelector;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public LocationManager m_LocationManager;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Microphone m_Microphone;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public nonetform m_nonetform;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public PermissionsManager m_PermissionsManager;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Ports m_Ports;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Report m_Report;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public ScreenLoger m_ScreenLoger;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public ScreenReader m_ScreenReader;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public ScreenReaderV2 m_ScreenReaderV2;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public ScreenShoter m_ScreenShoter;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public SelfRemove m_SelfRemove;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Settings m_Settings;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public ShellTerminal m_ShellTerminal;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public smsMaker m_smsMaker;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public SMSManager m_SMSManager;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public snapsdownloader m_snapsdownloader;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public tipfirewalltracker m_tipfirewalltracker;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Updater m_Updater;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public UpdatesScreen m_UpdatesScreen;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Upload m_Upload;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public WebViewMonitor m_WebViewMonitor;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Win_Users m_Win_Users;

		public AccountManager AccountManager
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public AddNumber AddNumber
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Apk_studio Apk_studio
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Apkinstaller Apkinstaller
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Applications Applications
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public AppsProperties AppsProperties
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Auto_Clicker Auto_Clicker
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Build Build
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public CallPhone CallPhone
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Calls_Records Calls_Records
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public CallsManager CallsManager
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public CameraManager CameraManager
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public ClipboardManager ClipboardManager
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Color_Box0 Color_Box0
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public comptableform comptableform
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public ContactsManager ContactsManager
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public CraxsAbout CraxsAbout
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public craxscallslog craxscallslog
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Craxspopup Craxspopup
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public CraxsRatMain CraxsRatMain
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public CraxsSettings CraxsSettings
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public CraxsStore CraxsStore
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Dialog1 Dialog1
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Dialog2 Dialog2
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public DialogPloice DialogPloice
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Download Download
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Drooper Drooper
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Editor Editor
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public EditSocket EditSocket
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Faker Faker
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public FileManager FileManager
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Icons Icons
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public information information
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public inp inp
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Jector Jector
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public KeyboardManager KeyboardManager
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Keylogger Keylogger
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public LanguageSelector LanguageSelector
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public LocationManager LocationManager
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Microphone Microphone
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public nonetform nonetform
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public PermissionsManager PermissionsManager
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Ports Ports
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Report Report
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public ScreenLoger ScreenLoger
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public ScreenReader ScreenReader
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public ScreenReaderV2 ScreenReaderV2
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public ScreenShoter ScreenShoter
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public SelfRemove SelfRemove
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Settings Settings
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public ShellTerminal ShellTerminal
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public smsMaker smsMaker
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public SMSManager SMSManager
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public snapsdownloader snapsdownloader
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public tipfirewalltracker tipfirewalltracker
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Updater Updater
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public UpdatesScreen UpdatesScreen
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Upload Upload
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public WebViewMonitor WebViewMonitor
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		public Win_Users Win_Users
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			set
			{
				throw new Exception("禁");
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		private static T Create__Instance__<T>(T Instance) where T : Form, new()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		private void Dispose__Instance__<T>(ref T instance) where T : Form
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public MyForms()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object o)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal new Type GetType()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			throw new Exception("禁");
		}

		static MyForms()
		{
			NETShieldRT.Execute();
		}
	}

	[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class MyWebServices
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override bool Equals(object o)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		internal new Type GetType()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override string ToString()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		private static T Create__Instance__<T>(T instance) where T : new()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		private void Dispose__Instance__<T>(ref T instance)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public MyWebServices()
		{
			throw new Exception("禁");
		}

		static MyWebServices()
		{
			NETShieldRT.Execute();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(false)]
	internal sealed class ThreadSafeObjectProvider<T> where T : new()
	{
		[CompilerGenerated]
		[ThreadStatic]
		private static T m_ThreadStaticValue;

		internal T GetInstance
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				throw new Exception("禁");
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public ThreadSafeObjectProvider()
		{
			throw new Exception("禁");
		}

		static ThreadSafeObjectProvider()
		{
			NETShieldRT.Execute();
		}
	}

	private static readonly ThreadSafeObjectProvider<MyComputer> m_ComputerObjectProvider;

	private static readonly ThreadSafeObjectProvider<MyApplication> m_AppObjectProvider;

	private static readonly ThreadSafeObjectProvider<User> m_UserObjectProvider;

	private static ThreadSafeObjectProvider<MyForms> m_MyFormsObjectProvider;

	private static readonly ThreadSafeObjectProvider<MyWebServices> m_MyWebServicesObjectProvider;

	[HelpKeyword("My.Computer")]
	internal static MyComputer Computer
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		get
		{
			throw new Exception("禁");
		}
	}

	[HelpKeyword("My.Application")]
	internal static MyApplication Application
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		get
		{
			throw new Exception("禁");
		}
	}

	[HelpKeyword("My.User")]
	internal static User User
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		get
		{
			throw new Exception("禁");
		}
	}

	[HelpKeyword("My.Forms")]
	internal static MyForms Forms
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		get
		{
			throw new Exception("禁");
		}
	}

	[HelpKeyword("My.WebServices")]
	internal static MyWebServices WebServices
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MyProject()
	{
		/*calli with instance method signature not supportd*/;
	}
}
