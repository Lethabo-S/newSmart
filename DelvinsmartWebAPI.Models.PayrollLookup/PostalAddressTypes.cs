using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class PostalAddressTypes
{
	public List<ScreenLookup> Items { get; set; }

	public PostalAddressTypes()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "1",
				Name = "1 - Same as the Residential Address"
			},
			new ScreenLookup
			{
				Code = "2",
				Name = "2 - Physical/Street address but different to the Residential Address"
			},
			new ScreenLookup
			{
				Code = "3",
				Name = "3 - P.O. Box"
			},
			new ScreenLookup
			{
				Code = "4",
				Name = "4 - Private Bag"
			},
			new ScreenLookup
			{
				Code = "5",
				Name = "5 - Postal Agency or Sub Unit eg Postnet"
			},
			new ScreenLookup
			{
				Code = "6",
				Name = "6 - Special Postal service eg Military Field Service Address"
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
