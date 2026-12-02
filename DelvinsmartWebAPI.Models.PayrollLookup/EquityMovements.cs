using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class EquityMovements
{
	public List<ScreenLookup> Items { get; set; }

	public EquityMovements()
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
				Code = "10",
				Name = "New Recruitment"
			},
			new ScreenLookup
			{
				Code = "20",
				Name = "Promotion - Occupation Level"
			},
			new ScreenLookup
			{
				Code = "22",
				Name = "Promotion - Internal Grading"
			},
			new ScreenLookup
			{
				Code = "24",
				Name = "Promotion - Company Position"
			},
			new ScreenLookup
			{
				Code = "50",
				Name = "Termination - Resignation"
			},
			new ScreenLookup
			{
				Code = "52",
				Name = "Termination - Retirement"
			},
			new ScreenLookup
			{
				Code = "54",
				Name = "Termination - Disabled"
			},
			new ScreenLookup
			{
				Code = "56",
				Name = "Termination - Deceased"
			},
			new ScreenLookup
			{
				Code = "58",
				Name = "Termination - Non-Renewal of Contract"
			},
			new ScreenLookup
			{
				Code = "60",
				Name = "Termination - Dismissal - Operational Requirements"
			},
			new ScreenLookup
			{
				Code = "62",
				Name = "Termination - Dismissal - Misconduct"
			},
			new ScreenLookup
			{
				Code = "64",
				Name = "Termination - Dismissal - Incapacity"
			},
			new ScreenLookup
			{
				Code = "66",
				Name = "Termination - Other"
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
