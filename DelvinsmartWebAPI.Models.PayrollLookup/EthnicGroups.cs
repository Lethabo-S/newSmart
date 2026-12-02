using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class EthnicGroups
{
	public List<ScreenLookup> Items { get; set; }

	public EthnicGroups()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "Black",
				Name = "African"
			},
			new ScreenLookup
			{
				Code = "White",
				Name = "White"
			},
			new ScreenLookup
			{
				Code = "Colored",
				Name = "Colored"
			},
			new ScreenLookup
			{
				Code = "Indian",
				Name = "Indian"
			},
			new ScreenLookup
			{
				Code = "Asian",
				Name = "Asian"
			},
			new ScreenLookup
			{
				Code = "Other",
				Name = "Other"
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
