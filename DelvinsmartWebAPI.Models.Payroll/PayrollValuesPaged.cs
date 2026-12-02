using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Payroll;

public class PayrollValuesPaged
{
	public List<PayrollValues> payrollValues { get; set; }

	public long TotalCount { get; set; }

	public long SkipRows { get; set; }
}
