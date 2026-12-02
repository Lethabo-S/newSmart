using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class BankAccountRelationships
{
	public List<ScreenLookup> Items { get; set; }

	public BankAccountRelationships()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "1",
				Name = "Own"
			},
			new ScreenLookup
			{
				Code = "2",
				Name = "Joint"
			},
			new ScreenLookup
			{
				Code = "3",
				Name = "Third Party"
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
