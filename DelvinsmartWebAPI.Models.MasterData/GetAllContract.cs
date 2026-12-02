using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.MasterData;

public class GetAllContract
{
	public List<ContractDetails> contractDetails { get; set; }

	public long TotalCount { get; set; }

	public long SkipRows { get; set; }
}
