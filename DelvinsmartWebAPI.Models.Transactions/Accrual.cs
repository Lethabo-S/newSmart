using System;

namespace DelvinsmartWebAPI.Models.Transactions;

public class Accrual
{
	public int TransID { get; set; }

	public int OrgID { get; set; }

	public string AccrualType { get; set; }

	public DateTime Date { get; set; }

	public string BatchRef { get; set; }

	public string TransRef { get; set; }

	public string Allocation { get; set; }

	public string LedgerCode { get; set; }

	public string Description { get; set; }

	public string Currency { get; set; }

	public decimal Debit { get; set; }

	public decimal Credit { get; set; }

	public decimal HomeCurrAmt { get; set; }

	public string ContractNo { get; set; }

	public string ActNo { get; set; }

	public int DivId { get; set; }

	public string PlantNo { get; set; }

	public int PlantDivID { get; set; }

	public string CredNo { get; set; }

	public string CredName { get; set; }

	public string DebtName { get; set; }

	public string SubName { get; set; }

	public string Store { get; set; }

	public string StockNo { get; set; }

	public string Uom { get; set; }

	public decimal Qty { get; set; }

	public decimal Rate { get; set; }

	public string OrderNo { get; set; }

	public string GrnNo { get; set; }

	public string DlvrNo { get; set; }

	public string VatCode { get; set; }
}
