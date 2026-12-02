namespace DelvinsmartWebAPI.Models.Ledger;

public class DebtorsInvoiceLine
{
	public string LedgerCode { get; set; }

	public string ContractCode { get; set; }

	public string ActivityCode { get; set; }

	public string DivisionCode { get; set; }

	public string PlantCode { get; set; }

	public string CDS { get; set; }

	public string StockCode { get; set; }

	public string StoreCode { get; set; }

	public decimal? Quantity { get; set; }

	public decimal? Rate { get; set; }

	public decimal MarkupPercentage { get; set; }

	public string Description { get; set; }

	public string Unit { get; set; }

	public string VatType { get; set; }

	public int WhtId { get; set; }
}
