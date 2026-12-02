using System;

namespace DelvinsmartWebAPI.Data;

public static class DatabaseManagerHelper
{
	private static readonly Repository repository = new Repository();

	public static string? AsDBProviderTypeString(this DataProviderType dataProvider, string? defaultString = null)
	{
		return dataProvider switch
		{
			DataProviderType.SqlServer => "System.Data.SqlClient", 
			DataProviderType.OleDb => "System.Data.OleDb", 
			DataProviderType.Odbc => "System.Data.Odbc", 
			DataProviderType.MicrosoftSqlServer => "Microsoft.Data.SqlClient", 
			_ => defaultString, 
		};
	}

	[Obsolete("This method is obsolete. Please use the method in the Utils.")]
	public static string GetSessionEnterpriseConnectionString()
	{
		return string.Empty;
	}

	[Obsolete("This method is obsolete. Please use the method in the Utils.")]
	public static string GetEnterpriseApplicationName()
	{
		return string.Empty;
	}

	public static string GetEnterpriseConnectionStringFromINI(string dbShortName)
	{
		string empty = string.Empty;
		return repository.GetConnectionString("BSBS_" + dbShortName);
	}

	public static string GetNewDBConnectionString(string dbServer, string dbName, string userID, string password)
	{
		return "Data Source=" + dbServer + ";Initial Catalog=master;User Id=" + userID + ";Password=" + password;
	}
}
