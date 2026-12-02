using System;

namespace DelvinsmartWebAPI.Models.Transactions;

public class LedgerTransaction
{
	public int TransactionID { get; set; }

	public int Year { get; set; }

	public int Period { get; set; }

	public DateTime TransactionDate { get; set; }

	public string BatchReference { get; set; }

	public string TransactionReference { get; set; }

	public string MatchReference { get; set; }

	public string TransactionType { get; set; }

	public string TransactionDescription { get; set; }

	public string Allocation { get; set; }

	public string LedgerCode { get; set; }

	public string ContractCode { get; set; }

	public string ActivityCode { get; set; }

	public int DivisionID { get; set; }

	public string CDSCode { get; set; }

	public string StoreCode { get; set; }

	public string StockCode { get; set; }

	public string PlantNumber { get; set; }

	public string HomeCurrency { get; set; }

	public string TransactionCurrency { get; set; }

	public decimal TransactionValue { get; set; }
}
