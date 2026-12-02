using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class Genders
{
	public List<ScreenLookup> Items { get; set; }

	public Genders()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "Male",
				Name = "Male"
			},
			new ScreenLookup
			{
				Code = "Female",
				Name = "Female"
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
