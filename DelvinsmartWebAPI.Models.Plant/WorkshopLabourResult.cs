using System.Collections.Generic;
using DelvinsmartWebAPI.Models.Generic;

namespace DelvinsmartWebAPI.Models.Plant;

public class WorkshopLabourResult
{
	public int LcID { get; set; }

	public List<InsertErrors> workshopLabourErrors { get; set; }
}
