using System;
using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Ledger;

public class Journal
{
	public string Description { get; set; }

	public DateTime JournalDate { get; set; }

	public string Currency { get; set; }

	public decimal CurrencyExchangeRate { get; set; }

	public string JournalYear { get; set; }

	public int JournalPeriod { get; set; }

	public List<JournalLine> journalLines { get; set; }
}
