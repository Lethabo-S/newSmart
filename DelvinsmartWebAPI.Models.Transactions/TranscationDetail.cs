using System;

namespace DelvinsmartWebAPI.Models.Transactions;

public class TranscationDetail
{
	public int TransactionID { get; set; }

	public int? TransactionGroup { get; set; }

	public int OrgID { get; set; }

	public int Year { get; set; }

	public int Period { get; set; }

	public DateTime? TransactionDate { get; set; }

	public string BatchReference { get; set; }

	public string TransactionReference { get; set; }

	public string TransactionType { get; set; }

	public string Allocation { get; set; }

	public string LedgerCode { get; set; }

	public string ContractCode { get; set; }

	public string ActivityCode { get; set; }

	public string TransactionDescription { get; set; }

	public string TransactionCurrency { get; set; }

	public decimal Debit { get; set; }

	public decimal Credit { get; set; }

	public decimal TransactionValue { get; set; }

	public string CDSCode { get; set; }

	public string StoreCode { get; set; }

	public string StockCode { get; set; }

	public string PlantNumber { get; set; }

	public int DivisionID { get; set; }

	public decimal Quantity { get; set; }

	public int Age { get; set; }

	public DateTime? ReceivedDate { get; set; }

	public DateTime? SysDate { get; set; }
}
