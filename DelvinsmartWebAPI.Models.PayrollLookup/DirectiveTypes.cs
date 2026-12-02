using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class DirectiveTypes
{
	public List<ScreenLookup> Items { get; set; }

	public DirectiveTypes()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "0",
				Name = "Default"
			},
			new ScreenLookup
			{
				Code = "1",
				Name = "Lump Sum Directives"
			},
			new ScreenLookup
			{
				Code = "2",
				Name = "Fixed PAYE rate/amount directives"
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
