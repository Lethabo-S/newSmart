using System;

namespace DelvinsmartWebAPI.Models.Procurement;

public class OrderList
{
	public long OrdId { get; set; }

	public string OrdNumber { get; set; }

	public DateTime LastChange { get; set; }

	public string RecType { get; set; }

	public string ShortDesc { get; set; }

	public string SuppCode { get; set; }

	public string SuppName { get; set; }

	public string QuoteNo { get; set; }
}
