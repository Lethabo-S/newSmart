using System;
using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Procurement;

public class CreateDelivery
{
	public int? OrdId { get; set; }

	public string DeliveryNumber { get; set; }

	public DateTime? DeliveryDate { get; set; }

	public List<DeliveryLines> deliveryLines { get; set; }
}
