namespace DelvinsmartWebAPI.Models.Payroll;

public class PayrollValues
{
	public int EmpId { get; set; }

	public int PayrollId { get; set; }

	public int YearNo { get; set; }

	public int PeriodNo { get; set; }

	public string EmpNumber { get; set; }

	public string EDSNumber { get; set; }

	public string EDSCode { get; set; }

	public string EDSDescription { get; set; }

	public decimal PayValue { get; set; }
}
