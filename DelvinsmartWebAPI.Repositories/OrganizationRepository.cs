using System.Data;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Repositories;

public class OrganizationRepository : IOrganizationRepository
{
	public DataTable GetEIDs()
	{
		string sql = "SELECT RTRIM([EID]) EId,RTRIM([NAME]) [Name],RTRIM([SHORTNAME]) [ShortName] FROM [EORGS] WHERE [EIDDROP] = 1 ORDER BY EID";
		return DatabaseAdapter.GetTable(sql, null, "USERS");
	}

	public DataTable GetOrgs(string shortName)
	{
		string sql = "SELECT BORGID,RTRIM(BORGNAME) [BORGNAME] FROM BORGS ORDER BY BORGID";
		return DatabaseAdapter.GetTable(sql, null, shortName);
	}

	public DataTable GetPayrolls(string shortName)
	{
		string sql = "SELECT [PAYROLLID] [PayrollId],RTRIM([PAYROLLNAME]) [PayrollName],RTRIM([PAYROLLDESC]) [PayrollDesc],[BORGID] [BorgId] FROM [PAYROLLS] ORDER BY BORGID";
		return DatabaseAdapter.GetTable(sql, null, shortName);
	}
}
