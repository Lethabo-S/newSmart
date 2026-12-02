namespace DelvinsmartWebAPI.Models.Authentication;

public class DelvinsmartUser
{
	public long UserId { get; set; } = -1L;

	public string UserName { get; set; }

	public string Email { get; set; }

	public string EID { get; set; }
}
