namespace DelvinsmartWebAPI.Models.Ledger;

public class PeriodTrialBalanceInterfaceCode
{
	public string InterfaceCode { get; set; }

	public decimal BroughtForward { get; set; }

	public decimal Debit { get; set; }

	public decimal Credit { get; set; }

	public decimal Period { get; set; }

	public decimal Closing { get; set; }
}
