using System.Collections.Generic;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class Activities
{
	public List<Activity> Items { get; set; }

	public Activities()
	{
	}

	public Activities(string ShortName)
	{
		string sql = "SELECT [ActID] [Id],RTRIM([ActName]) [Name],RTRIM([ActNumber]) [Code]\r\n                                FROM [ACTIVITIES] WHERE ACTSTATUS = 0\r\n                    \t\t    ORDER BY [ActNumber] ";
		DataTable table = DatabaseAdapter.GetTable(sql, null, ShortName);
		Items = Infrastructure.DataTableToList<Activity>(table);
	}

	public bool CheckExists(int? _Id)
	{
		Activity activity = Items.Where((Activity p) => p.Id == _Id).FirstOrDefault();
		if (activity != null)
		{
			return true;
		}
		return false;
	}
}
