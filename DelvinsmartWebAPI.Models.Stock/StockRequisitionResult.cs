using System.Collections.Generic;
using DelvinsmartWebAPI.Models.Generic;

namespace DelvinsmartWebAPI.Models.Stock;

public class StockRequisitionResult
{
	public string RequistionNumber { get; set; }

	public int RequistionId { get; set; }

	public List<InsertErrors> requisitionErrors { get; set; }
}
