using System.Collections.Generic;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class RateStamps
{
	public List<RateStamp> Items { get; set; }

	public RateStamps()
	{
	}

	public RateStamps(string ShortName, string PayrollId)
	{
		object[] parms = new object[2] { "@PayrollId", PayrollId };
		string sql = "SELECT [SSCODE] [Code],RTRIM([SSNAME]) [Name]\r\n                            FROM STAMPSETS \r\n                            WHERE [PAYROLLID] = @PayrollId AND IsActive = 1  ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, ShortName);
		Items = Infrastructure.DataTableToList<RateStamp>(table);
		Items.Add(new RateStamp
		{
			Code = "",
			Name = "Blank"
		});
	}

	public bool CheckExists(string _Code)
	{
		RateStamp rateStamp = Items.Where((RateStamp p) => p.Code == _Code).FirstOrDefault();
		if (rateStamp != null)
		{
			return true;
		}
		return false;
	}
}
