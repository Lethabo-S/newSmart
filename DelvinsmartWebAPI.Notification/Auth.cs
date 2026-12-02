using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Web;
using DelvinsmartWebAPI.Authentication;
using DelvinsmartWebAPI.Models.Generic;
using Microsoft.IdentityModel.Tokens;

namespace DelvinsmartWebAPI.Notification;

public class Auth : IJwtAuth
{
	private readonly JwtOptions options;

	public Auth(JwtOptions options)
	{
		this.options = options;
	}

	public string NotificationWebToken(string shortName, string eID, string userCode, long userId = -1L, long orgId = -1L, long empId = -1L, long payrollId = -1L, string redirect = "", long theId = -1L, string theVal = "", string ip = "", string proc = "")
	{
		WebTokenKey webTokenKey = Infrastructure.GetWebTokenKey();
		string signKey = webTokenKey.SignKey;
		string encryptionKey = webTokenKey.EncryptionKey;
		string notificationCode = Infrastructure.GetNotificationCode(userCode, shortName, orgId, payrollId, ip, redirect, theId, theVal, proc);
		SecurityTokenDescriptor securityTokenDescriptor = new SecurityTokenDescriptor();
		securityTokenDescriptor.Subject = new ClaimsIdentity(new Claim[9]
		{
			new Claim("UserId", userId.ToString()),
			new Claim("OrgId", orgId.ToString()),
			new Claim("EmpId", empId.ToString()),
			new Claim("PayrollId", payrollId.ToString()),
			new Claim("ShortName", shortName),
			new Claim("EID", eID),
			new Claim("NotificationCode", notificationCode),
			new Claim("IP", ip),
			new Claim("Redirect", redirect)
		});
		securityTokenDescriptor.NotBefore = DateTime.UtcNow;
		securityTokenDescriptor.Expires = DateTime.UtcNow.AddMinutes(options.AccessTokenMinutes);
		securityTokenDescriptor.Issuer = options.Issuer;
		securityTokenDescriptor.Audience = options.Audience;
		securityTokenDescriptor.EncryptingCredentials = new EncryptingCredentials(new SymmetricSecurityKey(Encoding.ASCII.GetBytes(encryptionKey)), "dir", "A256CBC-HS512");
		securityTokenDescriptor.SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signKey)), SecurityAlgorithms.HmacSha256);
		SecurityTokenDescriptor tokenDescriptor = securityTokenDescriptor;
		JwtSecurityTokenHandler jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
		SecurityToken token = jwtSecurityTokenHandler.CreateToken(tokenDescriptor);
		string str = jwtSecurityTokenHandler.WriteToken(token);
		return HttpUtility.UrlEncode(str);
	}
}
