using System;

namespace DelvinsmartWebAPI.Models.Payroll;

public class Employee
{
	public long EmpId { get; set; }

	public string EmpNumber { get; set; }

	public string EmpName { get; set; }

	public string EmpSurname { get; set; }

	public DateTime? LastChange { get; set; }
}
