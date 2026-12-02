using System.Collections.Generic;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class Paypoints
{
	public List<Paypoint> Items { get; set; }

	public Paypoints()
	{
	}

	public Paypoints(string ShortName, string PayrollId)
	{
		object[] parms = new object[2] { "@PayrollId", PayrollId };
		string sql = "SELECT RTRIM([PPNUMBER]) [Code],RTRIM([PPDESC]) [Name]  FROM PAYPOINTS \r\n                            WHERE [PAYROLLID] = @PayrollId  ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, ShortName);
		Items = Infrastructure.DataTableToList<Paypoint>(table);
	}

	public bool CheckExists(string _Code)
	{
		Paypoint paypoint = Items.Where((Paypoint p) => p.Code == _Code).FirstOrDefault();
		if (paypoint != null)
		{
			return true;
		}
		return false;
	}
}
