using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class EmploymentLevels
{
	public List<ScreenLookup> Items { get; set; }

	public EmploymentLevels()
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
				Name = "Top Management"
			},
			new ScreenLookup
			{
				Code = "2",
				Name = "Senior Management"
			},
			new ScreenLookup
			{
				Code = "3",
				Name = "Middle Management"
			},
			new ScreenLookup
			{
				Code = "4",
				Name = "Junior Management"
			},
			new ScreenLookup
			{
				Code = "5",
				Name = "Supervisor"
			},
			new ScreenLookup
			{
				Code = "6",
				Name = "Charge Hand"
			},
			new ScreenLookup
			{
				Code = "7",
				Name = "Senior Artisan"
			},
			new ScreenLookup
			{
				Code = "8",
				Name = "Artisan"
			},
			new ScreenLookup
			{
				Code = "9",
				Name = "Junior Artisan"
			},
			new ScreenLookup
			{
				Code = "10",
				Name = "Semi-skilled"
			},
			new ScreenLookup
			{
				Code = "11",
				Name = "Labourer"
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
