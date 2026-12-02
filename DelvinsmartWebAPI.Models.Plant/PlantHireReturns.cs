using System;

namespace DelvinsmartWebAPI.Models.Plant;

public class PlantHireReturns
{
	public string PlantHireNumber { get; set; }

	public string PlantNumber { get; set; }

	public int? Year { get; set; }

	public int? Period { get; set; }

	public string ReferenceNumber { get; set; }

	public string Material { get; set; }

	public decimal? Productivity1 { get; set; }

	public decimal? Productivity2 { get; set; }

	public decimal? Productivity3 { get; set; }

	public DateTime? FromDate { get; set; }

	public DateTime? ToDate { get; set; }

	public decimal Quantity1 { get; set; }

	public decimal Quantity2 { get; set; }

	public decimal Quantity3 { get; set; }

	public decimal Quantity4 { get; set; }

	public decimal Quantity5 { get; set; }

	public string ActivityNumber { get; set; }

	public string VatType { get; set; }

	public DateTime? SmrDate { get; set; }

	public decimal SmrReading { get; set; }

	public bool OverridePenaltyHours { get; set; }

	public decimal? PenaltyHours { get; set; }

	public string AdditionalNotes { get; set; }
}
