using System.Text.Json.Serialization;

namespace DelvinsmartWebAPI.Models.Notification;

public class NotificationBodyPost : NotificationBody
{
	private string _appCode = string.Empty;

	private string _IMEI = string.Empty;

	private string _eID = string.Empty;

	private string _dbShortName = string.Empty;

	private string _userCode = string.Empty;

	private string _redirect = string.Empty;

	private string _theVal = string.Empty;

	private string _date = string.Empty;

	private string _proc = string.Empty;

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

	[JsonIgnore]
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
	public long OrgId { get; set; }

	[LogParms]
	public long PayrollId { get; set; }

	public string Redirect
	{
		get
		{
			return _redirect;
		}
		set
		{
			_redirect = value?.Trim() ?? string.Empty;
		}
	}

	[LogParms]
	public long TheId { get; set; }

	[LogParms]
	public string TheVal
	{
		get
		{
			return _theVal;
		}
		set
		{
			_theVal = value?.Trim() ?? string.Empty;
		}
	}

	[LogParms]
	public string Proc
	{
		get
		{
			return _proc;
		}
		set
		{
			_proc = value?.Trim() ?? string.Empty;
		}
	}

	public NotificationBodyPost()
	{
		OrgId = -1L;
		PayrollId = -1L;
		TheId = -1L;
	}
}
