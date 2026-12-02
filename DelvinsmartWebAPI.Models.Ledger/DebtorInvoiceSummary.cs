using System;

namespace DelvinsmartWebAPI.Models.Ledger;

public class DebtorInvoiceSummary
{
	public int OrgID { get; set; }

	public int Year { get; set; }

	public int Period { get; set; }

	public string DebtCode { get; set; }

	public string LedgerCode { get; set; }

	public string OppCode { get; set; }

	public string LastInvNumber { get; set; }

	public DateTime LastInvDate { get; set; }

	public decimal hcTotalExVat { get; set; }

	public decimal hcVat { get; set; }

	public decimal hcTotalInclVat { get; set; }

	public string Currency { get; set; }

	public decimal invTotalExVat { get; set; }

	public decimal invVat { get; set; }

	public decimal invTotalInclVat { get; set; }
}
