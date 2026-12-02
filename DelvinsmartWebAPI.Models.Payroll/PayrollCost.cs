namespace DelvinsmartWebAPI.Models.Payroll;

public class PayrollCost
{
	public int EmpId { get; set; }

	public int PayrollId { get; set; }

	public int YearNo { get; set; }

	public int PeriodNo { get; set; }

	public string EmpNumber { get; set; }

	public decimal Cost { get; set; }
}
