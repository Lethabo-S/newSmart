namespace DelvinsmartWebAPI.Models.Procurement;

public class RequisitionLine
{
	public string LedgerCode { get; set; }

	public string ContractCode { get; set; }

	public string ActivityCode { get; set; }

	public string DivisionCode { get; set; }

	public string PlantCode { get; set; }

	public string StockStore { get; set; }

	public string StockCode { get; set; }

	public decimal Quantity { get; set; }

	public decimal Rate { get; set; }

	public decimal DiscountPercentage { get; set; }

	public string ItemDescription { get; set; }

	public string Unit { get; set; }

	public string VatType { get; set; }

	public string Terms { get; set; }

	public string Instructions { get; set; }

	public int? CatalogItemId { get; set; }

	public int DeliveryId { get; set; }

	public string ResourceCode { get; set; }

	public string SupplierCode { get; set; }
}
