using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class AltIdentificationTypes
{
	public List<ScreenLookup> Items { get; set; }

	public AltIdentificationTypes()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "-1",
				Name = "Default"
			},
			new ScreenLookup
			{
				Code = "1",
				Name = "1 – South African company/ close corporation registration number if Nature of Person is E / G / H"
			},
			new ScreenLookup
			{
				Code = "2",
				Name = "2 – South African trust registration number if Nature of Person is D / H"
			},
			new ScreenLookup
			{
				Code = "3",
				Name = "3 – Asylum Permit Number if Nature of Person is M"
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
