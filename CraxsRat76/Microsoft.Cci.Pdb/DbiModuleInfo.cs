using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class DbiModuleInfo
{
	internal int opened;

	internal ushort flags;

	internal short stream;

	internal int cbSyms;

	internal int cbOldLines;

	internal int cbLines;

	internal short files;

	internal short pad1;

	internal uint offsets;

	internal int niSource;

	internal int niCompiler;

	internal string moduleName;

	internal string objectName;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal DbiModuleInfo(Microsoft.Cci.Pdb.BitAccess bits, bool readStrings)
	{
		throw new Exception("禁");
	}

	static DbiModuleInfo()
	{
		NETShieldRT.Execute();
	}
}
