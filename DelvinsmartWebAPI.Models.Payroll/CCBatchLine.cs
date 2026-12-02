namespace DelvinsmartWebAPI.Models.Payroll;

public class CCBatchLine
{
	public string EmpNumber { get; set; }

	public string LedgerCode { get; set; }

	public string ContractCode { get; set; }

	public string ActivityCode { get; set; }

	public string DivisionCode { get; set; }

	public string PlantCode { get; set; }

	public int WeekNumber { get; set; }

	public int DayNumber { get; set; }

	public string UseRate { get; set; }

	public decimal NT { get; set; }

	public decimal OT1 { get; set; }

	public decimal OT2 { get; set; }

	public decimal OT3 { get; set; }

	public decimal OT4 { get; set; }

	public decimal OT5 { get; set; }

	public decimal Shifts { get; set; }

	public decimal Stamps { get; set; }

	public string GangCode { get; set; }

	public int? JobTitleCode { get; set; }

	public int? AbsentDays { get; set; }

	public int? SickDays { get; set; }

	public int? LeaveDays { get; set; }
}
