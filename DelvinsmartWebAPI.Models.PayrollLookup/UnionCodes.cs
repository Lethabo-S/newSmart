using System.Collections.Generic;
using System.Linq;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class UnionCodes
{
	public List<ScreenLookup> Items { get; set; }

	public UnionCodes()
	{
		Items = new List<ScreenLookup>
		{
			new ScreenLookup
			{
				Code = "",
				Name = "Default"
			},
			new ScreenLookup
			{
				Code = "NUMSA",
				Name = "BCCEI - NUMSA"
			},
			new ScreenLookup
			{
				Code = "UASA",
				Name = "BCCEI - UASA"
			},
			new ScreenLookup
			{
				Code = "IWU",
				Name = "BCCEI - IWU"
			},
			new ScreenLookup
			{
				Code = "NUM",
				Name = "BCCEI - NUM"
			},
			new ScreenLookup
			{
				Code = "FMAIU",
				Name = "BCCEI - FMAIU"
			},
			new ScreenLookup
			{
				Code = "NBV",
				Name = "BCCEI - NBV"
			},
			new ScreenLookup
			{
				Code = "Solidarity",
				Name = "BCCEI - Solidarity "
			},
			new ScreenLookup
			{
				Code = "BCAWU",
				Name = "BCCEI - BCAWU"
			},
			new ScreenLookup
			{
				Code = "ESWUSA",
				Name = "BCCEI - ESWUSA"
			},
			new ScreenLookup
			{
				Code = "BAMCWU",
				Name = "BCCEI - BAMCWU"
			},
			new ScreenLookup
			{
				Code = "NASAWU",
				Name = "BCCEI - NASAWU"
			},
			new ScreenLookup
			{
				Code = "NACBAWU",
				Name = "BCCEI - NACBAWU"
			},
			new ScreenLookup
			{
				Code = "COWUSA",
				Name = "BCCEI - COWUSA"
			},
			new ScreenLookup
			{
				Code = "BWU",
				Name = "BCCEI - BWU"
			},
			new ScreenLookup
			{
				Code = "MCU",
				Name = "BCCEI - MCU"
			},
			new ScreenLookup
			{
				Code = "AUBTWSA",
				Name = "BCCEI - AUBTWSA    "
			},
			new ScreenLookup
			{
				Code = "None",
				Name = "BCCEI - None"
			},
			new ScreenLookup
			{
				Code = "Other",
				Name = "BCCEI - Other"
			},
			new ScreenLookup
			{
				Code = "00",
				Name = "Mibfa - 00 Member does not belong to any union / information not available "
			},
			new ScreenLookup
			{
				Code = "01",
				Name = "Mibfa - 01 United Association of South Africa "
			},
			new ScreenLookup
			{
				Code = "04",
				Name = "Mibfa - 04 Chemical, Energy, Paper, Printing, Wood and Allied Workers Union "
			},
			new ScreenLookup
			{
				Code = "07",
				Name = "Mibfa - 07 Metal and Electrical Workers' Union of S.A. (NUM) "
			},
			new ScreenLookup
			{
				Code = "08",
				Name = "Mibfa - 08 Solidarity"
			},
			new ScreenLookup
			{
				Code = "09",
				Name = "Mibfa - 09 National Union of Metalworkers' of S.A. "
			},
			new ScreenLookup
			{
				Code = "15",
				Name = "Mibfa - 15 S A Equity Workers Association "
			},
			new ScreenLookup
			{
				Code = "16",
				Name = "Mibfa - 16 Industry Trade Union "
			},
			new ScreenLookup
			{
				Code = "17",
				Name = "Mibfa - 17 Delvining, Construction and Allied Workers Union (BCAWU) "
			},
			new ScreenLookup
			{
				Code = "N/A",
				Name = "Mibfa - N/A Any other trade union - State name of union in remarks column "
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
