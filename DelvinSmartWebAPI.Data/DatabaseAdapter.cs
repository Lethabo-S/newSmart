using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;

namespace DelvinsmartWebAPI.Data;

public static class DatabaseAdapter
{
	private static readonly DatabaseManager dbManager = new DatabaseManager();

	private const string DBDataFileSize = "10MB";

	private const string DBDataFileGrowth = "10%";

	private const string DBLogFileSize = "10MB";

	private const string DBLogFileGrowth = "10%";

	private static Func<SqlDataReader, string> makeColumns = (SqlDataReader reader) => reader["ColumnName"].AsString();

	public static T Read<T>(string sql, Func<SqlDataReader, T> make, object[]? parms = null, string dbShortName = "", int commandTimeout = 60, string connectionString = "")
	{
		if (string.IsNullOrEmpty(connectionString))
		{
			dbManager.DbShortName = dbShortName;
			connectionString = dbManager.ConnectionString;
		}
		using SqlConnection sqlConnection = new SqlConnection();
		sqlConnection.ConnectionString = connectionString;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = sql;
		sqlCommand.CommandTimeout = commandTimeout;
		sqlCommand.SetParameters(parms);
		sqlConnection.Open();
		T result = default;
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			return make(sqlDataReader);
		}
		return result;
	}

	public static void ReadFileToHttpStream(string sql, HttpContext context, object[]? parms = null, string dbShortName = "", int commandTimeout = 60, string connectionString = "")
	{
		if (string.IsNullOrEmpty(connectionString))
		{
			dbManager.DbShortName = dbShortName;
			connectionString = dbManager.ConnectionString;
		}
		using SqlConnection sqlConnection = new SqlConnection();
		sqlConnection.ConnectionString = connectionString;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = sql;
		sqlCommand.CommandTimeout = commandTimeout;
		sqlCommand.SetParameters(parms);
		sqlConnection.Open();
		using SqlDataReader sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SequentialAccess);
		if (sqlDataReader.Read())
		{
			byte[] buffer = new byte[8040];
			long num = 0L;
			long bytes;
			while ((bytes = sqlDataReader.GetBytes(0, num, buffer, 0, 8040)) > 0)
			{
				context.Response.Body.Write(buffer, 0, (int)bytes);
				num += bytes;
			}
			context.Response.Body.Flush();
		}
	}

	public static void ReadFileToStream(string sql, Stream context, object[]? parms = null, string dbShortName = "", int commandTimeout = 60, string connectionString = "")
	{
		if (string.IsNullOrEmpty(connectionString))
		{
			dbManager.DbShortName = dbShortName;
			connectionString = dbManager.ConnectionString;
		}
		using SqlConnection sqlConnection = new SqlConnection();
		sqlConnection.ConnectionString = connectionString;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = sql;
		sqlCommand.CommandTimeout = commandTimeout;
		sqlCommand.SetParameters(parms);
		sqlConnection.Open();
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SequentialAccess);
		if (sqlDataReader.Read())
		{
			int num = 8040;
			byte[] array = new byte[num];
			long num2 = 0L;
			long bytes;
			for (bytes = sqlDataReader.GetBytes(0, num2, array, 0, num); bytes == num; bytes = sqlDataReader.GetBytes(0, num2, array, 0, num))
			{
				context.Write(array, 0, num);
				num2 += num;
			}
			byte[] array2 = new byte[bytes];
			Buffer.BlockCopy(array, 0, array2, 0, bytes.AsInt());
			context.Write(array2, 0, bytes.AsInt());
			context.Position = 0L;
		}
	}

	public static void SreamFileToDatabase(string sqlInitial, string sqlPost, Stream file, object[]? parms = null, string dbShortName = "", int commandTimeout = 60, string connectionString = "")
	{
		if (string.IsNullOrEmpty(connectionString))
		{
			dbManager.DbShortName = dbShortName;
			connectionString = dbManager.ConnectionString;
		}
		int num = 8040;
		BinaryReader binaryReader = new BinaryReader(file);
		binaryReader.BaseStream.Position = 0L;
		byte[] value = binaryReader.ReadBytes(num);
		using SqlConnection sqlConnection = new SqlConnection();
		sqlConnection.ConnectionString = connectionString;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = sqlInitial;
		sqlCommand.CommandTimeout = commandTimeout;
		sqlCommand.SetParameters(parms);
		SqlParameter sqlParameter = sqlCommand.CreateParameter();
		sqlParameter.ParameterName = "@Buffer";
		sqlParameter.Size = num;
		sqlParameter.DbType = DbType.Binary;
		sqlParameter.Value = value;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlConnection.Open();
		sqlCommand.ExecuteNonQuery();
		sqlCommand.CommandText = sqlPost;
		value = binaryReader.ReadBytes(num);
		while (value.Length != 0)
		{
			sqlCommand.Parameters["@Buffer"].Value = value;
			sqlCommand.ExecuteNonQuery();
			value = binaryReader.ReadBytes(num);
		}
		binaryReader.Close();
	}

	public static List<T> ReadList<T>(string sql, Func<SqlDataReader, T> make, object[]? parms = null, string dbShortName = "", int commandTimeout = 60, string connectionString = "")
	{
		if (string.IsNullOrEmpty(connectionString))
		{
			dbManager.DbShortName = dbShortName;
			connectionString = dbManager.ConnectionString;
		}
		using SqlConnection sqlConnection = new SqlConnection();
		sqlConnection.ConnectionString = connectionString;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = sql;
		sqlCommand.CommandTimeout = commandTimeout;
		sqlCommand.SetParameters(parms);
		sqlConnection.Open();
		List<T> list = new List<T>();
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		while (sqlDataReader.Read())
		{
			list.Add(make(sqlDataReader));
		}
		return list;
	}

	public static int GetCount(string sql, object[]? parms = null, string dbShortName = "", int commandTimeout = 60, string connectionString = "")
	{
		if (string.IsNullOrEmpty(connectionString))
		{
			dbManager.DbShortName = dbShortName;
			connectionString = dbManager.ConnectionString;
		}
		return GetScalar(sql, parms, dbShortName, commandTimeout, connectionString).AsInt();
	}

	public static object GetScalar(string sql, object[]? parms = null, string dbShortName = "", int commandTimeout = 60, string connectionString = "")
	{
		if (string.IsNullOrEmpty(connectionString))
		{
			dbManager.DbShortName = dbShortName;
			connectionString = dbManager.ConnectionString;
		}
		using SqlConnection sqlConnection = new SqlConnection();
		sqlConnection.ConnectionString = connectionString;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = sql;
		sqlCommand.CommandTimeout = commandTimeout;
		sqlCommand.SetParameters(parms);
		sqlConnection.Open();
		return sqlCommand.ExecuteScalar();
	}

	public static int Insert(string sql, object[]? parms = null, string dbShortName = "", int commandTimeout = 60, string connectionString = "")
	{
		int num = -1;
		if (string.IsNullOrEmpty(connectionString))
		{
			dbManager.DbShortName = dbShortName;
			connectionString = dbManager.ConnectionString;
		}
		using SqlConnection sqlConnection = new SqlConnection();
		sqlConnection.ConnectionString = connectionString;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.SetParameters(parms);
		sqlCommand.CommandText = sql.AppendIdentitySelect();
		sqlCommand.CommandTimeout = commandTimeout;
		sqlConnection.Open();
		using SqlTransaction sqlTransaction = sqlConnection.BeginTransaction(IsolationLevel.ReadCommitted);
		try
		{
			sqlCommand.Transaction = sqlTransaction;
			if (dbManager.ProviderName == "System.Data.OleDb")
			{
				sqlCommand.ExecuteNonQuery();
				sqlCommand.CommandText = "SELECT @@IDENTITY";
			}
			num = sqlCommand.ExecuteScalar().AsInt();
			sqlTransaction.Commit();
			return num;
		}
		catch
		{
			try
			{
				sqlTransaction.Rollback();
			}
			catch
			{
			}
			throw;
		}
	}

	public static int Update(string sql, object[]? parms = null, string dbShortName = "", int commandTimeout = 60, string connectionString = "")
	{
		int num = 0;
		if (string.IsNullOrEmpty(connectionString))
		{
			dbManager.DbShortName = dbShortName;
			connectionString = dbManager.ConnectionString;
		}
		using SqlConnection sqlConnection = new SqlConnection();
		sqlConnection.ConnectionString = connectionString;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = sql;
	sqlCommand.CommandTimeout = commandTimeout;
		sqlCommand.SetParameters(parms);
		sqlConnection.Open();
		using SqlTransaction sqlTransaction = sqlConnection.BeginTransaction(IsolationLevel.ReadCommitted);
		try
		{
			sqlCommand.Transaction = sqlTransaction;
			num = sqlCommand.ExecuteNonQuery();
			sqlTransaction.Commit();
			return num;
		}
		catch
		{
			sqlTransaction.Rollback();
			throw;
		}
	}

	public static int Delete(string sql, object[]? parms = null, string dbShortName = "", int commandTimeout = 60, string connectionString = "")
	{
		int num = 0;
		if (string.IsNullOrEmpty(connectionString))
		{
			dbManager.DbShortName = dbShortName;
			connectionString = dbManager.ConnectionString;
		}
		return Update(sql, parms, dbShortName, commandTimeout, connectionString);
	}

	public static int ExecuteNonQuery(string sql, object[]? parms = null, string dbShortName = "", int commandTimeout = 60, string connectionString = "")
	{
		int num = 0;
		if (string.IsNullOrEmpty(connectionString))
		{
			dbManager.DbShortName = dbShortName;
			connectionString = dbManager.ConnectionString;
		}
		return Update(sql, parms, dbShortName, commandTimeout, connectionString);
	}

	public static List<string> GetColumns(string tableName, string dbShortName = "", int commandTimeout = 60, string connectionString = "")
	{
		if (string.IsNullOrEmpty(connectionString))
		{
			dbManager.DbShortName = dbShortName;
			connectionString = dbManager.ConnectionString;
		}
		string sql = "SELECT column_name ColumnName \r\n                        FROM information_schema.columns \r\n                        WHERE table_name = @tableName ";
		object[] parms = new object[2] { "@tableName", tableName };
		return ReadList(sql, makeColumns, parms, dbShortName, commandTimeout, connectionString);
	}

	public static void CreateAlterColumn(string tableName, string columnName, string columnType, string columnSize, string columnDefault, bool isNullable, string isPrimaryKey, bool isIdentity, bool removeIndex, string dbShortName = "", int commandTimeout = 60, string connectionString = "")
	{
		StringBuilder stringDelviner = new StringBuilder();
		tableName = tableName.Trim();
		columnName = columnName.Trim();
		columnType = columnType.Trim();
		columnSize = columnSize.Trim();
		columnDefault = columnDefault.Trim();
		if (columnDefault == "sq")
		{
			columnDefault = "''";
		}
		if (columnDefault != "" && columnDefault.IndexOf("'") == -1 && columnDefault.ToUpper().IndexOf("GETDATE") == -1 && columnDefault.ToUpper().IndexOf("SYSTEM_USER") == -1 && (!decimal.TryParse(columnDefault, out var _) || (!(columnType.ToUpper() == "MONEY") && !(columnType.ToUpper() == "INT") && !(columnType.ToUpper() == "DECIMAL") && !(columnType.ToUpper() == "FLOAT"))))
		{
			columnDefault = "N'" + columnDefault + "' ";
		}
		stringDelviner.Append("  declare @constraint nvarchar(250) ");
		stringDelviner.Append("if not exists (select [NAME] from sysobjects where id = object_id(N'[" + tableName + "]') and OBJECTPROPERTY(id, N'IsTable') = 1) ");
		stringDelviner.Append("BEGIN ");
		stringDelviner.Append(" CREATE TABLE [dbo].[" + tableName + "] ( ");
		stringDelviner.Append(" [" + columnName + "] [" + columnType + "] ");
		if (columnSize != "")
		{
			stringDelviner.Append(" (" + columnSize + ") ");
		}
		if (columnType.ToLower().IndexOf("char") >= 0 || columnType.ToLower().IndexOf("text") >= 0)
		{
			stringDelviner.Append(" COLLATE SQL_Latin1_General_CP1_CI_AS ");
		}
		if (isNullable)
		{
			stringDelviner.Append(" NULL ");
		}
		else
		{
			stringDelviner.Append(" NOT NULL ");
		}
		if (isIdentity)
		{
			stringDelviner.Append(" IDENTITY (1, 1) ");
		}
		if (columnDefault != "")
		{
			stringDelviner.Append(" CONSTRAINT [DF_" + tableName + "_" + columnName + "] DEFAULT (" + columnDefault + ") ");
		}
		stringDelviner.Append(" ) ");
		if (isPrimaryKey.IndexOf(",") >= 0)
		{
			stringDelviner.Append("  ALTER TABLE [" + tableName + "] ADD CONSTRAINT [PK_" + tableName + "] PRIMARY KEY CLUSTERED(" + isPrimaryKey + ") ");
		}
		else if (bool.Parse(isPrimaryKey))
		{
			stringDelviner.Append("  ALTER TABLE [" + tableName + "] ADD CONSTRAINT [PK_" + tableName + "] PRIMARY KEY CLUSTERED(" + columnName + ") ");
		}
		stringDelviner.Append("END ");
		stringDelviner.Append("ELSE ");
		stringDelviner.Append("BEGIN ");
		stringDelviner.Append(" if exists( ");
		stringDelviner.Append("  select systypes.name ");
		stringDelviner.Append("  from sysobjects ");
		stringDelviner.Append("  inner join syscolumns ON sysobjects.id = syscolumns.id inner join systypes ");
		stringDelviner.Append("  on systypes.xtype = syscolumns.xtype and systypes.type = syscolumns.type and systypes.xusertype = syscolumns.xusertype ");
		stringDelviner.Append("  where OBJECTPROPERTY(sysobjects.id, N'IsUserTable') = 1 ");
		stringDelviner.Append("  and syscolumns.name = N'" + columnName + "' ");
		stringDelviner.Append("  and syscolumns.id = object_id(N'[" + tableName + "]') ");
		stringDelviner.Append("  and systypes.name like '%text%' ");
		stringDelviner.Append(" ) ");
		stringDelviner.Append(" and ");
		stringDelviner.Append(" (SELECT COUNT(*) AS ROWS FROM [dbo].[" + tableName + "]) = 0 ");
		stringDelviner.Append(" begin ");
		stringDelviner.Append("  set @constraint = '' ");
		stringDelviner.Append("  SELECT @constraint = SYSOBJECTS.NAME FROM SYSOBJECTS LEFT OUTER JOIN SYSCOLUMNS ON SYSOBJECTS.ID = SYSCOLUMNS.CDEFAULT ");
		stringDelviner.Append("  WHERE PARENT_OBJ = OBJECT_ID(N'" + tableName + "') AND SYSOBJECTS.TYPE = 'D' AND SYSCOLUMNS.NAME = N'" + columnName + "' ");
		stringDelviner.Append("  if (@constraint) <> '' ");
		stringDelviner.Append("  begin ");
		stringDelviner.Append("   exec('ALTER TABLE [dbo].[" + tableName + "] DROP CONSTRAINT [' + @constraint + ']') ");
		stringDelviner.Append("  end ");
		stringDelviner.Append("  ALTER TABLE [dbo].[" + tableName + "] DROP COLUMN [" + columnName + "] ");
		stringDelviner.Append(" end ");
		stringDelviner.Append(" if not exists(select [name] from syscolumns where name = N'" + columnName + "' and id = object_id(N'[" + tableName + "]')) ");
		stringDelviner.Append(" begin ");
		stringDelviner.Append("  ALTER TABLE [" + tableName + "] ADD [" + columnName + "] [" + columnType + "] ");
		if (columnSize != "")
		{
			stringDelviner.Append("  (" + columnSize + ") ");
		}
		if (columnType.ToLower().IndexOf("char") >= 0 || columnType.ToLower().IndexOf("text") >= 0)
		{
			stringDelviner.Append("  COLLATE SQL_Latin1_General_CP1_CI_AS ");
		}
		if (isNullable)
		{
			stringDelviner.Append("  NULL ");
		}
		else
		{
			stringDelviner.Append("  NOT NULL ");
		}
		if (isIdentity)
		{
			stringDelviner.Append(" IDENTITY (1, 1) ");
		}
		if (columnDefault != "")
		{
			stringDelviner.Append("  CONSTRAINT [DF_" + tableName + "_" + columnName + "] DEFAULT (" + columnDefault + ") ");
		}
		if (isPrimaryKey.IndexOf(",") >= 0)
		{
			stringDelviner.Append("  set @constraint = '' ");
			stringDelviner.Append("  SELECT @constraint = SYSOBJECTS.NAME FROM SYSOBJECTS LEFT OUTER JOIN SYSCOLUMNS ON SYSOBJECTS.ID = SYSCOLUMNS.CDEFAULT ");
			stringDelviner.Append("  WHERE PARENT_OBJ = OBJECT_ID(N'" + tableName + "') AND SYSOBJECTS.TYPE = 'K' ");
			stringDelviner.Append("  if (@constraint) <> '' ");
			stringDelviner.Append("  begin ");
			stringDelviner.Append("   exec('ALTER TABLE [dbo].[" + tableName + "] DROP CONSTRAINT [' + @constraint + ']') ");
			stringDelviner.Append("  end ");
			stringDelviner.Append("  ALTER TABLE [" + tableName + "] ADD CONSTRAINT [PK_" + tableName + "] PRIMARY KEY CLUSTERED(" + isPrimaryKey + ") ");
		}
		else if (bool.Parse(isPrimaryKey))
		{
			stringDelviner.Append("  set @constraint = '' ");
			stringDelviner.Append("  SELECT @constraint = SYSOBJECTS.NAME FROM SYSOBJECTS LEFT OUTER JOIN SYSCOLUMNS ON SYSOBJECTS.ID = SYSCOLUMNS.CDEFAULT ");
			stringDelviner.Append("  WHERE PARENT_OBJ = OBJECT_ID(N'" + tableName + "') AND SYSOBJECTS.TYPE = 'K' ");
			stringDelviner.Append("  if (@constraint) <> '' ");
			stringDelviner.Append("  begin ");
			stringDelviner.Append("   exec('ALTER TABLE [dbo].[" + tableName + "] DROP CONSTRAINT [' + @constraint + ']') ");
			stringDelviner.Append("  end ");
			stringDelviner.Append("  ALTER TABLE [" + tableName + "] ADD CONSTRAINT [PK_" + tableName + "] PRIMARY KEY CLUSTERED(" + columnName + ") ");
		}
		stringDelviner.Append(" end ");
		if (columnType.ToUpper() != "IMAGE" && columnType.ToUpper() != "TEXT" && columnType.ToUpper() != "NTEXT")
		{
			stringDelviner.Append(" else ");
			stringDelviner.Append(" begin ");
			stringDelviner.Append("  if isnull((select systypes.name from sysobjects inner join syscolumns ON sysobjects.id = syscolumns.id inner join systypes on systypes.xtype = syscolumns.xtype and systypes.type = syscolumns.type ");
			stringDelviner.Append("  and systypes.xusertype = syscolumns.xusertype ");
			stringDelviner.Append("  where OBJECTPROPERTY(sysobjects.id, N'IsUserTable') = 1 and syscolumns.name = N'" + columnName + "' and syscolumns.id = object_id(N'[" + tableName + "]') ");
			stringDelviner.Append("  and cast(syscolumns.prec as nvarchar(55))+ case when syscolumns.scale is null then '' else ', ' + cast(syscolumns.scale as nvarchar(55)) end = N'" + ((columnType.ToLower() == "bit") ? "1" : columnSize) + "' ");
			stringDelviner.Append("  and isnull(syscolumns.collation, 'SQL_Latin1_General_CP1_CI_AS') = 'SQL_Latin1_General_CP1_CI_AS' ");
			stringDelviner.Append(" and systypes.name = N'" + columnType + "' ) ");
			stringDelviner.Append("  ,'') <> N'" + columnType + "' ");
			if (isPrimaryKey.ToUpper() != "FALSE")
			{
				stringDelviner.Append("OR NOT EXISTS (select * FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE WHERE OBJECTPROPERTY(OBJECT_ID(CONSTRAINT_NAME), 'IsPrimaryKey') = 1 and table_name = '" + tableName + "' and column_name = '" + columnName + "') ");
			}
			stringDelviner.Append("  begin ");
			stringDelviner.Append("   set @constraint = '' ");
			stringDelviner.Append("   SELECT @constraint = SYSOBJECTS.NAME FROM SYSOBJECTS LEFT OUTER JOIN SYSCOLUMNS ON SYSOBJECTS.ID = SYSCOLUMNS.CDEFAULT ");
			stringDelviner.Append("   WHERE PARENT_OBJ = OBJECT_ID(N'" + tableName + "') AND SYSOBJECTS.TYPE = 'D' AND SYSCOLUMNS.NAME = N'" + columnName + "' ");
			stringDelviner.Append("   if (@constraint) <> '' ");
			stringDelviner.Append("   begin ");
			stringDelviner.Append("    exec('ALTER TABLE [dbo].[" + tableName + "] DROP CONSTRAINT [' + @constraint + ']') ");
			stringDelviner.Append("   end ");
			if (columnDefault != "")
			{
				stringDelviner.Append("   IF(SELECT ISNULLABLE FROM SYSCOLUMNS WHERE NAME = N'" + columnName + "' AND ID = OBJECT_ID(N'[" + tableName + "]')) = 1 ");
				stringDelviner.Append("  AND N'" + (isNullable ? "NULL" : "NOT NULL") + "' = 'NOT NULL' ");
				stringDelviner.Append("  BEGIN ");
				stringDelviner.Append("  exec(' ");
				stringDelviner.Append("  \tIF EXISTS(SELECT * FROM [" + tableName + "] WHERE [" + columnName + "] IS NULL) ");
				stringDelviner.Append("  \tBEGIN ");
				if (columnDefault.IndexOf("'") == -1)
				{
					stringDelviner.Append("  \t\tUPDATE [" + tableName + "] SET [" + columnName + "] = " + columnDefault + " WHERE [" + columnName + "] IS NULL ");
				}
				else
				{
					stringDelviner.Append("  \t\tUPDATE [" + tableName + "] SET [" + columnName + "] = N''" + columnDefault.Replace("N'", "").Replace("'", "") + "'' WHERE [" + columnName + "] IS NULL ");
				}
				stringDelviner.Append("  \tEND ");
				stringDelviner.Append("  ') ");
				stringDelviner.Append("  END ");
			}
			if (removeIndex)
			{
				stringDelviner.Append("  \tdeclare @tableName nvarchar(100) ");
				stringDelviner.Append("  \tdeclare @columnName nvarchar(100) ");
				stringDelviner.Append("  \tdeclare @indexName nvarchar(255) ");
				stringDelviner.Append("  \tset @tableName = N'" + tableName + "' ");
				stringDelviner.Append("  \tset @columnName = N'" + columnName + "' ");
				stringDelviner.Append("  \tDECLARE Index_Cursor CURSOR FOR ");
				stringDelviner.Append("  \tSELECT si.name as IndexName ");
				stringDelviner.Append("  \tFROM sysindexes as si ");
				stringDelviner.Append("  \tLEFT JOIN sysobjects as so on so.id = si.id ");
				stringDelviner.Append("  \tWHERE indid > 0 /*omit the default heap*/ ");
				stringDelviner.Append("  \tand OBJECTPROPERTY(si.id,'IsMsShipped') = 0 /*omit system tables*/ ");
				stringDelviner.Append("  \tand indid < 255 and si.status & 64 = 0 ");
				stringDelviner.Append("  \tand not (OBJECT_NAME(si.id)='sysdiagrams') /*omit sysdiagrams*/ ");
				stringDelviner.Append("  \tand OBJECT_NAME(si.id) = @tableName ");
				stringDelviner.Append("  \tand si.name like 'IX_%' ");
				stringDelviner.Append("  \tand ( ");
				stringDelviner.Append("  \t\tINDEX_COL(OBJECT_NAME(si.id),indid,1) = @columnName ");
				stringDelviner.Append("  \t\tOR INDEX_COL(OBJECT_NAME(si.id),indid,2) = @columnName ");
				stringDelviner.Append("  \t\tOR INDEX_COL(OBJECT_NAME(si.id),indid,3) = @columnName ");
				stringDelviner.Append("  \t\tOR INDEX_COL(OBJECT_NAME(si.id),indid,4) = @columnName ");
				stringDelviner.Append("  \t\tOR INDEX_COL(OBJECT_NAME(si.id),indid,5) = @columnName ");
				stringDelviner.Append("  \t\tOR INDEX_COL(OBJECT_NAME(si.id),indid,6) = @columnName ");
				stringDelviner.Append("  \t\tOR INDEX_COL(OBJECT_NAME(si.id),indid,7) = @columnName ");
				stringDelviner.Append("  \t\tOR INDEX_COL(OBJECT_NAME(si.id),indid,8) = @columnName ");
				stringDelviner.Append("  \t\tOR INDEX_COL(OBJECT_NAME(si.id),indid,9) = @columnName ");
				stringDelviner.Append("  \t\tOR INDEX_COL(OBJECT_NAME(si.id),indid,10) = @columnName ");
				stringDelviner.Append("  \t) ");
				stringDelviner.Append("  \tOPEN Index_Cursor ");
				stringDelviner.Append("  \tFETCH NEXT FROM Index_Cursor into @indexName ");
				stringDelviner.Append("  \tWHILE @@FETCH_STATUS = 0 ");
				stringDelviner.Append("  \tBEGIN ");
				stringDelviner.Append("  \t\texec('drop index '+ @tableName +'.'+ @indexName +'') ");
				stringDelviner.Append("  \t\tFETCH NEXT FROM Index_Cursor into @indexName ");
				stringDelviner.Append("  \tEND ");
				stringDelviner.Append("  \tCLOSE Index_Cursor ");
				stringDelviner.Append("  \tDEALLOCATE Index_Cursor ");
			}
			stringDelviner.Append("  ALTER TABLE [" + tableName + "] ");
			stringDelviner.Append("  ALTER COLUMN [" + columnName + "] [" + columnType + "] ");
			if (columnSize != "")
			{
				stringDelviner.Append("   (" + columnSize + ") ");
			}
			if (columnType.ToLower().IndexOf("char") >= 0 || columnType.ToLower().IndexOf("text") >= 0)
			{
				stringDelviner.Append("   COLLATE SQL_Latin1_General_CP1_CI_AS ");
			}
			if (isNullable)
			{
				stringDelviner.Append("   NULL ");
			}
			else
			{
				stringDelviner.Append("   NOT NULL ");
			}
			if (columnDefault != "")
			{
				stringDelviner.Append("   set @constraint = '' ");
				stringDelviner.Append("   SELECT @constraint = SYSOBJECTS.NAME FROM SYSOBJECTS LEFT OUTER JOIN SYSCOLUMNS ON SYSOBJECTS.ID = SYSCOLUMNS.CDEFAULT ");
				stringDelviner.Append("   WHERE PARENT_OBJ = OBJECT_ID(N'" + tableName + "') AND SYSOBJECTS.TYPE = 'D' AND SYSCOLUMNS.NAME = N'" + columnName + "' ");
				stringDelviner.Append("   if (@constraint) <> '' ");
				stringDelviner.Append("   begin ");
				stringDelviner.Append("    exec('ALTER TABLE [dbo].[" + tableName + "] DROP CONSTRAINT [' + @constraint + ']') ");
				stringDelviner.Append("   end ");
				stringDelviner.Append("   ALTER TABLE [" + tableName + "] ");
				stringDelviner.Append("   ADD CONSTRAINT [DF_" + tableName + "_" + columnName + "] DEFAULT (" + columnDefault + ") FOR [" + columnName + "] ");
			}
			stringDelviner.Append("  end ");
			if (isPrimaryKey.ToLower().IndexOf(",") >= 0)
			{
				stringDelviner.Append("  IF NOT EXISTS (select * FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE WHERE OBJECTPROPERTY(OBJECT_ID(CONSTRAINT_NAME), 'IsPrimaryKey') = 1 and table_name = '" + tableName + "' and column_name = '" + columnName + "') ");
				stringDelviner.Append("  BEGIN ");
				stringDelviner.Append("   ALTER TABLE [" + tableName + "] ADD CONSTRAINT [PK_" + tableName + "] PRIMARY KEY CLUSTERED(" + isPrimaryKey + ") ");
				stringDelviner.Append("  END ");
			}
			else if (bool.Parse(isPrimaryKey))
			{
				stringDelviner.Append("  IF NOT EXISTS (select * FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE WHERE OBJECTPROPERTY(OBJECT_ID(CONSTRAINT_NAME), 'IsPrimaryKey') = 1 and table_name = '" + tableName + "') ");
				stringDelviner.Append("  BEGIN ");
				stringDelviner.Append("     ALTER TABLE [" + tableName + "] ADD CONSTRAINT [PK_" + tableName + "] PRIMARY KEY CLUSTERED(" + columnName + ") ");
				stringDelviner.Append("  END ");
			}
			stringDelviner.Append(" end ");
		}
		stringDelviner.Append("END ");
		ExecuteNonQuery(stringDelviner.ToString(), null, dbShortName, commandTimeout, connectionString);
	}

	public static void CreateDatabase(string dbServer, string userID, string password, string dataFilePath, string logFilePath, string dbShortName = "", int commandTimeout = 120)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		dbManager.DbShortName = "master";
		empty = DatabaseManagerHelper.GetNewDBConnectionString(dbServer, "BSBS_" + dbShortName, userID, password);
		empty2 = "BSBS_" + dbShortName;
		empty3 = string.Format("\r\n                    CREATE DATABASE {0} ON PRIMARY \r\n                        (NAME = {0},\r\n                        FILENAME = '{1}',\r\n                        SIZE = {2}, \r\n                        FILEGROWTH = {3}) \r\n                        LOG ON (NAME = {0}_log, \r\n                        FILENAME = '{4}', \r\n                        SIZE = {5}, \r\n                        FILEGROWTH = {6}) ", empty2, Path.Combine(dataFilePath, empty2 + ".mdf"), "10MB", "10%", Path.Combine(logFilePath, empty2 + "_log.mdf"), "10MB", "10%");
		using SqlConnection sqlConnection = new SqlConnection();
		sqlConnection.ConnectionString = empty;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = empty3;
		sqlCommand.CommandTimeout = commandTimeout;
		sqlConnection.Open();
		sqlCommand.ExecuteNonQuery();
		ConfigureNewDatabase(sqlCommand, empty2);
	}

	private static void ConfigureNewDatabase(SqlCommand command, string dbName, int commandTimeout = 60)
	{
		string empty = string.Empty;
		dbManager.DbShortName = "master";
		string commandText = string.Format("ALTER DATABASE [{0}] SET RECOVERY SIMPLE \r\n                                    ALTER DATABASE [{0}] SET MULTI_USER \r\n                                    ALTER DATABASE [{0}] SET PAGE_VERIFY CHECKSUM \r\n                                    ALTER DATABASE [{0}] COLLATE SQL_Latin1_General_CP1_CI_AS", dbName);
		command.CommandTimeout = commandTimeout;
		command.CommandText = commandText;
		command.ExecuteNonQuery();
	}

	public static DataSet GetDataSet(string sql, object[]? parms = null, string dbShortName = "", int commandTimeout = 60, string connectionString = "")
	{
		if (string.IsNullOrEmpty(connectionString))
		{
			dbManager.DbShortName = dbShortName;
			connectionString = dbManager.ConnectionString;
		}
		using SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		using SqlConnection sqlConnection = new SqlConnection();
		sqlConnection.ConnectionString = connectionString;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandTimeout = commandTimeout;
		sqlDataAdapter.SelectCommand = sqlCommand;
		sqlDataAdapter.SelectCommand.CommandText = sql;
		sqlDataAdapter.SelectCommand.Connection = sqlConnection;
		sqlDataAdapter.SelectCommand.SetParameters(parms);
		DataSet dataSet = new DataSet();
		sqlDataAdapter.Fill(dataSet);
		dataSet.EnforceConstraints = false;
		return dataSet;
	}

	public static DataTable GetTable(string sql, object[]? parms = null, string dbShortName = "", int commandTimeout = 60, string connectionString = "")
	{
		if (string.IsNullOrEmpty(connectionString))
		{
			dbManager.DbShortName = dbShortName;
			connectionString = dbManager.ConnectionString;
		}
		using SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		using SqlConnection sqlConnection = new SqlConnection();
		sqlConnection.ConnectionString = connectionString;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandTimeout = commandTimeout;
		sqlDataAdapter.SelectCommand = sqlCommand;
		sqlDataAdapter.SelectCommand.CommandText = sql;
		sqlDataAdapter.SelectCommand.Connection = sqlConnection;
		sqlDataAdapter.SelectCommand.SetParameters(parms);
		DataTable dataTable = new DataTable();
		dataTable.BeginLoadData();
		sqlDataAdapter.Fill(dataTable);
		dataTable.EndLoadData();
		return dataTable;
	}

	private static string AppendIdentitySelect(this string sql)
	{
		return dbManager.ProviderName switch
		{
			"System.Data.OleDb" => sql, 
			"System.Data.SqlClient" => sql + ";SELECT SCOPE_IDENTITY()", 
			"System.Data.Odbc" => sql, 
			_ => sql + ";SELECT @@IDENTITY", 
		};
	}

	private static void SetParameters(this SqlCommand command, object[] parms)
	{
		if (parms == null || parms.Length == 0)
		{
			return;
		}
		for (int i = 0; i < parms.Length; i += 2)
		{
			string parameterName = parms[i].ToString();
			if (parms[i + 1] is string && (string)parms[i + 1] == string.Empty)
			{
				parms[i + 1] = null;
			}
			object value = parms[i + 1] ?? DBNull.Value;
			SqlParameter sqlParameter = command.CreateParameter();
			sqlParameter.ParameterName = parameterName;
			sqlParameter.Value = value;
			command.Parameters.Add(sqlParameter);
		}
	}

	public static void SetColumnsOrder(this DataTable table, params string[] columnNames)
	{
		int num = 0;
		foreach (string name in columnNames)
		{
			table.Columns[name].SetOrdinal(num);
			num++;
		}
	}

	public static void SetColumnIndex(this DataTable table, string columnName, int columnIndexToSet)
	{
		table.Columns[columnName].SetOrdinal(columnIndexToSet);
	}
}
