using System.Collections.Generic;
using System.Data;
using DelvinsmartWebAPI.Data;
using DelvinsmartWebAPI.Models.System;

namespace DelvinsmartWebAPI.Repositories;

public class SystemRepository : ISystemRepository
{
	public DataSet GetRequisitionAndCategoryValidation(string reqId, string category, string shortName)
	{
		string text = "SELECT COUNT(REQID) [ReqCount] FROM [REQ] WHERE REQID = @ReqID ";
		List<object> list = new List<object> { "@ReqID", reqId };
		if (!string.IsNullOrEmpty(category))
		{
			list.Add("@LookupTypeCode");
			list.Add("POSAttachmentTypes");
			list.Add("@LookupValue");
			list.Add(category);
			text += " SELECT COUNT(LU.CODE) [LuCount] \r\n                                 FROM [LOOKUP] LU\r\n                                 INNER JOIN [LOOKUPTYPE] LUT ON LUT.ID = LU.LOOKUPTYPEID\r\n                                 WHERE LU.ISDELETED = 0 AND LUT.CODE = @LookupTypeCode AND LU.[VALUE] = @LookupValue ";
		}
		return DatabaseAdapter.GetDataSet(text, list.ToArray(), shortName);
	}

	public DataSet GetInvoicePendingAndCategoryValidation(string id, string category, string shortName)
	{
		string text = "Select count(ID) [InvCount] From InvoicePending where ID = @ID ";
		List<object> list = new List<object> { "ID", id };
		if (!string.IsNullOrEmpty(category))
		{
			list.Add("@LookupTypeCode");
			list.Add("ACCAttachmentTypes");
			list.Add("@LookupValue");
			list.Add(category);
			text += " SELECT COUNT(LU.CODE) [LuCount] \r\n                                 FROM [LOOKUP] LU\r\n                                 INNER JOIN [LOOKUPTYPE] LUT ON LUT.ID = LU.LOOKUPTYPEID\r\n                                 WHERE LU.ISDELETED = 0 AND LUT.CODE = @LookupTypeCode AND LU.[VALUE] = @LookupValue ";
		}
		return DatabaseAdapter.GetDataSet(text, list.ToArray(), shortName);
	}

	public string GetUserName(string userId, string shortName)
	{
		string sql = "SELECT RTRIM([USERNAME]) [UserName] FROM [USERS] WHERE [USERID] = @UserID ";
		object[] parms = new object[2] { "@UserID", userId };
		return DatabaseAdapter.GetScalar(sql, parms, shortName).AsString();
	}

	public string GetEid(string shortName)
	{
		string sql = "SELECT TOP 1 EID FROM EORGS WHERE SHORTNAME = @ShortName";
		object[] parms = new object[2] { "@ShortName", shortName };
		return DatabaseAdapter.GetScalar(sql, parms, "USERS").AsString();
	}

	public List<AttachmentCategory> GetAttachmentCategories(SystemEnums.System delvinsmartSystem, string shortName)
	{
		object[] parms = new object[2]
		{
			"@LookupTypeCode",
			delvinsmartSystem.ToString() + "AttachmentTypes"
		};
		string sql = "SELECT LU.[CODE] [Code], LU.[VALUE] [Value]\r\n                          FROM [LOOKUP] LU\r\n                          INNER JOIN [LOOKUPTYPE] LUT ON LUT.ID = LU.LOOKUPTYPEID\r\n                          WHERE LU.ISDELETED = 0 AND LUT.CODE = @LookupTypeCode\r\n                          ORDER BY LU.[VALUE]";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortName);
		return Infrastructure.DataTableToList<AttachmentCategory>(table);
	}
}
