namespace Microsoft.Cci.Pdb;

internal interface IUsedNamespace
{
	Microsoft.Cci.Pdb.IName Alias { get; }

	Microsoft.Cci.Pdb.IName NamespaceName { get; }
}
