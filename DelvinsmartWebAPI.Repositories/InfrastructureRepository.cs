using System;
using System.Data;
using System.Security.Principal;
using DelvinsmartWebAPI.Data;
using DelvinsmartWebAPI.Models.Authentication;
using DelvinsmartWebAPI.Models.Generic;
using DelvinsmartWebAPI.Models.Notification;

namespace DelvinsmartWebAPI.Repositories;

public class InfrastructureRepository : IInfrastructureRepository
{
	public bool CheckLockedPayroll(string PayrollId, string ShortName)
	{
		bool flag = false;
		object[] parms = new object[2] { "@PayrollId", PayrollId };
		string sql = "SELECT ISNULL(WEBAPIDISABLED,0) WEBAPIDISABLED FROM PAYROLLS WHERE PAYROLLID = @PayrollID";
		try
		{
			DataTable table = DatabaseAdapter.GetTable(sql, parms, ShortName);
			if (table.Rows.Count != 0 && Convert.ToBoolean(table.Rows[0]["WEBAPIDISABLED"]))
			{
				flag = true;
			}
		}
		catch (Exception)
		{
		}
		if (flag)
		{
			throw new Exception("Updates blocked by Payroll.");
		}
		return false;
	}

	public bool CheckUserAccess(IIdentity UserIdentity, string ShortName, string ControllerName, string MethodName)
	{
		string valueFromClaim = Infrastructure.GetValueFromClaim(UserIdentity, "UserId");
		object[] parms = new object[6] { "@UserId", valueFromClaim, "@ControllerName", ControllerName, "@MethodName", MethodName };
		string sql = "SELECT HasAccess FROM APIAccessRights WHERE UserId = @UserId AND ControllerName = @ControllerName AND MethodName = @MethodName";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, ShortName);
		bool flag = false;
		if (table.Rows.Count != 0)
		{
			flag = (bool)table.Rows[0]["HasAccess"];
		}
		if (!flag)
		{
			throw new Exception("This user account does not have access to this method. Allocate rights in Delvinsmart.");
		}
		return flag;
	}

	public bool CreateLogEntry(IIdentity UserIdentity, string LogString)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(UserIdentity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(UserIdentity, "OrgId");
		string valueFromClaim2 = Infrastructure.GetValueFromClaim(UserIdentity, "PayrollId");
		string valueFromClaim3 = Infrastructure.GetValueFromClaim(UserIdentity, "UserId");
		valueFromClaim = ((valueFromClaim == null) ? "-1" : valueFromClaim);
		valueFromClaim2 = ((valueFromClaim2 == null) ? "-1" : valueFromClaim2);
		object[] parms = new object[8]
		{
			"@LogString",
			"Web API" + LogString,
			"@UserID",
			valueFromClaim3,
			"@PayrollId",
			valueFromClaim2,
			"@OrgId",
			valueFromClaim
		};
		string sql = "INSERT INTO LOG (LOGDATE,LOGACTION,LOGUSERID,PAYROLLID,LOGBORGID) values (\r\n                               GetDate(),@LogString,@UserID,@PayrollId,@OrgId)";
		try
		{
			int num = DatabaseAdapter.ExecuteNonQuery(sql, parms, shortNameFromClaim);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public string CreateTempTable(string TableName, string ShortName, string UserId, string CreateScript)
	{
		TableName = TableName + "_" + ShortName + "_" + UserId + "_" + DateTime.Now.ToString("yyyyMMddHHmmssff");
		string text = "DECLARE @TableName NVARCHAR(100) = '" + TableName + "', @CreateSql NVARCHAR(MAX)\r\n                                IF EXISTS(SELECT [name] FROM SYSOBJECTS WHERE [name] = @TableName AND [xtype] = 'U') \r\n                                    BEGIN\r\n                                        SET @TableName = @TableName + '_1'\r\n                                    END ";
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

	public DelvinsmartEmployee GetEmployee(string ShortName, string EmpNumber, string EmpCode)
	{
		object[] parms = new object[2] { "@ShortName", ShortName };
		string text = "";
		string sql = "SELECT RTRIM([EID]) EId FROM [EORGS] WHERE [EIDDROP] = 1 AND RTRIM([SHORTNAME]) = @ShortName";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, "USERS");
		if (table.Rows.Count == 0)
		{
			throw new Exception("Shortname supplied is not valid");
		}
		text = table.Rows[0]["EId"].ToString();
		DelvinsmartEmployee delvinsmartEmployee = new DelvinsmartEmployee();
		object[] parms2 = new object[4] { "@EmpNumber", EmpNumber, "@EmpCode", EmpCode };
		sql = "\r\n                    SELECT E.EMPID EmpId, RTRIM(E.EMPNAME) [EmpName], RTRIM(E.EMAIL) [Email]\r\n\t                    FROM EMPLOYEES E\r\n\t                    INNER JOIN NOTIFICATIONEMPCODE C on E.EMPID = C.EMPID\r\n\t                    WHERE E.EMPNUMBER = @EmpNumber\r\n\t                    AND C.EMPCODE = SUBSTRING(@empCode, 4, LEN(@empCode) - 3)\r\n\t                    AND C.ACTIVE = 1\r\n                        AND C.TODATE >= getDate()\r\n                ";
		DataTable table2 = DatabaseAdapter.GetTable(sql, parms2, ShortName);
		if (table2.Rows.Count != 0)
		{
			delvinsmartEmployee.EmpId = int.Parse(table2.Rows[0]["EmpId"].ToString());
			delvinsmartEmployee.EmpName = table2.Rows[0]["EmpName"].ToString();
			delvinsmartEmployee.Email = table2.Rows[0]["Email"].ToString();
			delvinsmartEmployee.EID = text;
		}
		return delvinsmartEmployee;
	}

	public string GetNotificationCode(string userCode, string shortName, long orgId, long payrollId, string ipAddress, string redirect, long theId, string theVal, string theProc)
	{
		string text = "";
		object[] parms = new object[16]
		{
			"@userCode", userCode, "@payrollid", payrollId, "@orgid", orgId, "@ipaddress", ipAddress, "@redirect", redirect,
			"@theId", theId, "@theVal", theVal, "@theProc", theProc
		};
		string sql = "\r\n                    declare @guid nvarchar(255)\r\n                    declare @userid int\r\n                    declare @empid int\r\n\r\n                    set @guid = newid()\r\n\r\n                    select @userid = USERID,\r\n                    @empid = EMPID\r\n                    from NOTIFICATIONUSERCODE                    \r\n                    where USERCODE = @userCode\r\n                    and ACTIVE = 1\r\n\r\n                    DELETE FROM WEBTOKENVALUES WHERE DATEDIFF(HOUR, SYSDATE, getDate()) > 1\r\n\r\n                    INSERT INTO WEBTOKENVALUES (USERCODE, USERID, ORGID, EMPID, PAYROLLID, \r\n                        IPADDRESS, REDIRECT, NOTIFICATIONCODE, THEID, THEVAL,\r\n                        [PROC]\r\n                    )\r\n                    select isnull(@userCode, -1), isnull(@userid, -1), isnull(@orgid, -1), isnull(@empid, -1), isnull(@payrollid, -1), \r\n                        isnull(@ipaddress, ''), isnull(@redirect, ''), @guid, isnull(@theId, -1), isnull(@theVal, ''),\r\n                        isnull(@theProc, '')\r\n\r\n                    select @guid\r\n                ";
		return (string)DatabaseAdapter.GetScalar(sql, parms, shortName);
	}

	public DelvinsmartUser GetUser(string ShortName, string UserName, string Password)
	{
		object[] parms = new object[2] { "@ShortName", ShortName };
		string text = "";
		string sql = "SELECT RTRIM([EID]) EId FROM [EORGS] WHERE [EIDDROP] = 1 AND RTRIM([SHORTNAME]) = @ShortName";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, "USERS");
		if (table.Rows.Count == 0)
		{
			throw new Exception("Shortname supplied is not valid");
		}
		text = table.Rows[0]["EId"].ToString();
		DelvinsmartUser delvinsmartUser = new DelvinsmartUser();
		sql = "DECLARE @encCount AS BIT = 0 \r\n                            IF EXISTS(SELECT [NAME] FROM SYSOBJECTS WHERE ID = OBJECT_ID(N'[POLICYSETTINGS]') AND OBJECTPROPERTY(ID, N'ISTABLE') = 1 )\r\n\t                            BEGIN \r\n\t\t                            SELECT TOP 1 @encCount = USEPE FROM  POLICYSETTINGS WHERE USEPE = 1\r\n\t                            END \r\n                            SELECT @encCount AS EncCount\r\n                            ";
		object scalar = DatabaseAdapter.GetScalar(sql, null, ShortName);
		if (Convert.ToBoolean(Convert.ToInt16(scalar)))
		{
			Password = Infrastructure.EncryptUserPassword(Password);
		}
		object[] parms2 = new object[4] { "@UserName", UserName, "@Pwd", Password };
		sql = "SELECT [USERID] UserId,RTRIM([USERNAME]) [UserName],RTRIM([EMAIL]) [Email] FROM [USERS] WHERE [LOCKED] = 0 AND LOGINID = @UserName AND [PASSWORD] = @Pwd ";
		DataTable table2 = DatabaseAdapter.GetTable(sql, parms2, ShortName);
		if (table2.Rows.Count != 0)
		{
			delvinsmartUser.UserId = int.Parse(table2.Rows[0]["UserId"].ToString());
			delvinsmartUser.UserName = table2.Rows[0]["UserName"].ToString();
			delvinsmartUser.Email = table2.Rows[0]["Email"].ToString();
			delvinsmartUser.EID = text;
		}
		return delvinsmartUser;
	}

	public WebTokenKey GetWebTokenKey()
	{
		WebTokenKey webTokenKey = new WebTokenKey();
		string sql = "exec prc_GetWebTokenKeys";
		DataTable table = DatabaseAdapter.GetTable(sql, null, "USERS");
		if (table.Rows.Count != 0)
		{
			webTokenKey.SignKey = table.Rows[0]["SIGNKEY"].ToString();
			webTokenKey.EncryptionKey = table.Rows[0]["ENCRYPTIONKEY"].ToString();
		}
		return webTokenKey;
	}

	public string GetUserNameByUserId(string UserId, string ShortName)
	{
		string result = "";
		object[] parms = new object[2]
		{
			"@UserId",
			int.Parse(UserId)
		};
		string sql = "SELECT RTRIM([USERNAME]) [UserName] FROM [USERS] WHERE [USERID] = @UserId";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, ShortName);
		if (table.Rows.Count != 0)
		{
			result = table.Rows[0]["UserName"].ToString();
		}
		return result;
	}
}
