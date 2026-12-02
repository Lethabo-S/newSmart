namespace DelvinsmartWebAPI.Models.Notification;

public class NotificationBody
{
	private string _IMEI = string.Empty;

	public string IMEI
	{
		get
		{
			return _IMEI;
		}
		set
		{
			_IMEI = value?.Trim() ?? string.Empty;
		}
	}
}
