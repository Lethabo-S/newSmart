using System;

namespace DelvinsmartWebAPI.Models.Lookup;

public class PeriodLU
{
	public int Year { get; set; }

	public int Period { get; set; }

	public string Description { get; set; }

	public bool IsYearEnd { get; set; }

	public DateTime PeriodEndDate { get; set; }

	public int Status { get; set; }
}
