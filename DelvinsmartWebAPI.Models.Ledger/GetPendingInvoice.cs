namespace DelvinsmartWebAPI.Models.Ledger;

public class GetPendingInvoice
{
	public string CreditorCode { get; set; }

	public string InvoiceNo { get; set; }

	public string OrderNo { get; set; }

	public int ID { get; set; }
}
