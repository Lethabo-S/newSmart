using System.Collections.Generic;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class TerminationCodes
{
	public List<TerminationCode> Items { get; set; }

	public TerminationCodes()
	{
	}

	public TerminationCodes(string ShortName, string PayrollId)
	{
		object[] parms = new object[2] { "@PayrollId", PayrollId };
		string sql = "SELECT CODE [Code],[DESCR] [Name] \r\n                            FROM EMPSTATUSCODES \r\n                            WHERE REGION IN ('Default',(SELECT PRLSPEC FROM PAYROLLS WHERE PAYROLLID = @PayrollID)) AND [CODE] NOT IN ('00','01','17')\r\n                            ORDER BY 1 ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, ShortName);
		Items = Infrastructure.DataTableToList<TerminationCode>(table);
	}

	public bool CheckExists(string _Code)
	{
		TerminationCode terminationCode = Items.Where((TerminationCode p) => p.Code == _Code).FirstOrDefault();
		if (terminationCode != null)
		{
			return true;
		}
		return false;
	}
}
