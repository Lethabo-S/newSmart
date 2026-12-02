namespace DelvinsmartWebAPI.Notification;

public interface IJwtAuth
{
	string NotificationWebToken(string shortName, string eID, string userCode, long userId = -1L, long orgId = -1L, long empId = -1L, long payrollId = -1L, string redirect = "", long theId = -1L, string theVal = "", string ip = "", string proc = "");
}
