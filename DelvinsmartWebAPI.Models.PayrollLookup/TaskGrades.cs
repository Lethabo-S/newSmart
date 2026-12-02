using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class TaskGrades
{
	public List<ScreenLookup> Items { get; set; }

	public TaskGrades()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "-1",
				Name = "Unknown"
			},
			new ScreenLookup
			{
				Code = "1.1",
				Name = "1 - General Worker"
			},
			new ScreenLookup
			{
				Code = "2.1",
				Name = "2 - Site Support - Junior Clerk"
			},
			new ScreenLookup
			{
				Code = "2.2",
				Name = "2 - Construction Hand Grade IV"
			},
			new ScreenLookup
			{
				Code = "2.3",
				Name = "2 - Operator Grade V"
			},
			new ScreenLookup
			{
				Code = "2.4",
				Name = "2 - Checker"
			},
			new ScreenLookup
			{
				Code = "2.5",
				Name = "2 - Chainman"
			},
			new ScreenLookup
			{
				Code = "3.1",
				Name = "3 - Construction Hand Grade III"
			},
			new ScreenLookup
			{
				Code = "3.2",
				Name = "3 - Operator Grade IV"
			},
			new ScreenLookup
			{
				Code = "3.3",
				Name = "3 - Site Support"
			},
			new ScreenLookup
			{
				Code = "4.1",
				Name = "4 - Construction Hand Grade II"
			},
			new ScreenLookup
			{
				Code = "4.2",
				Name = "4 - Operator Grade III"
			},
			new ScreenLookup
			{
				Code = "4.3",
				Name = "4 - Driver Grade II"
			},
			new ScreenLookup
			{
				Code = "4.4",
				Name = "4 - Site Support - Material Tester"
			},
			new ScreenLookup
			{
				Code = "5.1",
				Name = "5 - Construction Hand Grade I"
			},
			new ScreenLookup
			{
				Code = "5.2",
				Name = "5 - Operator Grade II"
			},
			new ScreenLookup
			{
				Code = "5.3",
				Name = "5 - Driver Grade I"
			},
			new ScreenLookup
			{
				Code = "5.4",
				Name = "5 - Site Support - Assistant surveyor"
			},
			new ScreenLookup
			{
				Code = "6.1",
				Name = "6 - Operator Grade I"
			},
			new ScreenLookup
			{
				Code = "7.1",
				Name = "7 - Supervisor Gr II"
			},
			new ScreenLookup
			{
				Code = "8.1",
				Name = "8 - Supervisor Gr I"
			},
			new ScreenLookup
			{
				Code = "9.1",
				Name = "9 - Artisan"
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
