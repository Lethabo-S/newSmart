using System.Collections.Generic;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class Foremen
{
	public List<Foreman> Items { get; set; }

	public Foremen()
	{
	}

	public Foremen(string ShortName, string PayrollId)
	{
		object[] parms = new object[2] { "@PayrollId", PayrollId };
		string sql = "SELECT [EMPNUMBER] [Code],RTRIM([EMPNAME]) + ' ' + RTRIM([SURNAME]) [Name]\r\n                            FROM EMPLOYEES \r\n                            WHERE [PAYROLLID] = @PayrollId AND [ISFOREMAN] = 1 AND [TERMDATE] IS NULL ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, ShortName);
		Items = Infrastructure.DataTableToList<Foreman>(table);
		Items.Add(new Foreman
		{
			Code = "",
			Name = "Blank"
		});
	}

	public bool CheckExists(string _Code)
	{
		Foreman foreman = Items.Where((Foreman p) => p.Code == _Code).FirstOrDefault();
		if (foreman != null)
		{
			return true;
		}
		return false;
	}
}
