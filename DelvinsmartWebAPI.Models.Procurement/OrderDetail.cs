using System;
using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Procurement;

public class OrderDetail
{
	public string OrdNumber { get; set; }

	public DateTime CreateDate { get; set; }

	public DateTime OrdStatusDate { get; set; }

	public string UserName { get; set; }

	public DateTime LastChange { get; set; }

	public string LastChangeUserName { get; set; }

	public string Status { get; set; }

	public string ShortDesc { get; set; }

	public string Terms { get; set; }

	public long AmendementCount { get; set; }

	public string SuppCode { get; set; }

	public string SuppName { get; set; }

	public string CurrencyCode { get; set; }

	public string CurrencyName { get; set; }

	public int CurrencyDecimals { get; set; }

	public string CurrencyMajor { get; set; }

	public string CurrencyMinor { get; set; }

	public string RecType { get; set; }

	public string ReqNumber { get; set; }

	public string ReqSubject { get; set; }

	public DateTime RequiredByDate { get; set; }

	public string ReqOrigUser { get; set; }

	public string ReqNotes { get; set; }

	public string QuoteNo { get; set; }

	public List<OrderLines> orderLines { get; set; }
}
