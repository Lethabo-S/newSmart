using System;

namespace DelvinsmartWebAPI.Models.Ledger;

public class JournalLine
{
	public string LedgerCode { get; set; }

	public string ContractCode { get; set; }

	public string ActivityCode { get; set; }

	public string DivisionCode { get; set; }

	public string PlantCode { get; set; }

	public string CDSA { get; set; }

	public string TransactionReference { get; set; }

	public string Description { get; set; }

	public decimal Debit { get; set; }

	public decimal Credit { get; set; }

	public string VatType { get; set; }

	public int? WhtId { get; set; }

	public string SubType { get; set; }

	public DateTime? Date { get; set; }
}
