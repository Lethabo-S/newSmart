using System.Text.Json.Serialization;

namespace DelvinsmartWebAPI.Models.Notification;

public class NotificationBodyGet : NotificationBody
{
	private string _appCode = string.Empty;

	private string _IMEI = string.Empty;

	private string _eID = string.Empty;

	private string _dbShortName = string.Empty;

	private string _userCode = string.Empty;

	private string _notificationCode = string.Empty;

	private string _date = string.Empty;

	public string AppCode
	{
		get
		{
			return _appCode;
		}
		set
		{
			_appCode = value?.Trim() ?? string.Empty;
		}
	}

	[LogParms]
	public new string IMEI
	{
		get
		{
			return _IMEI;
		}
		set
		{
			_IMEI = value?.Trim() ?? string.Empty;
			base.IMEI = _IMEI;
		}
	}

	[JsonIgnore]
	[LogParms]
	public string EID
	{
		get
		{
			return _eID;
		}
		set
		{
			_eID = value?.Trim() ?? string.Empty;
		}
	}

	[JsonIgnore]
	[LogParms]
	public string DBSHORTNAME
	{
		get
		{
			return _dbShortName;
		}
		set
		{
			_dbShortName = value?.Trim() ?? string.Empty;
		}
	}

	[JsonIgnore]
	[LogParms]
	public string UserCode
	{
		get
		{
			return _userCode;
		}
		set
		{
			_userCode = value?.Trim() ?? string.Empty;
		}
	}

	[JsonIgnore]
	[LogParms]
	public string Date
	{
		get
		{
			return _date;
		}
		set
		{
			_date = value?.Trim() ?? string.Empty;
		}
	}

	[LogParms]
	public string NotificationCode
	{
		get
		{
			return _notificationCode;
		}
		set
		{
			_notificationCode = value?.Trim() ?? string.Empty;
		}
	}
}
