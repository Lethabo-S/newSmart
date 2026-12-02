namespace DelvinsmartWebAPI.Models.Notification;

public class NotificationResult
{
	public long OrgId { get; set; }

	public long PayrollId { get; set; }

	public string Redirect { get; set; }

	public long TheId { get; set; }

	public string TheVal { get; set; }

	public string Detail { get; set; }

	public decimal Amount { get; set; }

	public int Linecount { get; set; }

	public string Path { get; set; }

	public string Proc { get; set; }

	public string ProcName { get; set; }
}
