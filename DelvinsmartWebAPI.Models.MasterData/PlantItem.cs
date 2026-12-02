using System;

namespace DelvinsmartWebAPI.Models.MasterData;

public class PlantItem
{
	public string PlantCode { get; set; }

	public string PlantName { get; set; }

	public string PlantRegNumber { get; set; }

	public int PlantStatus { get; set; }

	public string CategoryCode { get; set; }

	public string CategoryName { get; set; }

	public string ChassisNumber { get; set; }

	public string EngineNumber { get; set; }

	public DateTime? DatePurchased { get; set; }

	public string PurchasePrice { get; set; }

	public string OperatorName { get; set; }

	public string Location { get; set; }

	public DateTime? Petransferdate { get; set; }

	public decimal MinFuelConsumption { get; set; }

	public decimal MaxFuelConsumption { get; set; }

	public decimal FuelCapacity { get; set; }

	public string StockStore { get; set; }

	public string Rate1Desc { get; set; }

	public string Rate1 { get; set; }

	public string Rate1Unit { get; set; }

	public string Rate2Desc { get; set; }

	public string Rate2 { get; set; }

	public string Rate2Unit { get; set; }

	public string Rate3Desc { get; set; }

	public string Rate3 { get; set; }

	public string Rate3Unit { get; set; }

	public string Rate4Desc { get; set; }

	public string Rate4 { get; set; }

	public string Rate4Unit { get; set; }

	public string Rate5Desc { get; set; }

	public string Rate5 { get; set; }

	public string Rate5Unit { get; set; }
}
