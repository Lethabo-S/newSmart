using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Generic;

public class PostResult
{
	public string Reference { get; set; }

	public List<InsertErrors> creationErrors { get; set; }
}
