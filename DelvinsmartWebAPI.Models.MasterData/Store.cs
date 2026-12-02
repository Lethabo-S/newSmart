namespace DelvinsmartWebAPI.Models.MasterData;

public class Store
{
	public string StoreCode { get; set; }

	public string StoreName { get; set; }

	public string StoreDefContractLC { get; set; }

	public string StockControlLC { get; set; }

	public bool IsYardStore { get; set; }

	public int StoreStatus { get; set; }
}
