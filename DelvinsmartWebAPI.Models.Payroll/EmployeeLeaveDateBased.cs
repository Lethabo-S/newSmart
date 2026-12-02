using System;
using System.ComponentModel.DataAnnotations;

namespace DelvinsmartWebAPI.Models.Payroll;

public class EmployeeLeaveDateBased
{
	public int? LeaveId { get; set; }

	[Required]
	public string EmployeeNumber { get; set; }

	[Required]
	public DateTime FromDate { get; set; }

	[Required]
	public DateTime ToDate { get; set; }

	public decimal? Duration { get; set; }

	[Required]
	public string LeaveType { get; set; }

	[Required]
	public string BatchNo { get; set; }

	[Required]
	public bool IsLeaveEncashment { get; set; }

	public string Notes { get; set; }

	[Required]
	public DateTime CalcDate { get; set; }
}
