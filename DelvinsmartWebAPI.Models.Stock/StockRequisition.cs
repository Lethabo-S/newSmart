using System;
using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Stock;

public class StockRequisition
{
	public string StoreCode { get; set; }

	public string RequisitionNumber { get; set; }

	public DateTime? TransactionDate { get; set; }

	public string TransactionReference { get; set; }

	public string Description { get; set; }

	public string Notes { get; set; }

	public List<StockRequisitionLine> stockRequisitionLines { get; set; }
}
