using System.Collections.Generic;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class Contracts
{
	public List<Contract> Items { get; set; }

	public List<GetAllContracts> AllItems { get; set; }

	public Contracts()
	{
	}

	public Contracts(string ShortName, string PayrollId)
	{
		object[] parms = new object[2] { "@PayrollId", PayrollId };
		string sql = "SELECT  C.[CONTRID] [Id],RTRIM(C.[CONTRNAME]) [Name] ,C.[CONTRNUMBER] [Code]\r\n                                FROM [CONTRACTS] C \r\n                                INNER JOIN [PROJECTS] P ON P.PROJID = C.PROJID\r\n                                WHERE P.BORGID IN (SELECT BORGID FROM PAYROLLS WHERE PAYROLLID = @PayrollId)\r\n                                ORDER BY C.[CONTRNUMBER] ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, ShortName);
		Items = Infrastructure.DataTableToList<Contract>(table);
	}

	public bool CheckExists(int? _Id)
	{
		Contract contract = Items.Where((Contract p) => p.Id == _Id).FirstOrDefault();
		if (contract != null)
		{
			return true;
		}
		return false;
	}
}
