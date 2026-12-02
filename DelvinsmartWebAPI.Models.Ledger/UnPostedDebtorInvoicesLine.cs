namespace DelvinsmartWebAPI.Models.Ledger;

public class UnPostedDebtorInvoicesLine
{
	public int InvHeadID { get; set; }

	public int InvLineID { get; set; }

	public int TBorgID { get; set; }

	public int InvLineOrder { get; set; }

	public string InvLType { get; set; }

	public string InvDesc { get; set; }

	public decimal InvQuantity { get; set; }

	public string InvUnit { get; set; }

	public decimal InvRate { get; set; }

	public string VATType { get; set; }

	public decimal InvVatAmnt { get; set; }

	public decimal InvMarkUpPerc { get; set; }

	public decimal InvMarkUpValue { get; set; }

	public decimal InvMarkUpVAT { get; set; }

	public int WHTID { get; set; }

	public decimal InvWHTAmnt { get; set; }

	public string InvAllocation { get; set; }

	public string InvContract { get; set; }

	public string InvActivity { get; set; }

	public string InvPlantNo { get; set; }

	public int InvDivID { get; set; }

	public string InvStockItem { get; set; }

	public string InvStockStore { get; set; }

	public int InvStockID { get; set; }

	public string InvLedgerCode { get; set; }

	public string CredNo { get; set; }

	public int ClassID { get; set; }

	public string Nature { get; set; }
}
