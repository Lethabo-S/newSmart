using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class OccupationalCategories
{
	public List<ScreenLookup> Items { get; set; }

	public OccupationalCategories()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "0",
				Name = "Unknown"
			},
			new ScreenLookup
			{
				Code = "1",
				Name = "Senior officials &amp; managers"
			},
			new ScreenLookup
			{
				Code = "2",
				Name = "Professionals"
			},
			new ScreenLookup
			{
				Code = "3",
				Name = "Technicians&amp; assoc prof"
			},
			new ScreenLookup
			{
				Code = "4",
				Name = "Clerks"
			},
			new ScreenLookup
			{
				Code = "5",
				Name = "Service, shop &amp; market sales"
			},
			new ScreenLookup
			{
				Code = "6",
				Name = "Agriculture &amp; fisheries"
			},
			new ScreenLookup
			{
				Code = "7",
				Name = "Craft &amp; related trade workers"
			},
			new ScreenLookup
			{
				Code = "8",
				Name = "Plant &amp; machine operators"
			},
			new ScreenLookup
			{
				Code = "9",
				Name = "Labourers and related workers"
			},
			new ScreenLookup
			{
				Code = "10",
				Name = "General Worker"
			},
			new ScreenLookup
			{
				Code = "11",
				Name = "Site Support"
			},
			new ScreenLookup
			{
				Code = "12",
				Name = "Construction Hand Grade IV"
			},
			new ScreenLookup
			{
				Code = "13",
				Name = "Operator Grade V"
			},
			new ScreenLookup
			{
				Code = "14",
				Name = "Checker"
			},
			new ScreenLookup
			{
				Code = "15",
				Name = "Chainman"
			},
			new ScreenLookup
			{
				Code = "16",
				Name = "Construction Hand Grade III"
			},
			new ScreenLookup
			{
				Code = "17",
				Name = "Operator Grade IV"
			},
			new ScreenLookup
			{
				Code = "18",
				Name = "Site Support"
			},
			new ScreenLookup
			{
				Code = "19",
				Name = "Construction Hand Grade II"
			},
			new ScreenLookup
			{
				Code = "20",
				Name = "Operator Grade III"
			},
			new ScreenLookup
			{
				Code = "21",
				Name = "Driver Grade II"
			},
			new ScreenLookup
			{
				Code = "22",
				Name = "Site Support"
			},
			new ScreenLookup
			{
				Code = "23",
				Name = "Construction Hand Grade I"
			},
			new ScreenLookup
			{
				Code = "24",
				Name = "Operator Grade II"
			},
			new ScreenLookup
			{
				Code = "25",
				Name = "Driver Grade I"
			},
			new ScreenLookup
			{
				Code = "26",
				Name = "Site Support"
			},
			new ScreenLookup
			{
				Code = "27",
				Name = "Operator Grade I"
			},
			new ScreenLookup
			{
				Code = "28",
				Name = "Artisan"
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
