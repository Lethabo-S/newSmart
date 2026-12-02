namespace DelvinsmartWebAPI.Models.Approvals;

public class WorkflowApprovals
{
	public int WHID { get; set; }

	public string HEADERDESCR { get; set; }

	public string PROC { get; set; }

	public string PROCNAME { get; set; }

	public string TABLENAME { get; set; }

	public string SUBTYPE { get; set; }

	public bool SENDMAIL { get; set; }

	public int HEADERID { get; set; }

	public string DETAILDESCR { get; set; }

	public string STATUSDESCR { get; set; }

	public string CONFIRMMESSAGE { get; set; }

	public int LINES { get; set; }

	public decimal AMOUNT { get; set; }

	public string CURR { get; set; }

	public string DETAIL { get; set; }

	public int BORGID { get; set; }

	public string BORGNAME { get; set; }

	public bool CANAPPROVE { get; set; }

	public bool CANSUBMIT { get; set; }

	public int THEID { get; set; }

	public int ATTACHMENTSCOUNT { get; set; }
}
