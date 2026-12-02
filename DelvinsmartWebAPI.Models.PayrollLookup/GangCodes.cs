using System.Collections.Generic;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class GangCodes
{
	public List<GangCode> Items { get; set; }

	public GangCodes()
	{
	}

	public GangCodes(string ShortName)
	{
		string sql = "SELECT [GANGCODE] [Code],[GANGDESCRIPTION] [Name],[ISACTIVE] IsActive FROM GANGS Order By 1";
		DataTable table = DatabaseAdapter.GetTable(sql, null, ShortName);
		Items = Infrastructure.DataTableToList<GangCode>(table);
	}

	public bool CheckExists(string _Code)
	{
		GangCode gangCode = Items.Where((GangCode p) => p.Code == _Code).FirstOrDefault();
		if (gangCode != null)
		{
			return true;
		}
		return false;
	}
}
