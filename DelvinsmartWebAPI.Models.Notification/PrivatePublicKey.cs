namespace DelvinsmartWebAPI.Models.Notification;

public class PrivatePublicKey
{
	public string pubKJS { get; set; }

	public string priKJS { get; set; }

	public bool hasPK { get; set; }

	public string pubKJS2 { get; set; }

	public string priKJS2 { get; set; }

	public PrivatePublicKey()
	{
		pubKJS = "";
		priKJS = "";
		pubKJS2 = "";
		priKJS2 = "";
		hasPK = false;
	}
}
