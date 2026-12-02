using System.Collections.Generic;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class LedgerCodes
{
	public List<LedgerCode> Items { get; set; }

	public LedgerCodes()
	{
	}

	public LedgerCodes(string ShortName, string Allocation)
	{
		object[] parms = new object[2] { "@Allocation", Allocation };
		string sql = "SELECT LC.[LedgerID] [Id],RTRIM(LC.[LedgerName]) [Name],RTRIM(LC.[LedgerCode]) [Code] \r\n\t\t\t\t\t\tFROM [LEDGERCODES] LC\r\n\t\t\t\t\t\tWHERE [LedgerSummary] = 0 AND [LedgerControl] = 0 and [LedgerStatus] = 0\r\n\t\t\t\t\t\tAND LedgerAlloc = @Allocation\r\n\t\t\t\t\t\tORDER BY [LedgerCode] ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, ShortName);
		Items = Infrastructure.DataTableToList<LedgerCode>(table);
	}

	public bool CheckExists(int? _Id)
	{
		LedgerCode ledgerCode = Items.Where((LedgerCode p) => p.Id == _Id).FirstOrDefault();
		if (ledgerCode != null)
		{
			return true;
		}
		return false;
	}
}
