using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using DelvinsmartWebAPI.Data;
using DelvinsmartWebAPI.Models.Authentication;
using DelvinsmartWebAPI.Models.Notification;
using DelvinsmartWebAPI.Notification;
using DelvinsmartWebAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace DelvinsmartWebAPI.Controllers;

[ApiController]
[ApiExplorerSettings(IgnoreApi = true)]
public class NotificationController : ControllerBase
{
	public class MsgOnlyException : Exception
	{
		public override string StackTrace => string.Empty;

		public MsgOnlyException(string message)
			: base(message)
		{
		}
	}

	private readonly IJwtAuth jwtAuth;

	private PrivatePublicKey _privatePublicKey;

	public NotificationController(IJwtAuth jwtAuth)
	{
		this.jwtAuth = jwtAuth;
	}

	[AllowAnonymous]
	[Route("api/Notification/GetPublicKey")]
	[HttpPost]
	[ProducesResponseType(200)]
	public PublicKey GetPublicKey([FromBody] NotificationBodyGetPublicKey fromB)
	{
		IPAddress iPAddress = GetIPAddress();
		NotificationStatus notificationStatus = CheckSecureConnection();
		if (notificationStatus != NotificationStatus.SUCCESS)
		{
			LogRequest(fromB, iPAddress, notificationStatus, "", "GetPublicKey");
			return null;
		}
		notificationStatus = CheckBlocked(fromB.IMEI, iPAddress);
		if (notificationStatus != NotificationStatus.SUCCESS)
		{
			LogRequest(fromB, iPAddress, notificationStatus, "", "GetPublicKey");
			if (notificationStatus != NotificationStatus.WHITELISTED)
			{
				return null;
			}
		}
		if (string.IsNullOrEmpty(fromB.IMEI))
		{
			string text = "Device Id missing.";
			notificationStatus = NotificationStatus.FAILED;
			LogRequest(fromB, iPAddress, notificationStatus, text, "GetPublicKey");
			throw new MsgOnlyException(text);
		}
		PublicKey publicKey = GetPublicKey(fromB.IMEI);
		if (string.IsNullOrEmpty(publicKey.PublicKeyJSon) || string.IsNullOrEmpty(publicKey.Signature))
		{
			string text2 = "Public Key retrieval failed.";
			notificationStatus = NotificationStatus.FAILED;
			LogRequest(fromB, iPAddress, notificationStatus, text2, "GetPublicKey");
			throw new MsgOnlyException(text2);
		}
		LogRequest(fromB, iPAddress, notificationStatus, "", "GetPublicKey");
		return publicKey;
	}

	[AllowAnonymous]
	[Route("api/Notification/SetUser")]
	[HttpPost]
	[ProducesResponseType(200)]
	public User SetUser([FromBody] NotificationBodySetUser fromB)
	{
		IPAddress iPAddress = GetIPAddress();
		NotificationStatus notificationStatus = CheckSecureConnection();
		if (notificationStatus != NotificationStatus.SUCCESS)
		{
			string statusMsg = "Not secure connection.";
			LogRequest(fromB, iPAddress, notificationStatus, statusMsg, "SetUser");
			return null;
		}
		notificationStatus = CheckBlocked(fromB.IMEI, iPAddress);
		if (notificationStatus != NotificationStatus.SUCCESS)
		{
			LogRequest(fromB, iPAddress, notificationStatus, "", "SetUser");
			if (notificationStatus != NotificationStatus.WHITELISTED)
			{
				return null;
			}
		}
		if (string.IsNullOrEmpty(fromB.IMEI))
		{
			string text = "Device Id missing.";
			notificationStatus = NotificationStatus.FAILED;
			LogRequest(fromB, iPAddress, notificationStatus, text, "SetUser");
			throw new MsgOnlyException(text);
		}
		if (string.IsNullOrEmpty(fromB.A))
		{
			string text2 = "Missing Info.";
			notificationStatus = NotificationStatus.FAILED;
			LogRequest(fromB, iPAddress, notificationStatus, text2, "SetUser");
			throw new MsgOnlyException(text2);
		}
		if ((string.IsNullOrEmpty(fromB.Login) || string.IsNullOrEmpty(fromB.Password) || string.IsNullOrEmpty(fromB.EID)) && (string.IsNullOrEmpty(fromB.EmpNumber) || string.IsNullOrEmpty(fromB.EmpCode)))
		{
			string text3 = "Login info required.";
			notificationStatus = NotificationStatus.FAILED;
			LogRequest(fromB, iPAddress, notificationStatus, text3, "SetUser");
			throw new MsgOnlyException(text3);
		}
		try
		{
			if (!string.IsNullOrEmpty(fromB.Login))
			{
				fromB.Login = GetDecryptedString(fromB.Login);
			}
			if (!string.IsNullOrEmpty(fromB.Password))
			{
				fromB.Password = GetDecryptedString(fromB.Password);
			}
			if (!string.IsNullOrEmpty(fromB.EID))
			{
				fromB.EID = GetDecryptedString(fromB.EID);
			}
			if (!string.IsNullOrEmpty(fromB.EmpNumber))
			{
				fromB.EmpNumber = GetDecryptedString(fromB.EmpNumber);
			}
			if (!string.IsNullOrEmpty(fromB.EmpCode))
			{
				fromB.EmpCode = GetDecryptedString(fromB.EmpCode);
			}
			if ((string.IsNullOrEmpty(fromB.Login) || string.IsNullOrEmpty(fromB.Password) || string.IsNullOrEmpty(fromB.EID)) && (string.IsNullOrEmpty(fromB.EmpNumber) || string.IsNullOrEmpty(fromB.EmpCode)))
			{
				throw new MsgOnlyException("");
			}
		}
		catch (Exception)
		{
			string text4 = "Unable to decrypt logins.";
			notificationStatus = NotificationStatus.ENCRYPTIONERROR;
			fromB.Login = "";
			fromB.Password = "";
			fromB.EID = "";
			fromB.EmpNumber = "";
			fromB.EmpCode = "";
			LogRequest(fromB, iPAddress, notificationStatus, text4, "SetUser");
			throw new MsgOnlyException(text4);
		}
		notificationStatus = CheckAppSecret(fromB);
		if (notificationStatus != NotificationStatus.SUCCESS)
		{
			string text5 = "Invalid Info.";
			LogRequest(fromB, iPAddress, notificationStatus, text5, "SetUser");
			throw new MsgOnlyException(text5);
		}
		fromB.DBSHORTNAME = GetShortName(fromB.EID, fromB.EmpCode);
		if (string.IsNullOrEmpty(fromB.DBSHORTNAME))
		{
			string text6 = "Short Name retrieval failed.";
			notificationStatus = NotificationStatus.FAILED;
			LogRequest(fromB, iPAddress, notificationStatus, text6, "SetUser");
			throw new MsgOnlyException(text6);
		}
		User userCode = GetUserCode(fromB);
		if (userCode == null)
		{
			string text7 = "User retrieval failed.";
			notificationStatus = NotificationStatus.FAILED;
			LogRequest(fromB, iPAddress, notificationStatus, text7, "SetUser");
			throw new MsgOnlyException(text7);
		}
		if (string.IsNullOrEmpty(userCode.UserCode))
		{
			string text8 = "User Code retrieval failed.";
			notificationStatus = NotificationStatus.FAILED;
			LogRequest(fromB, iPAddress, notificationStatus, text8, "SetUser");
			throw new MsgOnlyException(text8);
		}
		LogRequest(fromB, iPAddress, notificationStatus, "", "SetUser");
		return userCode;
	}

