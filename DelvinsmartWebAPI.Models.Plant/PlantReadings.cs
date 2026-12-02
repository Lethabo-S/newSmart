using System;

namespace DelvinsmartWebAPI.Models.Plant;

public class PlantReadings
{
	public string PlantNumber { get; set; }

	public string Unit { get; set; }

	public decimal PltRSMR { get; set; }

	public DateTime DateOfReading { get; set; }

	public string ContractNumber { get; set; }

	public string ActivityNumber { get; set; }

	public decimal? Litres { get; set; }

	public int TransType { get; set; }

	public decimal? Amount { get; set; }
}
