using System.ComponentModel.DataAnnotations;

namespace DelvinsmartWebAPI.Models.Authentication;

public class UserPasswordPayrollId
{
	[Required, StringLength(100)]
	public string ShortName { get; set; }

	[Required, StringLength(100)]
	public string UserName { get; set; }

	[Required, StringLength(256, MinimumLength = 8)]
	public string Password { get; set; }

	public long PayrollId { get; set; }
}
