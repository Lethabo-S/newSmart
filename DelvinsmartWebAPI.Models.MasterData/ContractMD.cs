using System;

namespace DelvinsmartWebAPI.Models.MasterData;

public class ContractMD
{
	public int ProjectId { get; set; }

	public string ContractCode { get; set; }

	public string ContractName { get; set; }

	public string ContractDescription { get; set; }

	public string ContractType { get; set; }

	public DateTime StartDate { get; set; }

	public DateTime EndDate { get; set; }

	public DateTime? ActualEndDate { get; set; }

	public int ContactId { get; set; }

	public int ClientContactId { get; set; }

	public decimal Budget { get; set; }

	public decimal EstimateFinalCost { get; set; }

	public decimal EstimateFinalRevenue { get; set; }

	public decimal ApprovedVariations { get; set; }

	public decimal UnapprovedVariations { get; set; }

	public decimal Retention { get; set; }

	public decimal CutOff { get; set; }

	public decimal StockHireRatePercentage { get; set; }

	public int EscalationMethod { get; set; }

	public decimal EscalationBaseIndex { get; set; }

	public decimal EscalationCurrentIndex { get; set; }

	public decimal EscalationPercentage { get; set; }

	public int ContractStatus { get; set; }

	public decimal CandyForexRate { get; set; }

	public decimal PlantHireDaysinWeek { get; set; }
}
