using System.Collections.Generic;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Models.PayrollLookup;

public class Provinces
{
	public List<Province> Items { get; set; }

	public Provinces()
	{
	}

	public Provinces(string ShortName)
	{
		string sql = "SELECT ProvinceId,ProvinceName,[CODE] ProvinceCode FROM PROVINCES ORDER BY ProvinceName  ";
		DataTable table = DatabaseAdapter.GetTable(sql, null, ShortName);
		Items = Infrastructure.DataTableToList<Province>(table);
		Items.Add(new Province
		{
			ProvinceId = -1,
			ProvinceName = "Blank",
			ProvinceCode = ""
		});
	}

	public bool CheckExists(int? _ProvinceId)
	{
		Province province = Items.Where((Province p) => p.ProvinceId == _ProvinceId).FirstOrDefault();
		if (province != null)
		{
			return true;
		}
		return false;
	}
}
