using System.Collections.Generic;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class TaxAllocations
{
	public List<TaxAllocation> Items { get; set; }

	public TaxAllocations()
	{
	}

	public TaxAllocations(string ShortName)
	{
		string sql = "SELECT [TAXTBL] [Code],RTRIM([DESCRIPTION]) [Name]\r\n                            FROM TAXALLOC   ";
		DataTable table = DatabaseAdapter.GetTable(sql, null, ShortName);
		Items = Infrastructure.DataTableToList<TaxAllocation>(table);
	}

	public bool CheckExists(string _Code)
	{
		TaxAllocation taxAllocation = Items.Where((TaxAllocation p) => p.Code == _Code).FirstOrDefault();
		if (taxAllocation != null)
		{
			return true;
		}
		return false;
	}
}
