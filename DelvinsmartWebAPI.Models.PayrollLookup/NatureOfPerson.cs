using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class NatureOfPerson
{
	public List<ScreenLookup> Items { get; set; }

	public NatureOfPerson()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "A",
				Name = "A - Individual with an identity or passport number"
			},
			new ScreenLookup
			{
				Code = "B",
				Name = "B - Individual without an identity or passport number"
			},
			new ScreenLookup
			{
				Code = "C",
				Name = "C - Director of a private company / member of close corporation"
			},
			new ScreenLookup
			{
				Code = "D",
				Name = "D - Trust"
			},
			new ScreenLookup
			{
				Code = "E",
				Name = "E - Company / close corporation"
			},
			new ScreenLookup
			{
				Code = "F",
				Name = "F - Partnership"
			},
			new ScreenLookup
			{
				Code = "G",
				Name = "G - Corporations"
			},
			new ScreenLookup
			{
				Code = "H",
				Name = "H - Employment company (personal service company / close corporation)"
			},
			new ScreenLookup
			{
				Code = "K",
				Name = "K - Employment trust (personal service trust)"
			},
			new ScreenLookup
			{
				Code = "M",
				Name = "M - Asylum Seekers"
			},
			new ScreenLookup
			{
				Code = "N",
				Name = "N - Pensioner"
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
