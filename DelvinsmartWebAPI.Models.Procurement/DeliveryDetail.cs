using System;

namespace DelvinsmartWebAPI.Models.Procurement;

public class DeliveryDetail
{
	public int DelId { get; set; }

	public int OrdId { get; set; }

	public int OrderLineNumber { get; set; }

	public string FiscalYear { get; set; }

	public int FiscalPeriod { get; set; }

	public string DeliveryNumber { get; set; }

	public string GRNNumber { get; set; }

	public decimal DeliveryQty { get; set; }

	public DateTime DeliveryDate { get; set; }

	public DateTime CaptureDate { get; set; }
}
