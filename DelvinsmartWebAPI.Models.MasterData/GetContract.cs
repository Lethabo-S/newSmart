using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.MasterData;

public class GetContract
{
	public List<ContractDetail> contractDetails { get; set; }

	public long TotalCount { get; set; }

	public long SkipRows { get; set; }
}
