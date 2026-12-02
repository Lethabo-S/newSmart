namespace DelvinsmartWebAPI.Models.Stock;

public class StockRequisitionLine
{
	public string StockCode { get; set; }

	public string LedgerCode { get; set; }

	public string DeliveryNumber { get; set; }

	public string Description { get; set; }

	public decimal RequiredQuantity { get; set; }

	public decimal IssuedQuantity { get; set; }

	public string ContractCode { get; set; }

	public string ActivityCode { get; set; }

	public string PlantCode { get; set; }

	public string DivisionCode { get; set; }

	public decimal PlantSMRReading { get; set; }

	public string PlantSMRUnit { get; set; }
}
