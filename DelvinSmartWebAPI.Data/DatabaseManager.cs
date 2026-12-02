using System.Data.Common;

namespace DelvinsmartWebAPI.Data;

public class DatabaseManager : IDatabaseManager
{
	private string _connectionString = string.Empty;

	private string _dataProvider;

	private string _dbShortName;

	public string ProviderName => _dataProvider;

	public string ConnectionString
	{
		get
		{
			_connectionString = DatabaseManagerHelper.GetEnterpriseConnectionStringFromINI(_dbShortName);
			return _connectionString;
		}
	}

	public string DbShortName
	{
		get
		{
			return _dbShortName;
		}
		set
		{
			_dbShortName = value;
		}
	}

	public DatabaseManager(string connectionString)
		: this()
	{
		_connectionString = connectionString;
	}

	public DatabaseManager(string connectionString, DataProviderType dataProvider)
	{
		_connectionString = connectionString;
		_dataProvider = dataProvider.AsDBProviderTypeString();
	}

	public DatabaseManager()
	{
		_dataProvider = DataProviderType.MicrosoftSqlServer.AsDBProviderTypeString();
	}

	public DbProviderFactory GetDatabaseFactory()
	{
		return DbProviderFactories.GetFactory(_dataProvider);
	}
}
