using System;
using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class CostAllocationTypes
{
	public List<ScreenLookup> Items { get; set; }

	public CostAllocationTypes()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "Contracts",
				Name = "Contracts"
			},
			new ScreenLookup
			{
				Code = "Plant",
				Name = "Plant"
			},
			new ScreenLookup
			{
				Code = "Overheads",
				Name = "Overheads"
			},
			new ScreenLookup
			{
				Code = "Balance Sheet",
				Name = "Balance Sheet"
			},
			new ScreenLookup
			{
				Code = "JobCard",
				Name = "JobCard"
			}
		};
	}

	public ScreenLookup? CheckExists(string _Code)
	{
		return Items.FirstOrDefault((ScreenLookup p) => string.Equals(p.Code, _Code, StringComparison.OrdinalIgnoreCase));
	}
}
