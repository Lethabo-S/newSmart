using System.Collections.Generic;
using DelvinsmartWebAPI.Models.Generic;

namespace DelvinsmartWebAPI.Models.Ledger;

public class JournalResult
{
	public string Jnlheadbatch { get; set; }

	public string JournalNumber { get; set; }

	public List<InsertErrors> journalErrors { get; set; }
}
