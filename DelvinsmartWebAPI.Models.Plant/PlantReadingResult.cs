using System.Collections.Generic;
using DelvinsmartWebAPI.Models.Generic;

namespace DelvinsmartWebAPI.Models.Plant;

public class PlantReadingResult
{
	public int PltRID { get; set; }

	public List<InsertErrors> plantReadingErrors { get; set; }
}
