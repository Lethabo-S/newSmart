using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.MasterData;

public class Attributes
{
	public List<AttributeWithColKey> attributeValue { get; set; }

	public long TotalCount { get; set; }

	public long SkipRows { get; set; }
}
