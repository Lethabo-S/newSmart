using System;

namespace DelvinsmartWebAPI.Models.Payroll;

public class EmployeeTermination
{
	public string EmployeeNumber { get; set; }

	public string TerminationCode { get; set; }

	public DateTime TerminationDate { get; set; }

	public string TerminationNote { get; set; }
}
