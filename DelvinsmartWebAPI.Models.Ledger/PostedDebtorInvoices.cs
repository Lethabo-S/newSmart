using System;
using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Ledger;

public class PostedDebtorInvoices
{
	public int BorgID { get; set; }

	public int InvID { get; set; }

	public string InvNumber { get; set; }

	public string InvTerms { get; set; }

	public string InvOrderNo { get; set; }

	public string InvIType { get; set; }

	public string InvDebtor { get; set; }

	public string InvHeader { get; set; }

	public DateTime InvDate { get; set; }

	public string InvCurr { get; set; }

	public decimal InvExchRate { get; set; }

	public string UserID { get; set; }

	public string InvRef { get; set; }

	public string InvYear { get; set; }

	public int InvPeriod { get; set; }

	public int InvApprover { get; set; }

	public DateTime InvAppDate { get; set; }

	public int InvPostBy { get; set; }

	public DateTime InvPostDate { get; set; }

	public DateTime DueDate { get; set; }

	public string QuoteNo { get; set; }

	public string ProformaNo { get; set; }

	public int DebtReconID { get; set; }

	public List<PostedDebtorInvoicesLine> LineItems { get; set; }
}
