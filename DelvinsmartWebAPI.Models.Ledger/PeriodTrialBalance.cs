namespace DelvinsmartWebAPI.Models.Ledger;

public class PeriodTrialBalance
{
	public string Allocation { get; set; }

	public string LedgerCode { get; set; }

	public string LedgerName { get; set; }

	public string InterfaceCode { get; set; }

	public decimal BroughtForward { get; set; }

	public decimal Debit { get; set; }

	public decimal Credit { get; set; }

	public decimal Period { get; set; }

	public decimal Closing { get; set; }
}
