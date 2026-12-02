using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class MaritalStatus
{
	public List<ScreenLookup> Items { get; set; }

	public MaritalStatus()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "Single",
				Name = "Single or Never Married"
			},
			new ScreenLookup
			{
				Code = "Married",
				Name = "Married"
			},
			new ScreenLookup
			{
				Code = "Divorced",
				Name = "Divorced"
			},
			new ScreenLookup
			{
				Code = "Widow",
				Name = "Widow"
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
