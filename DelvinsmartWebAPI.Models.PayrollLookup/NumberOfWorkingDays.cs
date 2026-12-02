using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class NumberOfWorkingDays
{
	public List<ScreenLookup> Items { get; set; }

	public NumberOfWorkingDays()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "",
				Name = "Default"
			},
			new ScreenLookup
			{
				Code = "5",
				Name = "5"
			},
			new ScreenLookup
			{
				Code = "6",
				Name = "6"
			},
			new ScreenLookup
			{
				Code = "7",
				Name = "7"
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
