using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class PaymentMethods
{
	public List<ScreenLookup> Items { get; set; }

	public PaymentMethods()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "Cheque",
				Name = "Cheque"
			},
			new ScreenLookup
			{
				Code = "Cash",
				Name = "Cash"
			},
			new ScreenLookup
			{
				Code = "Bank Transfer",
				Name = "Bank Transfer"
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
