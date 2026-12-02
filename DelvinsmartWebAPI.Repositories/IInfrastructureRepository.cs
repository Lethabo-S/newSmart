using System.Security.Principal;
using DelvinsmartWebAPI.Models.Authentication;
using DelvinsmartWebAPI.Models.Generic;
using DelvinsmartWebAPI.Models.Notification;

namespace DelvinsmartWebAPI.Repositories;

public interface IInfrastructureRepository
{
	DelvinsmartUser GetUser(string ShortName, string UserName, string Password);

	DelvinsmartEmployee GetEmployee(string ShortName, string EmpNumber, string EmpCode);

	bool CheckUserAccess(IIdentity UserIdentity, string ShortName, string ControllerName, string MethodName);

	bool CheckLockedPayroll(string PayrollId, string ShortName);

	string CreateTempTable(string TableName, string ShortName, string UserId, string CreateScript);

	bool CreateLogEntry(IIdentity UserIdentity, string LogString);

	WebTokenKey GetWebTokenKey();

	string GetNotificationCode(string userCode, string shortName, long orgId, long payrollId, string ipAddress, string redirect, long theId, string theVal, string theProc);

	string GetUserNameByUserId(string UserId, string ShortName);
}