	[AllowAnonymous]
	[Route("api/Notification/GetConfig")]
	[HttpPost]
	[ProducesResponseType(200)]
	public ConfigResults GetConfig([FromBody] NotificationBodyGet fromB)
	{
		IPAddress iPAddress = GetIPAddress();
		NotificationStatus notificationStatus = CheckSecureConnection();
		if (notificationStatus != NotificationStatus.SUCCESS)
		{
			LogRequest(fromB, iPAddress, notificationStatus, "", "GetConfig");
			return null;
		}
		notificationStatus = CheckBlocked("", iPAddress);
		if (notificationStatus != NotificationStatus.SUCCESS)
		{
			LogRequest(fromB, iPAddress, notificationStatus, "", "GetConfig");
			if (notificationStatus != NotificationStatus.WHITELISTED)
			{
				return null;
			}
		}
		if (string.IsNullOrEmpty(fromB.AppCode))
		{
			string text = "Missing App Code.";
			notificationStatus = NotificationStatus.FAILED;
			LogRequest(fromB, iPAddress, notificationStatus, text, "GetConfig");
			throw new MsgOnlyException(text);
		}
		try
		{
			string decryptedString = GetDecryptedString(fromB.AppCode);
			string[] array = decryptedString.Split("|");
			fromB.IMEI = array[0];
			fromB.EID = array[1];
			fromB.UserCode = array[2];
			fromB.Date = array[3];
			if (string.IsNullOrEmpty(fromB.IMEI) || string.IsNullOrEmpty(fromB.EID) || string.IsNullOrEmpty(fromB.UserCode) || string.IsNullOrEmpty(fromB.Date))
			{
				throw new MsgOnlyException("");
			}
			if (fromB.Date != GetTodayString() && fromB.Date != GetYesterdayString())
			{
				throw new MsgOnlyException("");
			}
		}
		catch (Exception)
		{
			string text2 = "Unable to decrypt app code.";
			notificationStatus = NotificationStatus.ENCRYPTIONERROR;
			fromB.AppCode = "";
			LogRequest(fromB, iPAddress, notificationStatus, text2, "GetConfig");
			throw new MsgOnlyException(text2);
		}
		fromB.DBSHORTNAME = GetShortName(fromB.EID);
		if (string.IsNullOrEmpty(fromB.DBSHORTNAME))
		{
			string text3 = "Short Name retrieval failed.";
			notificationStatus = NotificationStatus.FAILED;
			LogRequest(fromB, iPAddress, notificationStatus, text3, "GetConfig");
			throw new MsgOnlyException(text3);
		}
		notificationStatus = CheckBlocked(fromB.IMEI, iPAddress, fromB.UserCode, fromB.DBSHORTNAME);
		if (notificationStatus != NotificationStatus.SUCCESS)
		{
			LogRequest(fromB, iPAddress, notificationStatus, "", "GetConfig");
			if (notificationStatus != NotificationStatus.WHITELISTED)
			{
				return null;
			}
		}
		ConfigResults configDB = GetConfigDB(fromB);
		if (configDB == null)
		{
			string text4 = "Config retrieval failed.";
			notificationStatus = NotificationStatus.FAILED;
			LogRequest(fromB, iPAddress, notificationStatus, text4, "GetConfig");
			throw new MsgOnlyException(text4);
		}
		LogRequest(fromB, iPAddress, notificationStatus, "", "GetConfig");
		return configDB;
	}

	[AllowAnonymous]
	[Route("api/Notification/GetNotifications")]
	[HttpPost]
	[ProducesResponseType(200)]
	public NotificationResults GetNotifications([FromBody] NotificationBodyGet fromB)
	{
		string text = "";
		bool flag = false;
		IPAddress iPAddress = GetIPAddress();
		NotificationStatus notificationStatus = CheckSecureConnection();
		if (notificationStatus != NotificationStatus.SUCCESS)
		{
			LogRequest(fromB, iPAddress, notificationStatus, "", "GetNotifications");
			return null;
		}
		if (!string.IsNullOrEmpty(fromB.NotificationCode))
		{
			flag = true;
			notificationStatus = CheckBlocked("", iPAddress);
			if (notificationStatus != NotificationStatus.SUCCESS)
			{
				LogRequest(fromB, iPAddress, notificationStatus, "", "GetNotifications");
				if (notificationStatus != NotificationStatus.WHITELISTED)
				{
					return null;
				}
			}
		}
		if (flag)
		{
			fromB = GetUserCodeFromNotificationCode(fromB);
			if (string.IsNullOrEmpty(fromB.UserCode))
			{
				text = "Unable to retrieve user code.";
				notificationStatus = NotificationStatus.FAILED;
				LogRequest(fromB, iPAddress, notificationStatus, text, "GetNotifications");
				throw new MsgOnlyException(text);
			}
			if (string.IsNullOrEmpty(fromB.DBSHORTNAME))
			{
				text = "Unable to retrieve short name.";
				notificationStatus = NotificationStatus.FAILED;
				LogRequest(fromB, iPAddress, notificationStatus, text, "GetNotifications");
				throw new MsgOnlyException(text);
			}
		}
		else
		{
			if (string.IsNullOrEmpty(fromB.AppCode))
			{
				text = "Missing App Code.";
				notificationStatus = NotificationStatus.FAILED;
				LogRequest(fromB, iPAddress, notificationStatus, text, "GetNotifications");
				throw new MsgOnlyException(text);
			}
			try
			{
				string decryptedString = GetDecryptedString(fromB.AppCode);
				string[] array = decryptedString.Split("|");
				fromB.IMEI = array[0];
				fromB.EID = array[1];
				fromB.UserCode = array[2];
				fromB.Date = array[3];
				if (string.IsNullOrEmpty(fromB.IMEI) || string.IsNullOrEmpty(fromB.EID) || string.IsNullOrEmpty(fromB.UserCode) || string.IsNullOrEmpty(fromB.Date))
				{
					throw new MsgOnlyException("");
				}
			}
			catch (Exception)
			{
				text = "Unable to decrypt app code.";
				notificationStatus = NotificationStatus.ENCRYPTIONERROR;
				fromB.AppCode = "";
				LogRequest(fromB, iPAddress, notificationStatus, text, "GetNotifications");
				throw new MsgOnlyException(text);
			}
			fromB.DBSHORTNAME = GetShortName(fromB.EID);
			if (string.IsNullOrEmpty(fromB.DBSHORTNAME))
			{
				text = "Short Name retrieval failed.";
				notificationStatus = NotificationStatus.FAILED;
				LogRequest(fromB, iPAddress, notificationStatus, text, "GetNotifications");
				throw new MsgOnlyException(text);
			}
		}
		notificationStatus = CheckBlocked(fromB.IMEI, iPAddress, fromB.UserCode, fromB.DBSHORTNAME);
		if (notificationStatus != NotificationStatus.SUCCESS)
		{
			LogRequest(fromB, iPAddress, notificationStatus, "", "GetNotifications");
			if (notificationStatus != NotificationStatus.WHITELISTED)
			{
				return null;
			}
			notificationStatus = NotificationStatus.SUCCESS;
		}
		if (!flag && fromB.Date != GetTodayString() && fromB.Date != GetYesterdayString())
		{
			text = "Unable to decrypt app code.";
			notificationStatus = NotificationStatus.ENCRYPTIONERROR;
			fromB.AppCode = "";
			LogRequest(fromB, iPAddress, notificationStatus, text, "GetNotifications");
			throw new MsgOnlyException(text);
		}
		NotificationResults notificationsDB = GetNotificationsDB(fromB, flag);
		if (notificationsDB == null)
		{
			text = "Notificatin retrieval failed.";
			notificationStatus = NotificationStatus.FAILED;
			LogRequest(fromB, iPAddress, notificationStatus, text, "GetNotifications");
			throw new MsgOnlyException(text);
		}
		LogRequest(fromB, iPAddress, notificationStatus, "", "GetNotifications");
		return notificationsDB;
	}

	[AllowAnonymous]
	[Route("api/Notification/GetWebTokenLogin")]
	[HttpPost]
	[ProducesResponseType(200)]
	public IActionResult GetWebTokenLogin([FromBody] NotificationBodyGet fromB)
	{
		string statusMsg = "";
		IPAddress iPAddress = GetIPAddress();
		NotificationStatus notificationStatus = CheckSecureConnection();
		if (notificationStatus != NotificationStatus.SUCCESS)
		{
			LogRequest(fromB, iPAddress, notificationStatus, "", "GetWebTokenLogin");
			return null;
		}
		notificationStatus = CheckBlocked("", iPAddress);
		if (notificationStatus != NotificationStatus.SUCCESS)
		{
			LogRequest(fromB, iPAddress, notificationStatus, "", "GetWebTokenLogin");
			if (notificationStatus != NotificationStatus.WHITELISTED)
			{
				return null;
			}
		}
		if (string.IsNullOrEmpty(fromB.AppCode))
		{
			statusMsg = "Missing App Code.";
			notificationStatus = NotificationStatus.FAILED;
			LogRequest(fromB, iPAddress, notificationStatus, statusMsg, "GetWebTokenLogin");
			throw new MsgOnlyException(statusMsg);
		}
		try
		{
			string decryptedString = GetDecryptedString(fromB.AppCode);
			string[] array = decryptedString.Split("|");
			fromB.IMEI = array[0];
			fromB.EID = array[1];
			fromB.UserCode = array[2];
			fromB.Date = array[3];
			if (string.IsNullOrEmpty(fromB.IMEI) || string.IsNullOrEmpty(fromB.EID) || string.IsNullOrEmpty(fromB.UserCode) || string.IsNullOrEmpty(fromB.Date))
			{
				throw new MsgOnlyException("");
			}
			if (fromB.Date != GetTodayString() && fromB.Date != GetYesterdayString())
			{
				throw new MsgOnlyException("");
			}
		}
		catch (Exception)
		{
			statusMsg = "Unable to decrypt app code.";
			notificationStatus = NotificationStatus.ENCRYPTIONERROR;
			fromB.AppCode = "";
			LogRequest(fromB, iPAddress, notificationStatus, statusMsg, "GetWebTokenLogin");
			throw new MsgOnlyException(statusMsg);
		}
		fromB.DBSHORTNAME = GetShortName(fromB.EID);
		if (string.IsNullOrEmpty(fromB.DBSHORTNAME))
		{
			statusMsg = "Short Name retrieval failed.";
			notificationStatus = NotificationStatus.FAILED;
			LogRequest(fromB, iPAddress, notificationStatus, statusMsg, "GetWebTokenLogin");
			throw new MsgOnlyException(statusMsg);
		}
		notificationStatus = CheckBlocked(fromB.IMEI, iPAddress, fromB.UserCode, fromB.DBSHORTNAME);
		if (notificationStatus != NotificationStatus.SUCCESS)
		{
			LogRequest(fromB, iPAddress, notificationStatus, "", "GetWebTokenLogin");
			if (notificationStatus != NotificationStatus.WHITELISTED)
			{
				return null;
			}
		}
		int userid = -1;
		int empid = -1;
		GetUserIdEmpID(fromB.UserCode, ref userid, ref empid);
		string text = jwtAuth.NotificationWebToken(fromB.DBSHORTNAME, fromB.EID, fromB.UserCode, userid, -1L, empid, -1L, "Login", -1L, "", iPAddress.TheIPAddress, "Login");
		if (text == null)
		{
			statusMsg = "Token retrieval failed.";
			notificationStatus = NotificationStatus.FAILED;
		}
		LogRequest(fromB, iPAddress, notificationStatus, statusMsg, "GetWebTokenLogin");
		if (text == null)
		{
			return Unauthorized();
		}
		return Ok(text);
	}

