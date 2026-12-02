using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Transactions;

public class Accruals
{
	public List<Accrual> accrual { get; set; }

	public int TotalCount { get; set; }

	public long SkipRows { get; set; }
}
