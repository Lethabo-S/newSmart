using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class PostalStructures
{
	public List<ScreenLookup> Items { get; set; }

	public PostalStructures()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "1",
				Name = "1 – Postal Address same as Residential Address"
			},
			new ScreenLookup
			{
				Code = "2",
				Name = "2 - Structured Postal Address"
			},
			new ScreenLookup
			{
				Code = "3",
				Name = "3 – Structured Physical Address (not the same as Residential Address)"
			},
			new ScreenLookup
			{
				Code = "4",
				Name = "4 – Unstructured 4 line Postal Address"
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
