using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class IT3Reasons
{
	public List<ScreenLookup> Items { get; set; }

	public IT3Reasons()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "02",
				Name = "02 - Earning less than the tax threshold"
			},
			new ScreenLookup
			{
				Code = "03",
				Name = "03 - Independent contractor"
			},
			new ScreenLookup
			{
				Code = "04",
				Name = "04 - Non-Taxable earnings"
			},
			new ScreenLookup
			{
				Code = "05",
				Name = "05 - Exempt foreign earnings"
			},
			new ScreenLookup
			{
				Code = "06",
				Name = "06 - Directors remuneration determined in following tax year"
			},
			new ScreenLookup
			{
				Code = "07",
				Name = "07 - Labour broker"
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
