using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class PayTypes
{
	public List<ScreenLookup> Items { get; set; }

	public PayTypes()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "Hourly",
				Name = "Hourly"
			},
			new ScreenLookup
			{
				Code = "Salary",
				Name = "Salary"
			},
			new ScreenLookup
			{
				Code = "Shift",
				Name = "Shift"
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
