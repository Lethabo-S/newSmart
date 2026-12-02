using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Transactions;

public class Transcations
{
	public List<TranscationDetail> transcationDetails { get; set; }

	public long TotalCount { get; set; }

	public long SkipRows { get; set; }
}
