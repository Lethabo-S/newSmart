using System;

namespace DelvinsmartWebAPI.Models.Transactions;

public class SubCRecon
{
	public int ReconID { get; set; }

	public int OrgID { get; set; }

	public string ContrNumber { get; set; }

	public string SubNumber { get; set; }

	public string SubName { get; set; }

	public string ActNumber { get; set; }

	public string ActName { get; set; }

	public string OrderNo { get; set; }

	public string Package { get; set; }

	public decimal ValNo { get; set; }

	public decimal Certno { get; set; }

	public decimal ContValue { get; set; }

	public decimal RevBudget { get; set; }

	public decimal WorkDoneTot { get; set; }

	public decimal WorkDonePrev { get; set; }

	public decimal WorkDoneThisMonth { get; set; }

	public decimal EscalationTot { get; set; }

	public decimal EscalationPrev { get; set; }

	public decimal EscalationThisMonth { get; set; }

	public decimal MOSTot { get; set; }

	public decimal MOSPrev { get; set; }

	public decimal MOSThisMonth { get; set; }

	public decimal AdditionalTot { get; set; }

	public decimal AdditionalPrev { get; set; }

	public decimal AdditionalThisMonth { get; set; }

	public decimal BFWDTot { get; set; }

	public decimal BFWDPrev { get; set; }

	public decimal BFWDThisMonth { get; set; }

	public decimal VATTot { get; set; }

	public decimal VATPrev { get; set; }

	public decimal VATThisMonth { get; set; }

	public decimal DiscountTot { get; set; }

	public decimal DiscountPrev { get; set; }

	public decimal DiscountThisMonth { get; set; }

	public decimal AdvanceTot { get; set; }

	public decimal AdvancePrev { get; set; }

	public decimal AdvanceThisMonth { get; set; }

	public decimal RetentionTot { get; set; }

	public decimal RetentionPrev { get; set; }

	public decimal RetentionThisMonth { get; set; }

	public DateTime RetReleaseDate { get; set; }

	public decimal ContraTot { get; set; }

	public decimal ContraPrev { get; set; }

	public decimal ContraThisMonth { get; set; }

	public decimal WithholdTot { get; set; }

	public decimal WithholdPrev { get; set; }

	public decimal WithholdThisMonth { get; set; }

	public decimal OhrTot { get; set; }

	public decimal OhrPrev { get; set; }

	public decimal OhrThisMonth { get; set; }

	public decimal AmountDue { get; set; }

	public decimal PrevPaid { get; set; }

	public decimal TotDue { get; set; }

	public decimal WCATot { get; set; }

	public decimal WCAPrev { get; set; }

	public decimal WCAThisMonth { get; set; }

	public decimal UIFTot { get; set; }

	public decimal UIFPrev { get; set; }

	public decimal UIFThisMonth { get; set; }

	public decimal SDLTot { get; set; }

	public decimal SDLPrev { get; set; }

	public decimal SDLThisMonth { get; set; }

	public string ExpectedPaymentDate { get; set; }

	public string ValuationDate { get; set; }

	public string ReceivedDate { get; set; }

	public string ResponseDate { get; set; }

	public bool SubmittedForApproval { get; set; }

	public bool WorkflowValueApproved { get; set; }

	public bool FullyApproved { get; set; }

	public bool Rejected { get; set; }
}
