namespace DelvinsmartWebAPI.Models.Lookup;

public class StockItemLU
{
	public string StoreCode { get; set; }

	public string StockCode { get; set; }

	public string Description { get; set; }

	public string Unit { get; set; }

	public decimal Quantity { get; set; }

	public decimal CostRate { get; set; }

	public decimal SellRate { get; set; }

	public string LedgerCode { get; set; }

	public decimal HireRate { get; set; }

	public int Status { get; set; }
}
