using System.Collections.Generic;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class EDSets
{
	public List<EDSet> Items { get; set; }

	public EDSets()
	{
	}

	public EDSets(string ShortName, string PayrollId)
	{
		object[] parms = new object[2] { "@PayrollId", PayrollId };
		string sql = "SELECT [EDSHID] [Id],RTRIM([EDSHNAME]) [Name]\r\n                            FROM EDSHEADER \r\n                            WHERE [PAYROLLID] = @PayrollId  ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, ShortName);
		Items = Infrastructure.DataTableToList<EDSet>(table);
		Items.Add(new EDSet
		{
			Id = -1,
			Name = "Blank"
		});
	}

	public bool CheckExists(int? _Id)
	{
		EDSet eDSet = Items.Where((EDSet p) => p.Id == _Id).FirstOrDefault();
		if (eDSet != null)
		{
			return true;
		}
		return false;
	}
}
