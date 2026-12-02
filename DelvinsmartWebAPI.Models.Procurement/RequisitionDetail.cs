using System;
using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Procurement;

public class RequisitionDetail
{
	public string RequisitionSubject { get; set; }

	public string ShortDescription { get; set; }

	public DateTime Requiredby { get; set; }

	public string Currency { get; set; }

	public string Info { get; set; }

	public decimal ExchangeRate { get; set; }

	public string TermsCode { get; set; }

	public string QuoteNo { get; set; }

	public string RequisitionType { get; set; }

	public string ReconcilationOrder { get; set; }

	public List<RequisitionLine> requisitionLines { get; set; }
}