	[AllowAnonymous]
	[Route("api/Notification/GetWebToken")]
	[HttpPost]
	[ProducesResponseType(200)]
	public IActionResult GetWebToken([FromBody] NotificationBodyPost fromB)
	{
		string statusMsg = "";
		IPAddress iPAddress = GetIPAddress();
		NotificationStatus notificationStatus = CheckSecureConnection();
		if (notificationStatus != NotificationStatus.SUCCESS)
		{
			LogRequest(fromB, iPAddress, notificationStatus, "", "GetWebToken");
			return null;
		}
		notificationStatus = CheckBlocked("", iPAddress);
		if (notificationStatus != NotificationStatus.SUCCESS)
		{
			LogRequest(fromB, iPAddress, notificationStatus, "", "GetWebToken");
			if (notificationStatus != NotificationStatus.WHITELISTED)
			{
				return null;
			}
		}
		if (string.IsNullOrEmpty(fromB.AppCode))
		{
			statusMsg = "Missing App Code.";
			notificationStatus = NotificationStatus.FAILED;
			LogRequest(fromB, iPAddress, notificationStatus, statusMsg, "GetWebToken");
			throw new MsgOnlyException(statusMsg);
		}
		try
		{
			string decryptedString = GetDecryptedString(fromB.AppCode);
			string[] array = decryptedString.Split("|");
			fromB.IMEI = array[0];
			fromB.EID = array[1];
			fromB.UserCode = array[2];
			fromB.Date = array[3];
			if (string.IsNullOrEmpty(fromB.IMEI) || string.IsNullOrEmpty(fromB.EID) || string.IsNullOrEmpty(fromB.UserCode) || string.IsNullOrEmpty(fromB.Date))
			{
				throw new MsgOnlyException("");
			}
			if (fromB.Date != GetTodayString() && fromB.Date != GetYesterdayString())
			{
				throw new MsgOnlyException("");
			}
		}
		catch (Exception)
		{
			statusMsg = "Unable to decrypt app code.";
			notificationStatus = NotificationStatus.ENCRYPTIONERROR;
			fromB.AppCode = "";
			LogRequest(fromB, iPAddress, notificationStatus, statusMsg, "GetWebToken");
			throw new MsgOnlyException(statusMsg);
		}
		fromB.DBSHORTNAME = GetShortName(fromB.EID);
		if (string.IsNullOrEmpty(fromB.DBSHORTNAME))
		{
			statusMsg = "Short Name retrieval failed.";
			notificationStatus = NotificationStatus.FAILED;
			LogRequest(fromB, iPAddress, notificationStatus, statusMsg, "GetWebToken");
			throw new MsgOnlyException(statusMsg);
		}
		notificationStatus = CheckBlocked(fromB.IMEI, iPAddress, fromB.UserCode, fromB.DBSHORTNAME);
		if (notificationStatus != NotificationStatus.SUCCESS)
		{
			LogRequest(fromB, iPAddress, notificationStatus, "", "GetWebToken");
			if (notificationStatus != NotificationStatus.WHITELISTED)
			{
				return null;
			}
		}
		int userid = -1;
		int empid = -1;
		GetUserIdEmpID(fromB.UserCode, ref userid, ref empid);
		string text = jwtAuth.NotificationWebToken(fromB.DBSHORTNAME, fromB.EID, fromB.UserCode, userid, fromB.OrgId, empid, fromB.PayrollId, fromB.Redirect, fromB.TheId, fromB.TheVal, iPAddress.TheIPAddress, fromB.Proc);
		if (text == null)
		{
			statusMsg = "Token retrieval failed.";
			notificationStatus = NotificationStatus.FAILED;
		}
		LogRequest(fromB, iPAddress, notificationStatus, statusMsg, "GetWebToken");
		if (text == null)
		{
			return Unauthorized();
		}
		return Ok(text);
	}

	private IPAddress GetIPAddress()
	{
		IPAddress iPAddress = new IPAddress();
		iPAddress.TheIPAddress = HttpContext.Connection.RemoteIpAddress.ToString();
		if (HttpContext.Request.Headers.TryGetValue("X-Forwarded-For", out var value))
		{
			string text = value.FirstOrDefault();
			if (!string.IsNullOrWhiteSpace(text))
			{
				iPAddress.XForIpAddress = text.Split(',').First().Trim();
			}
		}
		return iPAddress;
	}

