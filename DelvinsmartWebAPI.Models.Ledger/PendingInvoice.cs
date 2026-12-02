using System;

namespace DelvinsmartWebAPI.Models.Ledger;

public class PendingInvoice
{
	public string OrderNumber { get; set; }

	public string InvoiceNumber { get; set; }

	public string? CreditorNumber { get; set; }

	public DateTime InvoiceDate { get; set; }

	public DateTime RecievedDate { get; set; }

	public int Terms { get; set; }

	public decimal NetAmount { get; set; }

	public decimal VATAmount { get; set; }

	public string? VATType { get; set; }

	public decimal Total { get; set; }
}
