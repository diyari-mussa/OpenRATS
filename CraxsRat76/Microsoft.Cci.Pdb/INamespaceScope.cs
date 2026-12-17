using System.Collections.Generic;

namespace Microsoft.Cci.Pdb;

internal interface INamespaceScope
{
	IEnumerable<Microsoft.Cci.Pdb.IUsedNamespace> UsedNamespaces { get; }
}
