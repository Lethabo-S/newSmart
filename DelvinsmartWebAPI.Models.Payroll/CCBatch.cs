using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Payroll;

public class CCBatch
{
	public string SiteReference { get; set; }

	public string BatchReference { get; set; }

	public List<CCBatchLine> ccBatchLines { get; set; }
}
