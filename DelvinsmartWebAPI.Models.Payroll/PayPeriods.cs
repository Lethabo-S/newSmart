using System;

namespace DelvinsmartWebAPI.Models.Payroll;

public class PayPeriods
{
	public int YearNo { get; set; }

	public int PeriodNo { get; set; }

	public DateTime? PeriodStartDate { get; set; }

	public DateTime? PeriodEndDate { get; set; }

	public string PeriodDescription { get; set; }
}
