namespace DelvinsmartWebAPI.Models.Lookup;

public class LedgerCodeLU
{
	public string LedgerCode { get; set; }

	public string LedgerName { get; set; }

	public string LedgerAlloc { get; set; }

	public string LedgerCurrency { get; set; }

	public bool LedgerSummary { get; set; }

	public bool LedgerControl { get; set; }

	public int LedgerID { get; set; }

	public int LedgerStatus { get; set; }

	public string ContractControl { get; set; }

	public string ControlName { get; set; }
}
