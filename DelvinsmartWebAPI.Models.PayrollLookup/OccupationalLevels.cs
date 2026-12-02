using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class OccupationalLevels
{
	public List<ScreenLookup> Items { get; set; }

	public OccupationalLevels()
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
				Name = "Professional, Mid Management"
			},
			new ScreenLookup
			{
				Code = "4",
				Name = "Skilled, Junior Management"
			},
			new ScreenLookup
			{
				Code = "5",
				Name = "Semi-skilled"
			},
			new ScreenLookup
			{
				Code = "6",
				Name = "Unskilled"
			},
			new ScreenLookup
			{
				Code = "7",
				Name = "Experienced Specialists"
			},
			new ScreenLookup
			{
				Code = "8",
				Name = "Supervisors"
			},
			new ScreenLookup
			{
				Code = "9",
				Name = "Academically Qualified"
			},
			new ScreenLookup
			{
				Code = "10",
				Name = "Foreman"
			},
			new ScreenLookup
			{
				Code = "11",
				Name = "Superintendent"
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
