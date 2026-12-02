using DelvinsmartWebAPI.Authentication;
using DelvinsmartWebAPI.Models.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DelvinsmartWebAPI.Controllers;

[ApiController]
[EnableRateLimiting("auth")]
public class AuthenticationController : ControllerBase
{
	private readonly IJwtAuth jwtAuth;

	public AuthenticationController(IJwtAuth jwtAuth)
	{
		this.jwtAuth = jwtAuth;
	}

	[AllowAnonymous]
	[Route("api/GetUserToken")]
	[HttpPost]
	public IActionResult GetUserToken([FromBody] UserPassword userPassword)
	{
		string? text = jwtAuth.UserNamePasswordToken(userPassword.ShortName, userPassword.UserName, userPassword.Password);
		if (text == null)
		{
			return Unauthorized();
		}
		return Ok(text);
	}

	[AllowAnonymous]
	[Route("api/GetUserOrgToken")]
	[HttpPost]
	public IActionResult GetUserOrgToken([FromBody] UserPasswordOrgId userPasswordOrgId)
	{
		string? text = jwtAuth.UserNamePasswordOrgIdToken(userPasswordOrgId.ShortName, userPasswordOrgId.UserName, userPasswordOrgId.Password, userPasswordOrgId.OrgId);
		if (text == null)
		{
			return Unauthorized();
		}
		return Ok(text);
	}

	[AllowAnonymous]
	[Route("api/GetUserPayrollToken")]
	[HttpPost]
	public IActionResult GetUserPayrollToken([FromBody] UserPasswordPayrollId userPasswordPayrollId)
	{
		string? text = jwtAuth.UserNamePasswordPayrollIdToken(userPasswordPayrollId.ShortName, userPasswordPayrollId.UserName, userPasswordPayrollId.Password, userPasswordPayrollId.PayrollId);
		if (text == null)
		{
			return Unauthorized();
		}
		return Ok(text);
	}
}
