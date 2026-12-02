using System.Collections.Generic;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class PlantItems
{
	public List<PlantItemPR> Items { get; set; }

	public PlantItems()
	{
	}

	public PlantItems(string ShortName, string PayrollId)
	{
		object[] parms = new object[2] { "@PayrollId", PayrollId };
		string sql = "SELECT RTRIM(PL.PeNumber) [Code], RTRIM(PL.PeName) [Name]\r\n                    FROM PLANTANDEQ PL\r\n                    INNER JOIN PLANTCATEGORIES PC ON PC.CatID = PL.CatID\r\n                    WHERE PL.BorgID IN (SELECT BORGID FROM PAYROLLS WHERE PAYROLLID = @PayrollId)\r\n\t\t\t\t\tAND PL.[PeStatus] = 0\r\n\t\t\t\t\tORDER BY  PL.PeNumber ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, ShortName);
		Items = Infrastructure.DataTableToList<PlantItemPR>(table);
	}

	public bool CheckExists(string _Code)
	{
		PlantItemPR plantItemPR = Items.Where((PlantItemPR p) => p.Code == _Code).FirstOrDefault();
		if (plantItemPR != null)
		{
			return true;
		}
		return false;
	}
}
