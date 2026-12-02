namespace DelvinsmartWebAPI.Models.Procurement;

public class OrderLines
{
	public long LineNumber { get; set; }

	public string ItemDesc { get; set; }

	public string Uom { get; set; }

	public decimal Qty { get; set; }

	public decimal Rate { get; set; }

	public decimal VatPerc { get; set; }

	public decimal Discount { get; set; }

	public decimal VatAmount { get; set; }

	public string Terms { get; set; }

	public string WHTCode { get; set; }

	public decimal WHTRate { get; set; }

	public decimal WHTAmount { get; set; }

	public string Allocation { get; set; }

	public string ContractNumber { get; set; }

	public string DivisionCode { get; set; }

	public string DivisionName { get; set; }

	public bool DivIsWorkshop { get; set; }

	public string PlantNumber { get; set; }

	public string PlantName { get; set; }

	public string StockStore { get; set; }

	public string StockCode { get; set; }

	public string StockBin { get; set; }

	public string CatalogCode { get; set; }

	public string CatalogPartNo { get; set; }

	public string BuyerPartNumber { get; set; }

	public string PartNumber { get; set; }

	public string PartNumberExt { get; set; }

	public string ActNumber { get; set; }

	public string ActName { get; set; }

	public string LedgerCode { get; set; }

	public string LedgerName { get; set; }

	public string ResourceCode { get; set; }

	public string Instructions { get; set; }
}
