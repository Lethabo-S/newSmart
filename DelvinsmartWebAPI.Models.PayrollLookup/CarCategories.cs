using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class CarCategories
{
	public List<ScreenLookup> Items { get; set; }

	public CarCategories()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "NoCat",
				Name = "Default"
			},
			new ScreenLookup
			{
				Code = "CatA",
				Name = "Category A"
			},
			new ScreenLookup
			{
				Code = "CatB",
				Name = "Category B"
			},
			new ScreenLookup
			{
				Code = "CatC",
				Name = "Category C"
			},
			new ScreenLookup
			{
				Code = "CatD",
				Name = "Category D"
			},
			new ScreenLookup
			{
				Code = "CatE",
				Name = "Category E"
			},
			new ScreenLookup
			{
				Code = "CatF",
				Name = "Category F"
			},
			new ScreenLookup
			{
				Code = "CatG",
				Name = "Category G"
			},
			new ScreenLookup
			{
				Code = "CatH",
				Name = "Category H"
			},
			new ScreenLookup
			{
				Code = "CatI",
				Name = "Category I"
			},
			new ScreenLookup
			{
				Code = "CatJ",
				Name = "Category J"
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
