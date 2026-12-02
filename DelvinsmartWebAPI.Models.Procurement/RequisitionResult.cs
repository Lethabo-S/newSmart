using System.Collections.Generic;
using DelvinsmartWebAPI.Models.Generic;

namespace DelvinsmartWebAPI.Models.Procurement;

public class RequisitionResult
{
	public string RequistionNumber { get; set; }

	public string RequisitionId { get; set; }

	public List<InsertErrors> requisitionErrors { get; set; }
}
