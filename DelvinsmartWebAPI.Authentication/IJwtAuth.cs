namespace DelvinsmartWebAPI.Authentication;

public interface IJwtAuth
{
	string? UserNamePasswordToken(string ShortName, string UserName, string Password);

	string? UserNamePasswordOrgIdToken(string ShortName, string UserName, string Password, long OrgId);

	string? UserNamePasswordPayrollIdToken(string ShortName, string UserName, string Password, long PayrollId);
}
