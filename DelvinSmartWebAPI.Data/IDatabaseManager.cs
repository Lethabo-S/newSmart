using System.Data.Common;

namespace DelvinsmartWebAPI.Data;

public interface IDatabaseManager
{
	string ProviderName { get; }

	string ConnectionString { get; }

	DbProviderFactory GetDatabaseFactory();
}
