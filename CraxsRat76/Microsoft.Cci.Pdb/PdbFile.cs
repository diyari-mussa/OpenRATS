using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

namespace Microsoft.Cci.Pdb;

internal class PdbFile
{
	private static readonly Guid BasicLanguageGuid = new Guid(974311608, -15764, 4560, 180, 66, 0, 160, 36, 74, 29, 210);

	public static readonly Guid SymDocumentType_Text = new Guid(1518771467, 26129, 4563, 189, 42, 0, 0, 248, 8, 73, 189);

	[MethodImpl(MethodImplOptions.NoInlining)]
	private PdbFile()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void LoadInjectedSourceInformation(Microsoft.Cci.Pdb.BitAccess bits, out Guid doctype, out Guid language, out Guid vendor, out Guid checksumAlgo, out byte[] checksum)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Dictionary<string, int> LoadNameIndex(Microsoft.Cci.Pdb.BitAccess bits, out int age, out Guid guid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Microsoft.Cci.Pdb.IntHashTable LoadNameStream(Microsoft.Cci.Pdb.BitAccess bits)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int FindFunction(Microsoft.Cci.Pdb.PdbFunction[] funcs, ushort sec, uint off)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void LoadManagedLines(Microsoft.Cci.Pdb.PdbFunction[] funcs, Microsoft.Cci.Pdb.IntHashTable names, Microsoft.Cci.Pdb.BitAccess bits, Microsoft.Cci.Pdb.MsfDirectory dir, Dictionary<string, int> nameIndex, Microsoft.Cci.Pdb.PdbReader reader, uint limit, Dictionary<string, Microsoft.Cci.Pdb.PdbSource> sourceCache)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void LoadFuncsFromDbiModule(Microsoft.Cci.Pdb.BitAccess bits, Microsoft.Cci.Pdb.DbiModuleInfo info, Microsoft.Cci.Pdb.IntHashTable names, List<Microsoft.Cci.Pdb.PdbFunction> funcList, bool readStrings, Microsoft.Cci.Pdb.MsfDirectory dir, Dictionary<string, int> nameIndex, Microsoft.Cci.Pdb.PdbReader reader, Dictionary<string, Microsoft.Cci.Pdb.PdbSource> sourceCache)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void LoadDbiStream(Microsoft.Cci.Pdb.BitAccess bits, out Microsoft.Cci.Pdb.DbiModuleInfo[] modules, out Microsoft.Cci.Pdb.DbiDbgHdr header, bool readStrings)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static Microsoft.Cci.Pdb.PdbInfo LoadFunctions(Stream read)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void LoadTokenToSourceInfo(Microsoft.Cci.Pdb.BitAccess bits, Microsoft.Cci.Pdb.DbiModuleInfo module, Microsoft.Cci.Pdb.IntHashTable names, Microsoft.Cci.Pdb.MsfDirectory dir, Dictionary<string, int> nameIndex, Microsoft.Cci.Pdb.PdbReader reader, Dictionary<uint, Microsoft.Cci.Pdb.PdbTokenLine> tokenToSourceMapping, Dictionary<string, Microsoft.Cci.Pdb.PdbSource> sourceCache)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Microsoft.Cci.Pdb.IntHashTable ReadSourceFileInfo(Microsoft.Cci.Pdb.BitAccess bits, uint limit, Microsoft.Cci.Pdb.IntHashTable names, Microsoft.Cci.Pdb.MsfDirectory dir, Dictionary<string, int> nameIndex, Microsoft.Cci.Pdb.PdbReader reader, Dictionary<string, Microsoft.Cci.Pdb.PdbSource> sourceCache)
	{
		throw new Exception("禁");
	}
}
