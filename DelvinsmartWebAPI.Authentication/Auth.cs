using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DelvinsmartWebAPI.Models.Authentication;
using Microsoft.IdentityModel.Tokens;

namespace DelvinsmartWebAPI.Authentication;

public class Auth : IJwtAuth
{
	private readonly JwtOptions options;

	public Auth(JwtOptions options)
	{
		this.options = options;
	}

	public string? UserNamePasswordToken(string ShortName, string UserName, string Password)
	{
		DelvinsmartUser user = Infrastructure.GetUser(ShortName, UserName, Password);
		if (user.UserId == -1)
		{
			return null;
		}
		return CreateToken(new ClaimsIdentity(new Claim[3]
		{
			new Claim(ClaimTypes.Name, UserName),
			new Claim("UserId", user.UserId.ToString()),
			new Claim("ShortName", ShortName)
		}));
	}

	public string? UserNamePasswordOrgIdToken(string ShortName, string UserName, string Password, long OrgId)
	{
		DelvinsmartUser user = Infrastructure.GetUser(ShortName, UserName, Password);
		if (user.UserId == -1)
		{
			return null;
		}
		return CreateToken(new ClaimsIdentity(new Claim[5]
		{
			new Claim(ClaimTypes.Name, UserName),
			new Claim("UserId", user.UserId.ToString()),
			new Claim("OrgId", OrgId.ToString()),
			new Claim("ShortName", ShortName),
			new Claim("EID", user.EID)
		}));
	}

	public string? UserNamePasswordPayrollIdToken(string ShortName, string UserName, string Password, long PayrollId)
	{
		DelvinsmartUser user = Infrastructure.GetUser(ShortName, UserName, Password);
		if (user.UserId == -1)
		{
			return null;
		}
		return CreateToken(new ClaimsIdentity(new Claim[4]
		{
			new Claim(ClaimTypes.Name, UserName),
			new Claim("UserId", user.UserId.ToString()),
			new Claim("PayrollId", PayrollId.ToString()),
			new Claim("ShortName", ShortName)
		}));
	}

	private string CreateToken(ClaimsIdentity identity)
	{
		SecurityTokenDescriptor descriptor = new SecurityTokenDescriptor
		{
			Subject = identity,
			NotBefore = DateTime.UtcNow,
			Expires = DateTime.UtcNow.AddMinutes(options.AccessTokenMinutes),
			Issuer = options.Issuer,
			Audience = options.Audience,
			SigningCredentials = new SigningCredentials(
				new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey)),
				SecurityAlgorithms.HmacSha256)
		};

		return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityTokenHandler().CreateToken(descriptor));
	}
}
