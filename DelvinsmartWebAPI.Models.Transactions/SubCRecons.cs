using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Transactions;

public class SubCRecons
{
	public List<SubCRecon> subCRecons { get; set; }

	public long TotalCount { get; set; }

	public long SkipRows { get; set; }
}
