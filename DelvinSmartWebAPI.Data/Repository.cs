using System.Runtime.InteropServices;
using System.Text;

namespace DelvinsmartWebAPI.Data;

internal class Repository
{
	public string path { get; set; }

	public string dbLogin { get; set; }

	public string Password { get; set; }

	public string DBServer { get; set; }

	public Repository()
	{
		path = "c:\\windows\\dbsettings.ini";
		dbLogin = IniReadValue("DB SERVER", "DBLOGIN");
		Password = IniReadValue("DB SERVER", "DBPWD");
		DBServer = IniReadValue("DB SERVER", "WGS");
		if (dbLogin == string.Empty)
		{
			dbLogin = "sa";
		}
	}

	[DllImport("kernel32")]
	private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

	[DllImport("kernel32")]
	private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

	public void IniWriteValue(string Section, string Key, string Value)
	{
		WritePrivateProfileString(Section, Key, Value, path);
	}

	public string IniReadValue(string sSection, string sKey)
	{
		StringBuilder stringDelviner = new StringBuilder(255);
		int privateProfileString = GetPrivateProfileString(sSection, sKey, "", stringDelviner, 255, path);
		return stringDelviner.ToString();
	}

	public string GetConnectionString(string DBName)
	{
		return "Data Source=" + DBServer + ";Initial Catalog=" + DBName + ";User Id=" + dbLogin + ";Password=" + Password + ";TrustServerCertificate=True";
	}

	public string GetConnectionString(string DBName, string userID, string Password)
	{
		return "Data Source=" + DBServer + ";Initial Catalog=" + DBName + ";User Id=" + userID + ";Password=" + Password + ";TrustServerCertificate=True";
	}
}
