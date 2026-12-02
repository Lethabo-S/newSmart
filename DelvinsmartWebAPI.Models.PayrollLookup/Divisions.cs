using System.Collections.Generic;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class Divisions
{
	public List<Division> Items { get; set; }

	public Divisions()
	{
	}

	public Divisions(string ShortName, string PayrollId)
	{
		object[] parms = new object[2] { "@PayrollId", PayrollId };
		string sql = "SELECT DivId [Id],RTRIM(DivName) [Name], RTRIM(DIVCODE) [Code]  FROM DIVISIONS \r\n\t\t\t\t\t\t\tWHERE DIVSTATUS = 0 AND BorgID IN (SELECT BORGID FROM PAYROLLS WHERE PAYROLLID = @PayrollId)\r\n\t\t\t\t\t\t\tORDER BY DivName ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, ShortName);
		Items = Infrastructure.DataTableToList<Division>(table);
	}

	public bool CheckExists(int? _Id)
	{
		Division division = Items.Where((Division p) => p.Id == _Id).FirstOrDefault();
		if (division != null)
		{
			return true;
		}
		return false;
	}
}
