namespace DelvinsmartWebAPI.Models.MasterData;

public class ContractDetail
{
	public int ContractId { get; set; }

	public string ContractCode { get; set; }

	public string ContractName { get; set; }

	public string ContractType { get; set; }

	public string ContractStartDate { get; set; }

	public string ContractEndDate { get; set; }

	public decimal ContractBudget { get; set; }

	public string ContactId { get; set; }

	public int ProjectId { get; set; }

	public decimal Retention { get; set; }

	public decimal Cutoff { get; set; }

	public int ContractStatus { get; set; }

	public decimal Estcost { get; set; }

	public decimal Estrev { get; set; }

	public string ContractDesc { get; set; }

	public decimal ApprovedVO { get; set; }

	public decimal UnapprovedVO { get; set; }
}
