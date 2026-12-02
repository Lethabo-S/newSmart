using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Procurement;

public class Deliveries
{
	public List<DeliveryDetail> deliveryDetails { get; set; }

	public long TotalCount { get; set; }

	public long SkipRows { get; set; }
}
