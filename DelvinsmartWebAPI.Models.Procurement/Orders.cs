using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Procurement;

public class Orders
{
	public List<OrderList> orderList { get; set; }

	public long TotalCount { get; set; }

	public long SkipRows { get; set; }
}
