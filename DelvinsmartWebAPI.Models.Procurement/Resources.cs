using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Procurement;

public class Resources
{
	public long TotalCount { get; set; }

	public List<ResourceDetails> resourceDetails { get; set; }

	public long SkipRows { get; set; }
}
