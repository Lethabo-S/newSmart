using System.Collections.Generic;
using DelvinsmartWebAPI.Models.Generic;

namespace DelvinsmartWebAPI.Models.Procurement;

public class CreateDeliveryResult
{
	public int DeliveryId { get; set; }

	public List<InsertErrors> createDeliveryErrors { get; set; }
}
