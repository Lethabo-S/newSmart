using System.Collections.Generic;
using System.Data;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class Occupations
{
	public List<Occupation> Items { get; set; }

	public Occupations()
	{
	}

	public Occupations(string ShortName)
	{
		string sql = "SELECT [DESCR] [Name]\r\n                            FROM PAYROLLLOOKUP \r\n                            WHERE TYPE = 'OCCUPATION' AND [PRLSPEC] = 'ALL'\r\n                            ORDER BY [DESCR]  ";
		DataTable table = DatabaseAdapter.GetTable(sql, null, ShortName);
		Items = Infrastructure.DataTableToList<Occupation>(table);
	}
}
