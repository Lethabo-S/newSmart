using System.Collections.Generic;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class EmployeeCountries
{
	public List<EmployeeCountry> Items { get; set; }

	public EmployeeCountries()
	{
	}

	public EmployeeCountries(string ShortName)
	{
		string sql = "SELECT [Code] [Code],[DESCRIPTION] [Name],[PASSPORT] PassportCode\r\n                            FROM EMPLOYEESCOUNTRIES ORDER BY [CODE]  ";
		DataTable table = DatabaseAdapter.GetTable(sql, null, ShortName);
		Items = Infrastructure.DataTableToList<EmployeeCountry>(table);
		Items.Add(new EmployeeCountry
		{
			Code = "0",
			Name = "Blank",
			PassportCode = "Z"
		});
	}

	public bool CheckExists(string _Code)
	{
		EmployeeCountry employeeCountry = Items.Where((EmployeeCountry p) => p.Code == _Code).FirstOrDefault();
		if (employeeCountry != null)
		{
			return true;
		}
		return false;
	}

	public bool CheckPassportCodeExists(string _Code)
	{
		EmployeeCountry employeeCountry = Items.Where((EmployeeCountry p) => p.PassportCode == _Code).FirstOrDefault();
		if (employeeCountry != null)
		{
			return true;
		}
		return false;
	}
}
