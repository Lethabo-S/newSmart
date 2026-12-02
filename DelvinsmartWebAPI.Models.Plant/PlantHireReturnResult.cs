using System.Collections.Generic;
using DelvinsmartWebAPI.Models.Generic;

namespace DelvinsmartWebAPI.Models.Plant;

public class PlantHireReturnResult
{
	public int Did { get; set; }

	public List<InsertErrors> PlantHireReturnErrors { get; set; }
}
