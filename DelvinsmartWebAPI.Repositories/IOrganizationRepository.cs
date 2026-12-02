using System.Data;

namespace DelvinsmartWebAPI.Repositories;

public interface IOrganizationRepository
{
	DataTable GetEIDs();

	DataTable GetOrgs(string shortName);

	DataTable GetPayrolls(string shortName);
}
