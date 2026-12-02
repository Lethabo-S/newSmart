using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using DelvinsmartWebAPI.Data;
using DelvinsmartWebAPI.Extensions;
using DelvinsmartWebAPI.Models.Authentication;
using DelvinsmartWebAPI.Models.Generic;
using DelvinsmartWebAPI.Models.Notification;
using DelvinsmartWebAPI.Repositories;

namespace DelvinsmartWebAPI;

public class Infrastructure
{
	private static InfrastructureRepository _infrastructureRepository = new InfrastructureRepository();

	private static readonly byte[] userBytes = Encoding.ASCII.GetBytes("P@ssW0rD");

	public static DelvinsmartUser GetUser(string ShortName, string UserName, string Password)
	{
		return _infrastructureRepository.GetUser(ShortName, UserName, Password);
	}

	public static DelvinsmartEmployee GetEmployee(string ShortName, string EmpNumber, string EmpCode)
	{
		return _infrastructureRepository.GetEmployee(ShortName, EmpNumber, EmpCode);
	}

	public static List<T> DataTableToList<T>(DataTable dt) where T : new()
	{
		List<T> list = new List<T>();
		foreach (DataRow row in dt.Rows)
		{
			T val = new T();
			foreach (DataColumn column in row.Table.Columns)
			{
				PropertyInfo property = val.GetType().GetProperty(column.ColumnName);
				if (property != null && row[column] != DBNull.Value)
				{
					property.SetValue(val, row[column], null);
				}
			}
			list.Add(val);
		}
		return list;
	}

	public static T DataRowToObject<T>(DataRow dr) where T : new()
	{
		T val = new T();
		foreach (DataColumn column in dr.Table.Columns)
		{
			PropertyInfo property = val.GetType().GetProperty(column.ColumnName);
			if (property != null && dr[column] != DBNull.Value)
			{
				property.SetValue(val, dr[column], null);
			}
		}
		return val;
	}

	public static string GetValueFromClaim(IIdentity UserIdentity, string InType)
	{
		string text = null;
		ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(UserIdentity);
		return (from c in claimsPrincipal.Claims
			where c.Type == InType
			select c.Value).SingleOrDefault();
	}

