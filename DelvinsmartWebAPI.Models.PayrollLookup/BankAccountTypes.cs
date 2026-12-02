using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class BankAccountTypes
{
	public List<ScreenLookup> Items { get; set; }

	public BankAccountTypes()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "Not Paid",
				Name = "Not Paid by electronic bank transfer"
			},
			new ScreenLookup
			{
				Code = "Current Account",
				Name = "Current Account"
			},
			new ScreenLookup
			{
				Code = "Savings",
				Name = "Savings"
			},
			new ScreenLookup
			{
				Code = "Transmission",
				Name = "Transmission"
			},
			new ScreenLookup
			{
				Code = "Bond",
				Name = "Bond Account"
			},
			new ScreenLookup
			{
				Code = "Credit Card",
				Name = "Credit Card Account"
			},
			new ScreenLookup
			{
				Code = "Subscription",
				Name = "Subscription Share Account"
			},
			new ScreenLookup
			{
				Code = "Foreign Bank",
				Name = "Foreign Bank Account"
			}
		};
	}

	public bool CheckExists(string _Code)
	{
		ScreenLookup screenLookup = Items.Where((ScreenLookup p) => p.Code == _Code).FirstOrDefault();
		if (screenLookup != null)
		{
			return true;
		}
		return false;
	}
}
