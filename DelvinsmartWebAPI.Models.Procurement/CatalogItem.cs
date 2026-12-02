namespace DelvinsmartWebAPI.Models.Procurement;

public class CatalogItem
{
	public int CatalogItemId { get; set; }

	public string CatalogCode { get; set; }

	public string CatalogName { get; set; }

	public decimal DefaultPrice { get; set; }

	public string DefaultPriceCurrency { get; set; }

	public string SupplierCode { get; set; }

	public decimal MinimumOrder { get; set; }

	public decimal MaximumOrder { get; set; }

	public decimal LotSize { get; set; }

	public decimal LeadTime { get; set; }

	public string MaterialGroup { get; set; }

	public string ResourceCode { get; set; }

	public bool Obsolete { get; set; }

	public string Unit { get; set; }

	public string LedgerCode { get; set; }

	public decimal Discount { get; set; }

	public string PartNumber { get; set; }

	public string StockCode { get; set; }
}
