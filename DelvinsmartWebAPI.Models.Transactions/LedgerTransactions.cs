using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Transactions;

public class LedgerTransactions
{
	public List<LedgerTransaction> ledgerTransactions { get; set; }

	public long TotalCount { get; set; }

	public long SkipRows { get; set; }
}
