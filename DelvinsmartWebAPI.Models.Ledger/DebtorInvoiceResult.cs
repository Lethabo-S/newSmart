using System.Collections.Generic;
using DelvinsmartWebAPI.Models.Generic;

namespace DelvinsmartWebAPI.Models.Ledger;

public class DebtorInvoiceResult
{
	public string InvoiceNumber { get; set; }

	public List<InsertErrors> debtorInvoiceErrors { get; set; }
}
