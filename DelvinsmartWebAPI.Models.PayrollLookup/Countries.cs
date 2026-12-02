using System.Collections.Generic;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class Countries
{
	public List<Country> Items { get; set; }

	public Countries()
	{
	}

	public Countries(string ShortName)
	{
		string sql = "SELECT CAST([CODE] AS NVARCHAR) [Code],[NAME] [Name] \r\n                            FROM COUNTRIES ORDER BY [CODE] ";
		DataTable table = DatabaseAdapter.GetTable(sql, null, ShortName);
		Items = Infrastructure.DataTableToList<Country>(table);
	}

	public bool CheckExists(string _Code)
	{
		Country country = Items.Where((Country p) => p.Code == _Code).FirstOrDefault();
		if (country != null)
		{
			return true;
		}
		return false;
	}
}