	private string GetLogParms(object obj)
	{
		PropertyInfo[] properties = obj.GetType().GetProperties();
		string text = "";
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			LogParmsAttribute customAttribute = propertyInfo.GetCustomAttribute<LogParmsAttribute>();
			if (customAttribute == null)
			{
				continue;
			}
			object value = propertyInfo.GetValue(obj, null);
			bool flag = true;
			if (propertyInfo.PropertyType == typeof(string))
			{
				if (string.IsNullOrEmpty((string)propertyInfo.GetValue(obj)))
				{
					flag = false;
				}
			}
			else if (propertyInfo.PropertyType == typeof(long) && (long)propertyInfo.GetValue(obj) == -1)
			{
				flag = false;
			}
			if (flag)
			{
				text = text + ((text == "") ? "" : ", ") + $"{propertyInfo.Name}: {value}";
			}
		}
		return text;
	}

	private RSAParameters FromXmlString(string xmlString)
	{
		RSAParameters result = default;
		XDocument xDocument = XDocument.Parse(xmlString);
		XElement xElement = xDocument.Root.Element("RSAKeyValue");
		result.Modulus = Convert.FromBase64String(xElement.Element("Modulus").Value);
		result.Exponent = Convert.FromBase64String(xElement.Element("Exponent").Value);
		if (xElement.Element("P") != null)
		{
			result.P = Convert.FromBase64String(xElement.Element("P").Value);
			result.Q = Convert.FromBase64String(xElement.Element("Q").Value);
			result.DP = Convert.FromBase64String(xElement.Element("DP").Value);
			result.DQ = Convert.FromBase64String(xElement.Element("DQ").Value);
			result.InverseQ = Convert.FromBase64String(xElement.Element("InverseQ").Value);
			result.D = Convert.FromBase64String(xElement.Element("D").Value);
		}
		return result;
	}

	private byte[] CreateSignature(string data, RSACryptoServiceProvider rsa)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(data);
		using SHA256 sHA = SHA256.Create();
		byte[] rgbHash = sHA.ComputeHash(bytes);
		return rsa.SignHash(rgbHash, CryptoConfig.MapNameToOID("SHA256"));
	}

	private string GetSecretMessage(string IMEI)
	{
		return IMEI + "|DelvinSmart_hy!8*M|" + GetTodayString();
	}

	private string GetAppMessage(string IMEI, bool today = true)
	{
		return IMEI + "|DelvinSmart$|" + (today ? GetTodayString() : GetYesterdayString());
	}

	private string GetTodayString()
	{
		return DateTime.Now.ToString("dd/MM/yyyy");
	}

	private string GetYesterdayString()
	{
		return DateTime.Now.AddDays(-1.0).ToString("dd/MM/yyyy");
	}

	private PublicKey GetPublicKey(string IMEI)
	{
		string dbShortName = "USERS";
		string text = "";
		PublicKey publicKey = new PublicKey();
		string secretMessage = GetSecretMessage(IMEI);
		string text2 = "";
		string text3 = "";
		PrivatePublicKey dBKeys = GetDBKeys();
		XmlDocument xmlDocument = new XmlDocument();
		XmlDocument xmlDocument2 = new XmlDocument();
		using RSACryptoServiceProvider rSACryptoServiceProvider = (dBKeys.hasPK ? new RSACryptoServiceProvider() : new RSACryptoServiceProvider(2048));
		if (dBKeys.hasPK)
		{
			XDocument xDocument = JsonConvert.DeserializeXNode(dBKeys.priKJS, "Root");
			text3 = xDocument.ToString();
			RSAParameters parameters = FromXmlString(text3);
			rSACryptoServiceProvider.ImportParameters(parameters);
		}
		else
		{
			text2 = rSACryptoServiceProvider.ToXmlString(includePrivateParameters: false);
			text3 = rSACryptoServiceProvider.ToXmlString(includePrivateParameters: true);
			xmlDocument.LoadXml(text2);
			xmlDocument2.LoadXml(text3);
			dBKeys.pubKJS = JsonConvert.SerializeXmlNode(xmlDocument, Newtonsoft.Json.Formatting.Indented);
			dBKeys.priKJS = JsonConvert.SerializeXmlNode(xmlDocument2, Newtonsoft.Json.Formatting.Indented);
			object[] parms = new object[4] { "@publicKey", dBKeys.pubKJS, "@privateKey", dBKeys.priKJS };
			text = "INSERT INTO NOTIFICATIONKEYS (PUBLICKEY, PRIVATEKEY, SYSDATE)\r\n                        values (@publicKey, @privateKey, CONVERT(nvarchar(55), GETDATE(), 107))";
			DatabaseAdapter.ExecuteNonQuery(text, parms, dbShortName);
		}
		byte[] inArray = CreateSignature(secretMessage, rSACryptoServiceProvider);
		publicKey.PublicKeyJSon = dBKeys.pubKJS;
		publicKey.Signature = Convert.ToBase64String(inArray);
		return publicKey;
	}

	private PrivatePublicKey GetDBKeys(bool forDecryptOnly = false)
	{
		string dbShortName = "USERS";
		string text = "";
		PrivatePublicKey privatePublicKey = new PrivatePublicKey();
		if (_privatePublicKey != null)
		{
			privatePublicKey = _privatePublicKey;
		}
		else
		{
			object[] parms = new object[2] { "@forDecryptOnly", forDecryptOnly };
			text = "\r\n                    declare @toDay datetime;\r\n                    declare @yesterdayDay datetime;\r\n\r\n                    set @toDay = CONVERT(nvarchar(55), GETDATE(), 107)\r\n                    set @yesterdayDay = CONVERT(nvarchar(55), dateadd(d, -1, GETDATE()), 107)\r\n\r\n                    delete from \r\n                    [NOTIFICATIONKEYS]\r\n                    where SYSDATE < DATEADD(WEEK, -1, getDate())\r\n\r\n                    select TOP 2 PUBLICKEY, PRIVATEKEY\r\n                    from [NOTIFICATIONKEYS]\r\n                    where SYSDATE = @toDay\r\n                    or (SYSDATE = @yesterdayDay and @forDecryptOnly = 1)\r\n                    ORDER BY TID desc\r\n                ";
			DataSet dataSet = DatabaseAdapter.GetDataSet(text, parms, dbShortName);
			try
			{
				if (dataSet.Tables.Count == 1 && dataSet.Tables[0].Rows.Count >= 1)
				{
					privatePublicKey.hasPK = true;
					DataRow dataRow = dataSet.Tables[0].Rows[0];
					privatePublicKey.pubKJS = dataRow["PUBLICKEY"].ToString();
					privatePublicKey.priKJS = dataRow["PRIVATEKEY"].ToString();
					if ((dataSet.Tables[0].Rows.Count > 1) & forDecryptOnly)
					{
						dataRow = dataSet.Tables[0].Rows[1];
						privatePublicKey.pubKJS2 = dataRow["PUBLICKEY"].ToString();
						privatePublicKey.priKJS2 = dataRow["PRIVATEKEY"].ToString();
					}
				}
			}
			finally
			{
				((IDisposable)dataSet)?.Dispose();
			}
			privatePublicKey.pubKJS = privatePublicKey.pubKJS.Replace("\r", "").Replace("\n", "");
			privatePublicKey.priKJS = privatePublicKey.priKJS.Replace("\r", "").Replace("\n", "");
			privatePublicKey.pubKJS2 = privatePublicKey.pubKJS2.Replace("\r", "").Replace("\n", "");
			privatePublicKey.priKJS2 = privatePublicKey.priKJS2.Replace("\r", "").Replace("\n", "");
			_privatePublicKey = privatePublicKey;
		}
		return privatePublicKey;
	}

	private string GetDecryptedString(string encStr)
	{
		PrivatePublicKey dBKeys = GetDBKeys(forDecryptOnly: true);
		string result = "";
		string text = "";
		if (dBKeys.hasPK)
		{
			using RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(2048);
			XDocument xDocument = JsonConvert.DeserializeXNode(dBKeys.priKJS, "Root");
			text = xDocument.ToString();
			RSAParameters parameters = FromXmlString(text);
			rSACryptoServiceProvider.ImportParameters(parameters);
			try
			{
				byte[] bytes = rSACryptoServiceProvider.Decrypt(Convert.FromBase64String(encStr), fOAEP: false);
				result = Encoding.UTF8.GetString(bytes);
			}
			catch (Exception)
			{
				result = "";
				if (dBKeys.priKJS2 != "")
				{
					xDocument = JsonConvert.DeserializeXNode(dBKeys.priKJS2, "Root");
					text = xDocument.ToString();
					parameters = FromXmlString(text);
					rSACryptoServiceProvider.ImportParameters(parameters);
					try
					{
						byte[] bytes2 = rSACryptoServiceProvider.Decrypt(Convert.FromBase64String(encStr), fOAEP: false);
						result = Encoding.UTF8.GetString(bytes2);
					}
					catch (Exception)
					{
						result = "";
					}
				}
			}
		}
		return result;
	}

	private User GetUserCode(NotificationBodySetUser fromB)
	{
		string dbShortName = "USERS";
		IPAddress iPAddress = GetIPAddress();
		bool flag = false;
		bool flag2 = false;
		int num = -1;
		int num2 = -1;
		if (!string.IsNullOrEmpty(fromB.Login) && !string.IsNullOrEmpty(fromB.Password) && !string.IsNullOrEmpty(fromB.EID))
		{
			flag = true;
		}
		if (!string.IsNullOrEmpty(fromB.EmpNumber) && !string.IsNullOrEmpty(fromB.EmpCode))
		{
			flag2 = true;
		}
		if (flag)
		{
			DelvinsmartUser user = Infrastructure.GetUser(fromB.DBSHORTNAME, fromB.Login, fromB.Password);
			if (user.UserId == -1)
			{
				return null;
			}
			num = (int)user.UserId;
		}
		if (flag2)
		{
			DelvinsmartEmployee employee = Infrastructure.GetEmployee(fromB.DBSHORTNAME, fromB.EmpNumber, fromB.EmpCode);
			if (employee.EmpId == -1)
			{
				return null;
			}
			num2 = (int)employee.EmpId;
		}
		object[] parms = new object[16]
		{
			"@imei", fromB.IMEI, "@deviceName", fromB.DeviceName, "@userid", num, "@empid", num2, "@shortname", fromB.DBSHORTNAME,
			"@eid", fromB.EID, "@empNumber", fromB.EmpNumber, "@empCode", fromB.EmpCode
		};
		string sql = "\r\n                declare @sql nvarchar(max)\r\n                declare @userCode nvarchar(25)\r\n                declare @notificationCode nvarchar(25)\r\n                declare @cc int\r\n                declare @hasErr BIT\r\n                declare @isEmp bit\r\n                declare @isUser bit\r\n\r\n                declare @table table (USERCODE nvarchar(25), USERNAME nvarchar(100), NOTIFICATIONCODE nvarchar(25))\r\n        \r\n                set @isUser = 0\r\n                set @isEmp = 0\r\n\r\n                if isnull(@eid, '') = '' and isnull(@empCode, '') <> '' and isnull(@empNumber, '') <> ''\r\n\t\t\t\tBEGIN\r\n\t\t\t\t\tselect @isEmp = 1, @eid = rtrim(EID) from EORGS where SHORTNAME = @shortname\r\n\r\n\t\t\t\t\tset @sql = 'select @empid = EMP.EMPID \r\n\t\t\t\t\t\t\t\tfrom BSBS_'+ @shortName +'.dbo.EMPLOYEES EMP\r\n\t\t\t\t\t\t\t\tINNER JOIN BSBS_'+ @shortName +'.dbo.NOTIFICATIONEMPCODE NC ON EMP.EMPID = NC.EMPID \r\n\t\t\t\t\t\t\t\t\tAND NC.ACTIVE = 1\r\n\t\t\t\t\t\t\t\t\tAND NC.TODATE >= GETDATE()\r\n\t\t\t\t\t\t\t\tWHERE EMP.EMPNUMBER = '''+ @empNumber +''' \r\n\t\t\t\t\t\t\t\t\tAND EMP.TERMDATE is null \r\n\t\t\t\t\t\t\t\t\tAND NC.EMPCODE = '''+ SUBSTRING(@empCode, 4, LEN(@empCode) - 3) +'''\r\n\t\t\t\t\t\t\t\t'\r\n\t\t\t\t\tEXEC sp_executesql @sql, N'@empid INT OUTPUT', @empid OUTPUT;\r\n\t\t\t\tEND\r\n\r\n                if isnull(@userid, -1) <> -1\r\n                BEGIN\r\n                    set @isUser = 1\r\n\t\t\t\tEND \r\n\r\n                if @isUser = 1\r\n\t\t\t\tBEGIN\r\n\t\t\t\t\tset @sql = 'select rtrim(USERNAME) from BSBS_'+ @shortName +'.dbo.USERS WHERE [USERID] = '+ cast(@userid as nvarchar(10)) +' AND [LOCKED] = 0 '\r\n\t\t\t\tEND \r\n\t\t\t\t\r\n                if @isUser = 0 and @isEmp = 1\r\n\t\t\t\tBEGIN\r\n\t\t\t\t\tset @sql = 'select rtrim(EMPNAME) from BSBS_'+ @shortName +'.dbo.EMPLOYEES WHERE [EMPID] = '+ cast(@empid as nvarchar(10)) +' '\r\n\t\t\t\tEND\r\n\r\n                insert into @table (USERNAME)\r\n                exec(@sql)\r\n\r\n                select @userCode = USERCODE,\r\n                @notificationCode = NOTIFICATIONCODE\r\n                FROM NOTIFICATIONUSERCODE\r\n                WHERE IMEI = @imei\r\n                AND EID = @eid\r\n                AND isnull(USERID, -1) = isnull(@userid, -1) \r\n                AND isnull(EMPID, -1) = isnull(@empid,-1)\r\n\r\n                if isnull(@userCode, '') <> ''\r\n                BEGIN\r\n\t                update @table SET USERCODE = @userCode\r\n                END \r\n\r\n                if isnull(@notificationCode, '') <> ''\r\n                BEGIN\r\n\t                update @table SET NOTIFICATIONCODE = @notificationCode\r\n                END \r\n\r\n                if (select count(*) from @table) > 0 and isnull(@userCode, '') = ''\r\n                BEGIN\r\n\t                set @userCode = '' \r\n                    set @hasErr = 0\r\n\r\n\t                WHILE @hasErr = 0 and ((select count(*) from NOTIFICATIONUSERCODE where USERCODE = @userCode) > 0 or @userCode = '')\r\n\t                BEGIN\r\n\t\t                set @userCode = '' \r\n                        BEGIN TRY\r\n                            SET @sql = 'EXEC ' + QUOTENAME('BSBS_' + @shortName) + '.dbo.prc_RandomCharacters 25, 0, 1, 0, 0, @userCode OUTPUT';\r\n                            EXEC sp_executesql @sql, N'@userCode nvarchar(25) OUTPUT', @userCode OUTPUT;\r\n\t\t\t\t\t    END TRY\r\n\t\t\t\t\t    BEGIN CATCH\r\n\t\t\t\t\t\t    SET @hasErr = 1\r\n\t\t\t\t\t    END CATCH\r\n\t                END\r\n\r\n\t                INSERT INTO NOTIFICATIONUSERCODE(IMEI, EID, USERCODE, USERID, EMPID, DEVICENAME, NOTIFICATIONCODE)\r\n\t                VALUES (@imei, rtrim(@eid), @userCode, isnull(@userid, -1), isnull(@empid, -1), isnull(@deviceName, ''), '')\r\n\r\n                    select @sql = 'INSERT INTO BSBS_'+ @shortName +'.dbo.NOTIFICATIONUSERCODE (IMEI, USERCODE, USERID, EMPID) VALUES (''' + @imei + ''', ''' + @userCode + ''', ' + cast(isnull(@userid, -1) as nvarchar(10)) + ', ' + cast(isnull(@empid, -1) as nvarchar(10)) + ') '\r\n\t                \r\n\t                exec(@sql)\r\n\r\n\t                update @table SET USERCODE = @userCode\r\n                END\r\n\r\n                if (select count(*) from @table) > 0 and isnull(@userCode, '') <> '' and isnull(@notificationCode, '') = ''\r\n                BEGIN\r\n\t                set @notificationCode = '' \r\n                    set @hasErr = 0\r\n\r\n\t                WHILE @hasErr = 0 and ((select count(*) from NOTIFICATIONUSERCODE where NOTIFICATIONCODE = @notificationCode) > 0 or @notificationCode = '')\r\n\t                BEGIN\r\n\t\t                set @notificationCode = ''\r\n\t\t                \r\n                        BEGIN TRY\r\n                            SET @sql = 'EXEC ' + QUOTENAME('BSBS_' + @shortName) + '.dbo.prc_RandomCharacters 25, 0, 1, 0, 0, @notificationCode OUTPUT';\r\n                            EXEC sp_executesql @sql, N'@notificationCode nvarchar(25) OUTPUT', @notificationCode OUTPUT;\r\n\t\t\t\t\t    END TRY\r\n\t\t\t\t\t    BEGIN CATCH\r\n\t\t\t\t\t\t    SET @hasErr = 1\r\n\t\t\t\t\t    END CATCH\r\n\t                END\r\n\r\n\t                UPDATE NOTIFICATIONUSERCODE \r\n                    SET NOTIFICATIONCODE = @notificationCode\r\n                    WHERE USERCODE = @userCode\r\n\r\n\t                update @table SET NOTIFICATIONCODE = @notificationCode\r\n                END\r\n                \r\n \r\n                select rtrim(@eid) [EID], USERCODE [USERCODE], USERNAME [USERNAME], NOTIFICATIONCODE [NOTIFICATIONCODE]\r\n                FROM @table\r\n            ";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql, parms, dbShortName);
		User user2 = new User();
		if (dataSet.Tables.Count == 1 && dataSet.Tables[0].Rows.Count > 0)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			user2.EID = dataRow["EID"].ToString();
			user2.UserCode = dataRow["USERCODE"].ToString();
			user2.UserName = dataRow["USERNAME"].ToString();
			user2.NotificationCode = dataRow["NOTIFICATIONCODE"].ToString();
		}
		return user2;
	}

	private ConfigResults GetConfigDB(NotificationBodyGet fromB)
	{
		string dBSHORTNAME = fromB.DBSHORTNAME;
		object[] parms = new object[4] { "@userCode", fromB.UserCode, "@shortName", dBSHORTNAME };
		string text = " \r\n                declare @userId int \r\n                declare @empId int \r\n                declare @IISAPP nvarchar(50)\r\n                declare @accCntr int\r\n                declare @posCntr int\r\n                declare @wgsCntr int\r\n                declare @isEmp bit\r\n                declare @isUser bit\r\n        \r\n                set @userId = -1\r\n                set @empId = -1\r\n                set @IISAPP = 'acc'\r\n                set @accCntr = 0\r\n                set @posCntr = 0\r\n                set @wgsCntr = 0\r\n                set @isEmp = 0\r\n                set @isUser = 0\r\n\r\n                SELECT @userId = isnull(USERID, -1), @empId = isnull(EMPID, -1) from NOTIFICATIONUSERCODE where usercode = isnull(@userCode, '')\r\n                SELECT TOP 1 @IISAPP = rtrim(IISAPP) from BSBS_USERS.dbo.UPDATERCONFIG where [SYS] = 'Accounts' and SHORTNAME = @shortName\r\n                        \r\n                select @accCntr = count(*) from USERSINBORG WHERE USERID = @userId\r\n                select @posCntr = count(*) from USERSINBORGP WHERE USERID = @userId\r\n                select @wgsCntr = count(*) from USERSINPAYROLL WHERE USERID = @userId\r\n\r\n                if @empId <> -1 BEGIN SET @isEmp = 1 END \r\n                if @userId <> -1 BEGIN SET @isUser = 1 END \r\n            ";
		text += "\r\n                select\r\n                'button' [Type],\r\n                'Accounts Login' [Name],\r\n                '' [Api],\r\n                -1 [LinkApiParms],\r\n                'text' [URLType],\r\n                '/'+ @IISAPP +'/NotificationLanding.aspx' [URL],\r\n                '/'+ replace(@IISAPP, 'acc', 'api') +'/Notifications/GetWebTokenLogin' [URLJWT],\r\n                1 [LinkURLJWTParms],\r\n                '' [Display1type],\r\n                '' [Display1],\r\n                '' [Display2type],\r\n                '' [Display2],\r\n                '' [Display3type],\r\n                '' [Display3]\r\n\t\t\t\tWHERE @accCntr > 0\r\n                and @isUser = 1 \r\n\r\n                UNION ALL\r\n\r\n                select \r\n                'button' [Type],\r\n                'Mobile Login' [Name],\r\n                '' [Api],\r\n                1 [LinkApiParms],\r\n                'text' [URLType],\r\n                '/'+ replace(@IISAPP, 'acc', 'mobi') +'/NotificationLanding.aspx' [URL],\r\n                '/'+ replace(@IISAPP, 'acc', 'api') +'/Notifications/GetWebTokenLogin' [URLJWT],\r\n                -1 [LinkURLJWTParms],\r\n                '' [Display1type],\r\n                '' [Display1],\r\n                '' [Display2type],\r\n                '' [Display2],\r\n                '' [Display3type],\r\n                '' [Display3]\r\n\t\t\t\tWHERE @posCntr > 0\r\n                and @isUser = 1 \r\n\r\n                UNION ALL\r\n\r\n                select \r\n                'button' [Type],\r\n                'Procurement Login' [Name],\r\n                '' [Api],\r\n                1 [LinkApiParms],\r\n                'text' [URLType],\r\n                '/'+ replace(@IISAPP, 'acc', 'pos') +'/NotificationLanding.aspx' [URL],\r\n                '/'+ replace(@IISAPP, 'acc', 'api') +'/Notifications/GetWebTokenLogin' [URLJWT],\r\n                -1 [LinkURLJWTParms],\r\n                '' [Display1type],\r\n                '' [Display1],\r\n                '' [Display2type],\r\n                '' [Display2],\r\n                '' [Display3type],\r\n                '' [Display3]\r\n\t\t\t\tWHERE @posCntr > 0\r\n                and @isUser = 1 \r\n\r\n                UNION ALL\r\n\r\n                select \r\n                'button' [Type],\r\n                'Payroll Self-help' [Name],\r\n                '' [Api],\r\n                1 [LinkApiParms],\r\n                'text' [URLType],\r\n                '/'+ replace(@IISAPP, 'acc', 'wgs') +'/NotificationLanding.aspx' [URL],\r\n                '/'+ replace(@IISAPP, 'acc', 'api') +'/Notifications/GetWebTokenLogin' [URLJWT],\r\n                -1 [LinkURLJWTParms],\r\n                '' [Display1type],\r\n                '' [Display1],\r\n                '' [Display2type],\r\n                '' [Display2],\r\n                '' [Display3type],\r\n                '' [Display3]\r\n                WHERE @isEmp = 1 \r\n\t\t\t\t/*where @wgsCntr > 0*/\r\n\r\n                UNION ALL\r\n\r\n                select \r\n                'api' [Type],\r\n                'Get Notifications' [Name],\r\n                '/'+ replace(@IISAPP, 'acc', 'api') +'/Notifications/GetNotifications' [Api],\r\n                1 [LinkApiParms],\r\n                'api' [URLType],\r\n                'path' [URL],\r\n                '/'+ replace(@IISAPP, 'acc', 'api') +'/Notifications/GetWebToken' [URLJWT],\r\n                2 [LinkURLJWTParms],\r\n                'api' [Display1type],\r\n                'detail' [Display1],\r\n                'api' [Display2type],\r\n                'amount' [Display2],\r\n                'api' [Display3type],\r\n                'linecount' [Display3]\r\n                WHERE @isEmp = 1 \r\n                OR @isUser = 1\r\n                \r\n                SELECT 1 [Link], 'userCode' [Name], 'internal' [Type], 'userCode' [Value]\r\n\r\n                union all\r\n \r\n                SELECT 2 [Link], 'userCode' [Name], 'internal' [Type], 'userCode' [Value]\r\n                union all\r\n                SELECT 2 [Link], 'orgId' [Name], 'api' [Type], 'orgId' [Value]\r\n                union all\r\n                SELECT 2 [Link], 'payrollId' [Name], 'api' [Type], 'payrollId' [Value]\r\n                union all\r\n                SELECT 2 [Link], 'redirect' [Name], 'api' [Type], 'redirect' [Value]\r\n                union all\r\n                SELECT 2 [Link], 'theId' [Name], 'api' [Type], 'theId' [Value]\r\n                union all\r\n                SELECT 2 [Link], 'theVal' [Name], 'api' [Type], 'theVal' [Value] \r\n            ";
		DataSet dataSet = DatabaseAdapter.GetDataSet(text, parms, dBSHORTNAME);
		if (dataSet.Tables.Count != 2)
		{
			return null;
		}
		try
		{
			List<Config> list = Infrastructure.DataTableToList<Config>(dataSet.Tables[0]);
			List<APIParams> source = Infrastructure.DataTableToList<APIParams>(dataSet.Tables[1]);
			foreach (Config _c in list)
			{
				_c.ApiParms = source.Where((APIParams d) => d.Link == _c.LinkApiParms).ToList();
				_c.URLParms = source.Where((APIParams d) => d.Link == _c.LinkURLJWTParms).ToList();
			}
			ConfigResults configResults = new ConfigResults();
			configResults.notificationConfig = list;
			return configResults;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private NotificationResults GetNotificationsDB(NotificationBodyGet fromB, bool countOnly)
	{
		string dBSHORTNAME = fromB.DBSHORTNAME;
		object[] parms = new object[6] { "@userCode", fromB.UserCode, "@countOnly", countOnly, "@shortName", dBSHORTNAME };
		string text = " \r\n                declare @userId int \r\n                declare @empId int \r\n                declare @IISAPP nvarchar(50)\r\n                declare @isUser bit\r\n                declare @isEmp bit\r\n\r\n                set @isUser = 0\r\n                set @isEmp = 0\r\n                set @userId = -1\r\n                set @empId = -1\r\n                set @IISAPP = 'acc'\r\n        \r\n                SELECT @userId = isnull(USERID, -1), @empId = isnull(EMPID, -1) from NOTIFICATIONUSERCODE where usercode = isnull(@userCode, '')                \r\n                SELECT TOP 1 @IISAPP = rtrim(IISAPP) from BSBS_USERS.dbo.UPDATERCONFIG where [SYS] = 'Accounts' and SHORTNAME = @shortName\r\n\r\n                if @empId <> -1 BEGIN SET @isEmp = 1 END \r\n                if @userId <> -1 BEGIN SET @isUser = 1 END \r\n            ";
		text += ApprovalsRepository.GetWorkflowApprovalsQuery();
		text += ApprovalsRepository.GetDiaryEntriesQuery();
		text += ApprovalsRepository.GetPayslipsQuery();
		text += "\r\n                if isnull(@countOnly, 0) = 0\r\n                BEGIN\r\n                    select [Proc], [ProcName], \r\n                    BORGID [OrgId], -1 [PayrollId], \r\n                    CASE \r\n                        WHEN [PROC] = 'REQ' THEN 'Requisition'\r\n                        WHEN [PROC] = 'DEL' THEN 'Deliveries'\r\n                        ELSE 'ApprovalMaster'\r\n                    END AS [Redirect],\r\n                    HEADERID [TheId], '' [TheVal], \r\n                    CASE \r\n                        WHEN CHARINDEX('Number:', DETAIL) > 0 and CHARINDEX('Number:', DETAIL) < 2\r\n                        THEN STUFF(DETAIL, CHARINDEX('Number:', DETAIL), 7, 'Ref:') \r\n                        ELSE DETAIL \r\n                    END [Detail], \r\n                    AMOUNT [Amount], LINES [Linecount],\r\n                    CASE \r\n                        WHEN [PROC] = 'REQ' THEN '/'+ replace(@IISAPP, 'acc', 'mobi') +'/NotificationLanding.aspx' \r\n                        WHEN [PROC] = 'DEL' THEN '/'+ replace(@IISAPP, 'acc', 'pos') +'/NotificationLanding.aspx' \r\n                        ELSE '/'+ @IISAPP +'/NotificationLanding.aspx'\r\n                    END AS [Path]\r\n                    from @tempApprovals\r\n                    cross apply (select count(ATTACHMENTS.ID) num from ATTACHMENTS WHERE ATTACHMENTS.REFTABLE = [TABLENAME] and ATTACHMENTS.REFKEY = cast(HEADERID as nvarchar(500))) A\r\n                    WHERE @isUser = 1\r\n\r\n                    union all \r\n                        \r\n                    select [Proc], [ProcName], \r\n                    BORGID [OrgId], -1 [PayrollId], 'Diary' [Redirect], HEADERID [TheId], '' [TheVal], \r\n                    DETAIL [Detail], \r\n                    AMOUNT [Amount], LINES [Linecount],\r\n                    '/'+ replace(@IISAPP, 'acc', 'mobi') +'/NotificationLanding.aspx' [Path]\r\n                    from @tempMobi\r\n                    WHERE @isUser = 1\r\n\r\n                    union all\r\n\r\n                    select [Proc], [ProcName], \r\n                    BORGID [OrgId], PAYROLLID [PayrollId], 'Payslip' [Redirect], HEADERID [TheId], '' [TheVal], \r\n                    DETAIL [Detail], \r\n                    AMOUNT [Amount], LINES [Linecount],\r\n                    '/'+ replace(@IISAPP, 'acc', 'wgs') +'/NotificationLanding.aspx' [Path]\r\n                    from @tempWgs\r\n                    WHERE @isEmp = 1\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    select '' [Proc], '' [ProcName], \r\n                    -1 [OrgId], -1 [PayrollId], '' [Redirect], -1 [TheId], '' [TheVal], 'Message Count' [Detail], -1.0 [Amount], count(*) [Linecount],\r\n                    '' [Path]\r\n                    from (\r\n                        select [Proc] from @tempApprovals WHERE @isUser = 1\r\n                        union all \r\n                        select [Proc] from @tempMobi WHERE @isUser = 1\r\n                        union all\r\n                        select [Proc] from @tempWgs WHERE @isEmp = 1\r\n                    ) T\r\n                        \r\n                END\r\n            ";
		text += "\r\n                delete from @tempApprovals\r\n                delete from @tempMobi\r\n                delete from @tempWgs\r\n            ";
		DataSet dataSet = DatabaseAdapter.GetDataSet(text, parms, dBSHORTNAME);
		List<NotificationResult> notifications = Infrastructure.DataTableToList<NotificationResult>(dataSet.Tables[0]);
		NotificationResults notificationResults = new NotificationResults();
		notificationResults.notifications = notifications;
		return notificationResults;
	}

	private NotificationBodyGet GetUserCodeFromNotificationCode(NotificationBodyGet fromB)
	{
		string dbShortName = "USERS";
		object[] parms = new object[2] { "@notificationCode", fromB.NotificationCode };
		string sql = "\r\n                SELECT NC.USERCODE [USERCODE], E.SHORTNAME [DBSHORTNAME], NC.IMEI [IMEI]\r\n                from NOTIFICATIONUSERCODE NC\r\n                LEFT OUTER JOIN EORGS E\r\n\t                ON NC.EID = E.EID\r\n                WHERE NC.NOTIFICATIONCODE = isnull(@notificationCode, '')\r\n            ";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql, parms, dbShortName);
		if (dataSet.Tables.Count == 1 && dataSet.Tables[0].Rows.Count > 0)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			fromB.UserCode = dataRow["USERCODE"].ToString();
			fromB.DBSHORTNAME = dataRow["DBSHORTNAME"].ToString();
		}
		return fromB;
	}

	private NotificationStatus CheckAppSecret(NotificationBodySetUser fromB)
	{
		string appMessage = GetAppMessage(fromB.IMEI);
		string decryptedString = GetDecryptedString(fromB.A);
		NotificationStatus result = NotificationStatus.FAILEDSECRET;
		if (!string.IsNullOrEmpty(decryptedString))
		{
			if (decryptedString == appMessage)
			{
				result = NotificationStatus.SUCCESS;
			}
			else
			{
				appMessage = GetAppMessage(fromB.IMEI, today: false);
				if (decryptedString == appMessage)
				{
					result = NotificationStatus.SUCCESS;
				}
			}
		}
		return result;
	}

	private NotificationStatus CheckSecureConnection()
	{
		NotificationStatus result = NotificationStatus.NOTSECURECONNECTION;
		if (Request.IsHttps)
		{
			result = NotificationStatus.SUCCESS;
		}
		return result;
	}

	private string GetShortName(string eid, string empCode = "")
	{
		string dbShortName = "USERS";
		string sql = "\r\n                    if isnull(@eid, '') = ''\r\n                    BEGIN\r\n                        select @eid = EID \r\n                        from NOTIFICATIONEMPEID\r\n                        where [PREFIX] = SUBSTRING(@empCode, 1, 2)\r\n                    END\r\n\r\n                    SELECT SHORTNAME \r\n                    from EORGS \r\n                    where EID = @eid\r\n                ";
		object[] parms = new object[4] { "@eid", eid, "@empCode", empCode };
		return (string)DatabaseAdapter.GetScalar(sql, parms, dbShortName);
	}

	private void GetUserIdEmpID(string usercode, ref int userid, ref int empid)
	{
		string dbShortName = "USERS";
		string sql = "SELECT USERID, EMPID from NOTIFICATIONUSERCODE where USERCODE = @usercode";
		object[] parms = new object[2] { "@usercode", usercode };
		DataTable table = DatabaseAdapter.GetTable(sql, parms, dbShortName);
		if (table.Rows.Count > 0)
		{
			userid = table.Rows[0]["USERID"].AsInt();
			empid = table.Rows[0]["EMPID"].AsInt();
		}
	}

	private NotificationStatus CheckBlocked(string IMEI, IPAddress ip, string userCode = "", string dbshortname = "")
	{
		string dbShortName = "USERS";
		object[] parms = new object[10] { "@imei", IMEI, "@tcpip", ip.TheIPAddress, "@tcpipx", ip.XForIpAddress, "@userCode", userCode, "@shortname", dbshortname };
		string sql = "\r\n                declare @isBlocked int\r\n                declare @isBlackListed int\r\n                declare @isWhiteListed int\r\n                declare @clearDate datetime\r\n                declare @active bit\r\n\r\n                set @active = 1\r\n\r\n                SELECT @active = isnull(ACTIVE, @active)\r\n                FROM BSBS_USERS.dbo.NOTIFICATIONBLOCKRULES   \r\n\r\n                set @isBlocked = 0\r\n                set @isBlackListed = 0\r\n                set @isWhiteListed = 0\r\n\r\n                select @clearDate = MAX(CLEARDATE)\r\n\t\t\t\tFROM NOTIFICATIONBLOCK\r\n\t\t\t\twhere NOTIFICATIONBLOCK.ACTIVE = 0\r\n\t\t\t\tAND (\r\n\t\t\t\t\tNOTIFICATIONBLOCK.IMEI = isnull(@imei, '-')\r\n\t\t\t\t\tor NOTIFICATIONBLOCK.TCPIP = isnull(@tcpip, '-')\r\n\t\t\t\t\tor NOTIFICATIONBLOCK.TCPIPX = isnull(@tcpipx, '-')\r\n\t\t\t\t\tor NOTIFICATIONBLOCK.USERCODE = isnull(@userCode, '-')\r\n\t\t\t\t)\r\n\r\n                if exists(\r\n\t\t\t\t    select top 1 BID from NOTIFICATIONBLOCK\r\n\t\t\t\t    where NOTIFICATIONBLOCK.ACTIVE = 1\r\n\t\t\t\t    AND (\r\n\t\t\t\t\t    NOTIFICATIONBLOCK.IMEI = isnull(@imei, '-')\r\n\t\t\t\t\t    or NOTIFICATIONBLOCK.TCPIP = isnull(@tcpip, '-')\r\n\t\t\t\t\t    or NOTIFICATIONBLOCK.TCPIPX = isnull(@tcpipx, '-')\r\n\t\t\t\t\t    or NOTIFICATIONBLOCK.USERCODE = isnull(@userCode, '-')\r\n\t\t\t\t    )\r\n                    AND NOTIFICATIONBLOCK.SYSDATE >= isnull(@clearDate, NOTIFICATIONBLOCK.SYSDATE)\r\n\t\t\t        AND @active = 1\r\n                )\r\n\t\t\t    BEGIN\r\n\t\t\t\t    set @isBlocked = 1\r\n\t\t\t    END \r\n\r\n\t\t\t    if exists(\r\n\t\t\t\t    select top 1 BID from NOTIFICATIONBLACKLIST \r\n\t\t\t\t    where NOTIFICATIONBLACKLIST.IMEI = isnull(@imei, '-')\r\n\t\t\t\t    or NOTIFICATIONBLACKLIST.TCPIP = isnull(@tcpip, '-')\r\n\t\t\t\t    or NOTIFICATIONBLACKLIST.TCPIP = isnull(@tcpipx, '-')\r\n\t\t\t\t    or NOTIFICATIONBLACKLIST.USERCODE = isnull(@userCode, '-')\r\n\t\t\t    )\r\n\t\t\t    BEGIN\r\n\t\t\t\t    set @isBlackListed = 1\r\n\t\t\t    END\r\n\r\n                IF isnull(@userCode, '') <> ''\r\n                BEGIN\r\n                    IF NOT EXISTS(\r\n                        select UID from NOTIFICATIONUSERCODE\r\n\t\t\t\t        where IMEI = isnull(@imei, '') \r\n\t\t\t\t        and USERCODE = isnull(@userCode, '')\r\n                    )\r\n\t\t\t        BEGIN\r\n\t\t\t\t        set @isBlocked = 1\r\n\t\t\t        END \r\n\t\t\t        ELSE \r\n\t\t\t        BEGIN \r\n\r\n                        declare @sql nvarchar(max)\r\n\t\t\t\t        declare @result int\r\n\r\n\t\t\t\t        set @result = 0\r\n\t\t\t\t        set @sql = '\r\n                            select @result = count(UID) \r\n                            from BSBS_'+ @shortname +'.dbo.NOTIFICATIONUSERCODE \r\n\t\t\t\t            where IMEI = isnull(@imei, '''') \r\n\t\t\t\t            and USERCODE = isnull(@userCode, '''') \r\n                            AND [ACTIVE] = 1\r\n                        '\r\n\r\n\t\t\t\t        EXEC sp_executesql @sql, N'@imei nvarchar(255), @userCode nvarchar(255), @result INT OUTPUT', @imei, @userCode, @result OUTPUT\r\n\r\n                        IF isnull(@result, 0) <> 1\r\n                        BEGIN\r\n\t\t\t\t            set @isBlocked = 1\r\n\t\t\t            END \r\n\t\t\t            ELSE\r\n\t\t\t            BEGIN \r\n\r\n                            IF @isBlocked = 1\r\n                            BEGIN\r\n                                set @result = 0\r\n\t\t\t\t                set @sql = '\r\n                                    select @result = count(UID) \r\n                                    from BSBS_'+ @shortname +'.dbo.NOTIFICATIONUSERCODE \r\n\t\t\t\t                    where IMEI = isnull(@imei, '''') \r\n\t\t\t\t                    and USERCODE = isnull(@userCode, '''') \r\n                                    AND [ACTIVE] = 1\r\n                                    AND [WHITELIST] = 1\r\n                                '\r\n\r\n\t\t\t\t                EXEC sp_executesql @sql, N'@imei nvarchar(255), @userCode nvarchar(255), @result INT OUTPUT', @imei, @userCode, @result OUTPUT\r\n\r\n                                IF isnull(@result, 0) = 1\r\n                                BEGIN\r\n\t\t\t\t                    set @isWhiteListed = 1\r\n\t\t\t                    END \r\n\t\t\t                END \r\n\t\t\t            END \r\n\t\t\t        END \r\n\r\n\t\t\t    END  \r\n\r\n                select @isBlocked [ISBLOCKED], @isBlackListed [ISBLACKLISTED], @isWhiteListed [ISWHITELISTED]\r\n            ";
		DataSet dataSet;
		DataRow dataRow;
		try
		{
			dataSet = DatabaseAdapter.GetDataSet(sql, parms, dbShortName);
			dataRow = dataSet.Tables[0].Rows[0];
		}
		catch (Exception)
		{
			return NotificationStatus.FAILED;
		}
		if (dataSet.Tables.Count == 1)
		{
			if (Convert.ToInt16(dataRow["ISBLACKLISTED"]) == 1)
			{
				return NotificationStatus.BLACKLISTED;
			}
			if (Convert.ToInt16(dataRow["ISBLOCKED"]) == 1)
			{
				if (Convert.ToInt16(dataRow["ISWHITELISTED"]) == 1)
				{
					return NotificationStatus.WHITELISTED;
				}
				return NotificationStatus.BLOCKED;
			}
			return NotificationStatus.SUCCESS;
		}
		return NotificationStatus.SUCCESS;
	}

	private void LogRequest(NotificationBody fromB, IPAddress ip, NotificationStatus status, string statusMsg = "", [CallerMemberName] string methodName = "")
	{
		string text = "";
		string dbShortName = "Users";
		string logParms = GetLogParms(fromB);
		object[] parms = new object[14]
		{
			"@imei",
			fromB.IMEI,
			"@ipAddress",
			ip.TheIPAddress,
			"@xForIpAddress",
			ip.XForIpAddress,
			"@methodName",
			methodName,
			"@parms",
			logParms,
			"@status",
			status.ToString(),
			"@statusMsg",
			statusMsg
		};
		text = "INSERT INTO NOTIFICATIONLOGS (\r\n                        IMEI, TCPIP, TCPIPX, ENDPOINT, PARMS, STATUS, STATUSMSG\r\n                    ) values (\r\n                        left(isnull(@imei, ''), 255), \r\n                        left(isnull(@ipAddress, ''), 255), \r\n                        left(isnull(@xForIpAddress, ''), 255), \r\n                        left(isnull(@methodName, ''), 255), \r\n                        isnull(@parms, ''), \r\n                        left(isnull(@status, ''), 50), \r\n                        isnull(@statusMsg, '')\r\n                    ) ";
		text = ((status == NotificationStatus.SUCCESS) ? (text + GetBlockSuccessChecks()) : (text + GetBlockChecks()));
		DatabaseAdapter.ExecuteNonQuery(text, parms, dbShortName);
	}

	private string GetBlockChecks()
	{
		string text = "";
		return "\r\n                declare @failMins int\r\n                declare @failCount int\r\n                declare @active bit\r\n\r\n                set @failMins = 30\r\n                set @failCount = 5\r\n                set @active = 1\r\n\r\n                SELECT @failCount = isnull(FAILCOUNT, @failCount), \r\n                    @failMins = isnull(FAILMINS, @failMins),\r\n                    @active = isnull(ACTIVE, @active)\r\n                FROM BSBS_USERS.dbo.NOTIFICATIONBLOCKRULES                \r\n\r\n                if @active = 1 and isnull(@status, '') not in ('SUCCESS', 'WHITELISTED')\r\n                BEGIN\r\n                    INSERT INTO NOTIFICATIONBLOCK (IMEI)\r\n                    select NOTIFICATIONLOGS.IMEI\r\n                    from NOTIFICATIONLOGS \r\n                    LEFT OUTER JOIN NOTIFICATIONBLOCK on NOTIFICATIONLOGS.IMEI = NOTIFICATIONBLOCK.IMEI AND NOTIFICATIONBLOCK.ACTIVE = 1\r\n                    WHERE NOTIFICATIONLOGS.ENDPOINT in ('GetPublicKey', 'SetUser', 'GetConfig', 'GetWebTokenLogin', 'GetNotifications', 'GetWebToken')\r\n                        AND NOTIFICATIONLOGS.STATUS not in ('SUCCESS', 'WHITELISTED')\r\n                        AND NOTIFICATIONLOGS.SYSDATE >= DATEADD(MINUTE, -@failMins, getdate()) \r\n                        AND isnull(NOTIFICATIONLOGS.IMEI, '') <> ''\r\n                        AND NOTIFICATIONLOGS.IMEI <> isnull(NOTIFICATIONBLOCK.IMEI, '')\r\n                    GROUP BY NOTIFICATIONLOGS.IMEI \r\n                    HAVING COUNT(NOTIFICATIONLOGS.IMEI) >= @failCount\r\n\r\n                    INSERT INTO NOTIFICATIONBLOCK (TCPIP)\r\n                    select NOTIFICATIONLOGS.TCPIP\r\n                    from NOTIFICATIONLOGS \r\n                    LEFT OUTER JOIN NOTIFICATIONBLOCK on NOTIFICATIONLOGS.TCPIP = NOTIFICATIONBLOCK.TCPIP AND NOTIFICATIONBLOCK.ACTIVE = 1\r\n                    WHERE NOTIFICATIONLOGS.ENDPOINT in ('GetPublicKey', 'SetUser', 'GetConfig', 'GetWebTokenLogin', 'GetNotifications', 'GetWebToken')\r\n                        AND NOTIFICATIONLOGS.STATUS not in ('SUCCESS', 'WHITELISTED')\r\n                        AND NOTIFICATIONLOGS.SYSDATE >= DATEADD(MINUTE, -@failMins, getdate()) \r\n                        AND isnull(NOTIFICATIONLOGS.TCPIP, '') <> ''\r\n                        AND NOTIFICATIONLOGS.TCPIP <> isnull(NOTIFICATIONBLOCK.TCPIP, '')\r\n                    GROUP BY NOTIFICATIONLOGS.TCPIP \r\n                    HAVING COUNT(NOTIFICATIONLOGS.TCPIP) >= @failCount\r\n\r\n                    INSERT INTO NOTIFICATIONBLOCK (TCPIPX)\r\n                    select NOTIFICATIONLOGS.TCPIPX\r\n                    from NOTIFICATIONLOGS \r\n                    LEFT OUTER JOIN NOTIFICATIONBLOCK on NOTIFICATIONLOGS.TCPIPX = NOTIFICATIONBLOCK.TCPIPX AND NOTIFICATIONBLOCK.ACTIVE = 1\r\n                    WHERE NOTIFICATIONLOGS.ENDPOINT in ('GetPublicKey', 'SetUser', 'GetConfig', 'GetWebTokenLogin', 'GetNotifications', 'GetWebToken')\r\n                        AND NOTIFICATIONLOGS.STATUS not in ('SUCCESS', 'WHITELISTED')\r\n                        AND NOTIFICATIONLOGS.SYSDATE >= DATEADD(MINUTE, -@failMins, getdate()) \r\n                        AND isnull(NOTIFICATIONLOGS.TCPIPX, '') <> ''\r\n                        AND NOTIFICATIONLOGS.TCPIPX <> isnull(NOTIFICATIONBLOCK.TCPIPX, '')\r\n                    GROUP BY NOTIFICATIONLOGS.TCPIPX \r\n                    HAVING COUNT(NOTIFICATIONLOGS.TCPIPX) >= @failCount\r\n                END\r\n            ";
	}

	private string GetBlockSuccessChecks()
	{
		string text = "";
		return "\r\n                declare @successMins int\r\n                declare @successCount int\r\n\r\n                set @successMins = 1\r\n                set @successCount = 20\r\n\r\n                INSERT INTO NOTIFICATIONBLOCK (IMEI, TCPIP, TCPIPX)\r\n                select max(NOTIFICATIONLOGS.IMEI), max(NOTIFICATIONLOGS.TCPIP), max(NOTIFICATIONLOGS.TCPIPX)\r\n                from NOTIFICATIONLOGS \r\n                WHERE NOTIFICATIONLOGS.STATUS = 'SUCCESS'\r\n                    AND NOTIFICATIONLOGS.SYSDATE >= DATEADD(MINUTE, -@successMins, getdate()) \r\n                GROUP BY NOTIFICATIONLOGS.IMEI, NOTIFICATIONLOGS.TCPIP, NOTIFICATIONLOGS.TCPIPX\r\n                HAVING COUNT(*) > @successCount\r\n            ";
	}
}
