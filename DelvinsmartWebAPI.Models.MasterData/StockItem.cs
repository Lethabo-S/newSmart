namespace DelvinsmartWebAPI.Models.MasterData;

public class StockItem
{
	public string StoreCode { get; set; }

	public string StockCode { get; set; }

	public string Description { get; set; }

	public string Unit { get; set; }

	public decimal Quantity { get; set; }

	public decimal CostRate { get; set; }

	public string MarkupMethod { get; set; }

	public decimal MarkupValue { get; set; }

	public decimal SellRate { get; set; }

	public decimal HireRate { get; set; }

	public string StockBin { get; set; }

	public decimal MinimumBalance { get; set; }

	public decimal MaximumBalance { get; set; }

	public decimal Weight { get; set; }

	public string WeightUnit { get; set; }

	public string DeliveryUnit { get; set; }

	public decimal DeliveryConversion { get; set; }

	public string BuyingUnit { get; set; }

	public decimal BuyingConversion { get; set; }

	public decimal BuyingCost { get; set; }

	public string SupplierProductCode { get; set; }

	public string DefaultContractLedgerCode { get; set; }

	public string DefaultActivity { get; set; }

	public string DefaultStockHireLedgerCode { get; set; }

	public int Status { get; set; }
}
