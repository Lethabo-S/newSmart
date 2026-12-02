using System.Text.Json.Serialization;

namespace DelvinsmartWebAPI.Models.Notification;

public class NotificationBodySetUser : NotificationBody
{
	private string _deviceName = string.Empty;

	private string _appSecret = string.Empty;

	private string _login = string.Empty;

	private string _password = string.Empty;

	private string _eID = string.Empty;

	private string _dbShortName = string.Empty;

	private string _empNumber = string.Empty;

	private string _empCode = string.Empty;

	[LogParms]
	public string DeviceName
	{
		get
		{
			return _deviceName;
		}
		set
		{
			_deviceName = value?.Trim() ?? string.Empty;
		}
	}

	[JsonIgnore]
	public string A
	{
		get
		{
			return _appSecret;
		}
		set
		{
			_appSecret = value?.Trim() ?? string.Empty;
		}
	}

	[LogParms]
	public string Login
	{
		get
		{
			return _login;
		}
		set
		{
			_login = value?.Trim() ?? string.Empty;
		}
	}

	public string Password
	{
		get
		{
			return _password;
		}
		set
		{
			_password = value?.Trim() ?? string.Empty;
		}
	}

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

	[LogParms]
	public string EmpNumber
	{
		get
		{
			return _empNumber;
		}
		set
		{
			_empNumber = value?.Trim() ?? string.Empty;
		}
	}

	[LogParms]
	public string EmpCode
	{
		get
		{
			return _empCode;
		}
		set
		{
			_empCode = value?.Trim() ?? string.Empty;
		}
	}
}