	public static string EncryptUserPassword(string originalString)
	{
		if (string.IsNullOrEmpty(originalString))
		{
			throw new Exception("The string which needs to be encrypted can not be null.");
		}
		using DES dES = DES.Create();
		using MemoryStream memoryStream = new MemoryStream();
		using CryptoStream cryptoStream = new CryptoStream(memoryStream, dES.CreateEncryptor(userBytes, userBytes), CryptoStreamMode.Write);
		using StreamWriter streamWriter = new StreamWriter(cryptoStream);
		streamWriter.Write(originalString);
		streamWriter.Flush();
		cryptoStream.FlushFinalBlock();
		streamWriter.Flush();
		return Convert.ToBase64String(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
	}

	public static string GetOrgIdFromClaim(IIdentity UserIdentity)
	{
		string valueFromClaim = GetValueFromClaim(UserIdentity, "OrgId");
		if (valueFromClaim == null)
		{
			throw new Exception("Org ID is required in the Authentication Token - Use api/GetUserOrgToken");
		}
		return valueFromClaim;
	}

	public static string GetPayrollIdFromClaim(IIdentity UserIdentity)
	{
		string valueFromClaim = GetValueFromClaim(UserIdentity, "PayrollId");
		if (valueFromClaim == null)
		{
			throw new Exception("PayrollId is required in the Authentication Token - Use api/GetUserPayrollToken");
		}
		return valueFromClaim;
	}

	public static string GetShortNameFromClaim(IIdentity UserIdentity)
	{
		string valueFromClaim = GetValueFromClaim(UserIdentity, "ShortName");
		if (valueFromClaim == null)
		{
			throw new Exception("Shortname is required in the Authentication Token");
		}
		return valueFromClaim;
	}

	public static bool CheckUserAccess(IIdentity UserIdentity, string ShortName, string ControllerName, string MethodName)
	{
		return _infrastructureRepository.CheckUserAccess(UserIdentity, ShortName, ControllerName, MethodName);
	}

	public static bool CheckLockedPayroll(string PayrollId, string ShortName)
	{
		return _infrastructureRepository.CheckLockedPayroll(PayrollId, ShortName);
	}

	public static string CreateTempTable(string TableName, string ShortName, string UserId, string CreateScript)
	{
		TableName = TableName + "_" + ShortName + "_" + UserId + "_" + DateTime.Now.ToString("yyyyMMddHHmmssff");
		string text = "DECLARE @TableName NVARCHAR(100) = '" + TableName + "', @CreateSql NVARCHAR(MAX)\r\n                                IF EXISTS(SELECT [name] FROM SYSOBJECTS WHERE [name] = @TableName AND [xtype] = 'U') \r\n\t                                BEGIN\r\n\t\t                                SET @TableName = @TableName + '_1'\r\n\t                                END ";
		text = text + " SET @CreateSql = '" + CreateScript.Replace("###", "' + @TableName + '") + "'";
		text += " EXECUTE sp_executesql @createSql ";
		text += " SELECT @TableName [TableName] ";
		try
		{
			DataTable table = DatabaseAdapter.GetTable(text, null, "TEMP");
			return table.Rows[0]["TableName"].ToString();
		}
		catch (Exception ex)
		{
			throw new Exception("There was an error creating temp table - " + ex.Message);
		}
	}

	public static bool CreateLogEntry(IIdentity UserIdentity, string LogString)
	{
		return _infrastructureRepository.CreateLogEntry(UserIdentity, LogString);
	}

	public static WebTokenKey GetWebTokenKey()
	{
		return _infrastructureRepository.GetWebTokenKey();
	}

	public static string GetNotificationCode(string userCode, string shortName, long orgId, long payrollId, string ipAddress, string redirect, long theId, string theVal, string theProc)
	{
		return _infrastructureRepository.GetNotificationCode(userCode, shortName, orgId, payrollId, ipAddress, redirect, theId, theVal, theProc);
	}

	public static T HtmlEncodeClass<T>(T source) where T : class, new()
	{
		if (source == null)
		{
			return null;
		}
		T val = new T();
		PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public);
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			if (!propertyInfo.CanRead || !propertyInfo.CanWrite)
			{
				continue;
			}
			object value = propertyInfo.GetValue(source);
			object obj = value;
			if (obj != null)
			{
				if (!(obj is string item))
				{
					if (!(obj is string[] source2))
					{
						if (obj is IList list)
						{
							if (propertyInfo.PropertyType.IsGenericType && propertyInfo.PropertyType.GetGenericTypeDefinition() == typeof(List<>))
							{
								Type type = propertyInfo.PropertyType.GetGenericArguments()[0];
								IList list2 = (IList)Activator.CreateInstance(propertyInfo.PropertyType);
								if (type == typeof(string))
								{
									foreach (object item2 in list)
									{
										list2.Add(((string)item2).AsHtmlEncodedValue());
									}
								}
								else if (type.IsClass)
								{
									MethodInfo methodInfo = typeof(Infrastructure).GetMethod("HtmlEncodeClass").MakeGenericMethod(type);
									foreach (object item3 in list)
									{
										list2.Add(methodInfo.Invoke(null, new object[1] { item3 }));
									}
								}
								propertyInfo.SetValue(val, list2);
								continue;
							}
							if (obj is Array array2 && propertyInfo.PropertyType.IsArray && propertyInfo.PropertyType != typeof(string[]))
							{
								Type elementType = propertyInfo.PropertyType.GetElementType();
								if (elementType != null && elementType.IsClass && elementType != typeof(string))
								{
									Array array3 = Array.CreateInstance(elementType, array2.Length);
									MethodInfo methodInfo2 = typeof(Infrastructure).GetMethod("HtmlEncodeClass").MakeGenericMethod(elementType);
									for (int j = 0; j < array2.Length; j++)
									{
										array3.SetValue(methodInfo2.Invoke(null, new object[1] { array2.GetValue(j) }), j);
									}
									propertyInfo.SetValue(val, array3);
								}
								else
								{
									propertyInfo.SetValue(val, value);
								}
								continue;
							}
						}
						if (value != null && propertyInfo.PropertyType.IsClass && propertyInfo.PropertyType != typeof(string))
						{
							MethodInfo methodInfo3 = typeof(Infrastructure).GetMethod("HtmlEncodeClass").MakeGenericMethod(propertyInfo.PropertyType);
							propertyInfo.SetValue(val, methodInfo3.Invoke(null, new object[1] { value }));
						}
						else
						{
							propertyInfo.SetValue(val, value);
						}
					}
					else
					{
						string[] value2 = source2.Select((string s) => s.AsHtmlEncodedValue()).ToArray();
						propertyInfo.SetValue(val, value2);
					}
				}
				else
				{
					propertyInfo.SetValue(val, item.AsHtmlEncodedValue());
				}
			}
			else
			{
				propertyInfo.SetValue(val, null);
			}
		}
		return val;
	}

	public static string GetUserNameByUserId(string UserId, string ShortName)
	{
		return _infrastructureRepository.GetUserNameByUserId(UserId, ShortName);
	}
}
