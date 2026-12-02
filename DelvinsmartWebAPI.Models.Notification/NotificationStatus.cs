namespace DelvinsmartWebAPI.Models.Notification;

public enum NotificationStatus
{
	SUCCESS,
	BLOCKED,
	BLACKLISTED,
	WHITELISTED,
	NOTSECURECONNECTION,
	FAILED,
	FAILEDSECRET,
	ENCRYPTIONERROR
}
