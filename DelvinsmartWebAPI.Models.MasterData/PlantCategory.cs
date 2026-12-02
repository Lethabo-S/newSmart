namespace DelvinsmartWebAPI.Models.MasterData;

public class PlantCategory
{
	public string CategoryCode { get; set; }

	public string CategoryName { get; set; }

	public string PlantGroup { get; set; }

	public string Rate1Desc { get; set; }

	public decimal Rate1 { get; set; }

	public string Rate1Unit { get; set; }

	public bool Rate1IsHoursWorked { get; set; }

	public bool Rate1IsBreakDown { get; set; }

	public bool Rate1IsFixed { get; set; }

	public bool Rate1IsPenaltyCharge { get; set; }

	public bool Rate1IsEscalation { get; set; }

	public string Rate2Desc { get; set; }

	public decimal Rate2 { get; set; }

	public string Rate2Unit { get; set; }

	public bool Rate2IsHoursWorked { get; set; }

	public bool Rate2IsBreakDown { get; set; }

	public bool Rate2IsFixed { get; set; }

	public bool Rate2IsPenaltyCharge { get; set; }

	public bool Rate2IsEscalation { get; set; }

	public string Rate3Desc { get; set; }

	public decimal Rate3 { get; set; }

	public string Rate3Unit { get; set; }

	public bool Rate3IsHoursWorked { get; set; }

	public bool Rate3IsBreakDown { get; set; }

	public bool Rate3IsFixed { get; set; }

	public bool Rate3IsPenaltyCharge { get; set; }

	public bool Rate3IsEscalation { get; set; }

	public string Rate4Desc { get; set; }

	public decimal Rate4 { get; set; }

	public string Rate4Unit { get; set; }

	public bool Rate4IsHoursWorked { get; set; }

	public bool Rate4IsBreakDown { get; set; }

	public bool Rate4IsFixed { get; set; }

	public bool Rate4IsPenaltyCharge { get; set; }

	public bool Rate4IsEscalation { get; set; }

	public string Rate5Desc { get; set; }

	public decimal Rate5 { get; set; }

	public string Rate5Unit { get; set; }

	public bool Rate5IsHoursWorked { get; set; }

	public bool Rate5IsBreakDown { get; set; }

	public bool Rate5IsFixed { get; set; }

	public bool Rate5IsPenaltyCharge { get; set; }

	public bool Rate5IsEscalation { get; set; }

	public string SMRUnit { get; set; }

	public decimal ExpectedDailyHours { get; set; }

	public decimal MinHoursPerDay { get; set; }

	public string DefaultPenaltyActivity { get; set; }

	public bool PenaltyOnWeekends { get; set; }

	public bool PenaltyOnHolidays { get; set; }

	public bool HasService { get; set; }

	public decimal SMRWarning { get; set; }

	public int WarningDays { get; set; }

	public decimal WarningPercentage { get; set; }

	public string ServiceCalcType { get; set; }

	public bool UseProductivity1 { get; set; }

	public bool UseProductivity2 { get; set; }

	public bool UseProductivity3 { get; set; }

	public string Productivity1Name { get; set; }

	public string Productivity2Name { get; set; }

	public string Productivity3Name { get; set; }

	public string Productivity1Unit { get; set; }

	public string Productivity2Unit { get; set; }

	public string Productivity3Unit { get; set; }
}
