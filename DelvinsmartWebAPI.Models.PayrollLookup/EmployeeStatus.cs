using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class EmployeeStatus
{
	public List<ScreenLookup> Items { get; set; }

	public EmployeeStatus()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "Unknown",
				Name = "Unknown"
			},
			new ScreenLookup
			{
				Code = "Temporary",
				Name = "Temporary"
			},
			new ScreenLookup
			{
				Code = "Permanent",
				Name = "Permanent"
			},
			new ScreenLookup
			{
				Code = "Seasonal Worker",
				Name = "Seasonal Worker"
			},
			new ScreenLookup
			{
				Code = "Retired /On Pension",
				Name = "Retired/On Pension"
			},
			new ScreenLookup
			{
				Code = "Casual",
				Name = "Casual"
			},
			new ScreenLookup
			{
				Code = "Independent Contractor",
				Name = "Independent Contractor"
			},
			new ScreenLookup
			{
				Code = "Labour Broker",
				Name = "Labour Broker"
			},
			new ScreenLookup
			{
				Code = "Labour Only Subcontractor",
				Name = "Labour Only Subcontractor"
			},
			new ScreenLookup
			{
				Code = "Learnership/Internship",
				Name = "Learnership/Internship"
			},
			new ScreenLookup
			{
				Code = "Retired/Superannuation/Ill Health/Infirmity",
				Name = "Retired/Superannuation/Ill Health/Infirmity"
			},
			new ScreenLookup
			{
				Code = "Dependant/Deceased Employee",
				Name = "Dependant/Deceased Employee"
			},
			new ScreenLookup
			{
				Code = "Dependant/Retired Employee - Superannuation/Ill Health/Infirmity",
				Name = "Dependant/Retired Employee - Superannuation/Ill Health/Infirmity"
			},
			new ScreenLookup
			{
				Code = "Fixed Term",
				Name = "Fixed Term"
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
