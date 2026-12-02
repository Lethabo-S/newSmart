using System;
using System.ComponentModel.DataAnnotations;

namespace DelvinsmartWebAPI.Models.MasterData;

public class Plant
{
	[Required]
	public string plantNo { get; set; }

	[Required]
	public string plantName { get; set; }

	public string plantRegNo { get; set; }

	public string plantChassisNo { get; set; }

	public string plantEngineNo { get; set; }

	public DateTime? purchaseDate { get; set; }

	public string purchasePrice { get; set; }

	public string operatorName { get; set; }

	public string plantLocation { get; set; }

	[Required]
	public int divisionId { get; set; }

	[Required]
	public string plantCategoryCode { get; set; }

	public string userField1 { get; set; }

	public string userField2 { get; set; }

	public string userField3 { get; set; }

	public string userField4 { get; set; }

	public string userField5 { get; set; }

	public string userField6 { get; set; }

	public string userField7 { get; set; }

	public string userField8 { get; set; }

	public string userField9 { get; set; }

	public string userField10 { get; set; }

	public string userField11 { get; set; }

	public string userField12 { get; set; }

	public string userField13 { get; set; }

	public string userField14 { get; set; }

	public string userField15 { get; set; }

	public string userField16 { get; set; }

	public string userField17 { get; set; }

	public string userField18 { get; set; }

	public string userField19 { get; set; }

	public string userField20 { get; set; }

	public string userField21 { get; set; }

	public decimal? minConsumption { get; set; }

	public decimal? maxConsumption { get; set; }

	public decimal? fuelCapacity { get; set; }
}
