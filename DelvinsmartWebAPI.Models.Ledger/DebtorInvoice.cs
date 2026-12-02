using System;
using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Ledger;

public class DebtorInvoice
{
	public DateTime? InvoiceDate { get; set; }

	public string InvoiceType { get; set; }

	public string OrderNumber { get; set; }

	public string InvoiceTerms { get; set; }

	public string DebtorCode { get; set; }

	public string InvoiceDescription { get; set; }

	public string InvoiceReference { get; set; }

	public string CurrencyCode { get; set; }

	public decimal CurrencyExchangeRate { get; set; }

	public string VatType { get; set; }

	public string InvoiceYear { get; set; }

	public int InvoicePeriod { get; set; }

	public int WhtId { get; set; }

	public DateTime? DueDate { get; set; }

	public List<DebtorsInvoiceLine> debtorsInvoiceLines { get; set; }
}
