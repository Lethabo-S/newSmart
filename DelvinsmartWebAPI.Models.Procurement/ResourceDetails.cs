namespace DelvinsmartWebAPI.Models.Procurement;

public class ResourceDetails
{
	public string contractCode { get; set; }

	public int itemID { get; set; }

	public string resCode { get; set; }

	public string description { get; set; }

	public string ledgerCode { get; set; }

	public string activityDetail { get; set; }

	public string activityCode { get; set; }

	public string supplier { get; set; }

	public string resCategory { get; set; }

	public string Remark { get; set; }

	public string currency { get; set; }

	public string uom { get; set; }

	public decimal finalQuantity { get; set; }

	public decimal totalWaste { get; set; }

	public decimal periodQuantity { get; set; }

	public decimal periodWaste { get; set; }

	public decimal finalRate { get; set; }

	public decimal costRate { get; set; }

	public decimal buyRate { get; set; }

	public string rateType { get; set; }

	public bool autoUpdateBuyRate { get; set; }

	public decimal orderedQuantity { get; set; }

	public decimal orderedAmount { get; set; }
}
