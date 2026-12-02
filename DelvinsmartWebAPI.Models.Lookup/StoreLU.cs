namespace DelvinsmartWebAPI.Models.Lookup;

public class StoreLU
{
	public string StoreCode { get; set; }

	public string StoreName { get; set; }

	public string StoreDefContractLC { get; set; }

	public string StockControlLC { get; set; }

	public bool IsYardStore { get; set; }

	public int StoreStatus { get; set; }
}
