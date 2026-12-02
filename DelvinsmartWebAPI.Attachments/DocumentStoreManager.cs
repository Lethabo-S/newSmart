using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Attachments;

public class DocumentStoreManager : IDocumentStoreManager
{
	public const string fileSizeFormat = "fs";

	public const decimal OneKiloByte = 1024m;

	public const decimal OneMegaByte = 1048576m;

	public const decimal OneGigaByte = 1073741824m;

	public static Func<IDataReader, string> make = (IDataReader reader) => reader["FILENAME"].AsString();

	public void UploadFileToDatabase(string fileName, string fileDescription, string fileCategory, string userName, string refTable, string refKey, string dbShortname)
	{
		string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
		string text2 = text + fileName;
		string empty = string.Empty;
		string empty2 = string.Empty;
		int fileId = 0;
		int num = 0;
		if (!File.Exists(text2))
		{
			return;
		}
		FileInfo fileInfo = new FileInfo(text2);
		num = fileInfo.Length.AsInt();
		empty = Path.GetExtension(text2);
		empty2 = GetMimeTypeFromExtension(empty);
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (FileStream fileStream = new FileStream(text2, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				fileStream.CopyTo(memoryStream);
			}
			DatabaseStore databaseStore = new DatabaseStore();
			databaseStore.SaveFile(ref fileId, fileName, empty2, memoryStream, "ATTACHMENTS", 300);
		}
		SaveUploadFileFileMetadata(fileId, fileName, num, fileDescription, fileCategory, userName, refTable, refKey, dbShortname);
	}

	public bool CanConnectToAttachmentDB(string dbShortname)
	{
		bool flag = false;
		try
		{
			bool flag2 = false;
			object[] parms = new object[2] { "@dbname", "BSBS_ATTACHMENTS" };
			string sql = "IF (EXISTS (SELECT name FROM master.dbo.sysdatabases WHERE ('[' + name + ']' = @dbname OR name = @dbname) and DATABASEPROPERTYEX(@dbname, 'Status') = 'ONLINE'))\r\n\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\tselect 1;\r\n\t\t\t\t\t\t\t\tEND\r\n\t\t\t\t\t\t\t\tELSE\r\n\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\tselect 0;\r\n\t\t\t\t\t\t\t\tEND";
			return Convert.ToBoolean(DatabaseAdapter.GetScalar(sql, parms, dbShortname, 300));
		}
		catch
		{
			return false;
		}
	}

	private string GetMimeTypeFromExtension(string extension)
	{
		string result = "application/octet-stream";
		switch (extension)
		{
		case ".docx":
			result = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
			break;
		case ".doc":
			result = "application/msword";
			break;
		case ".dot":
			result = "application/msword";
			break;
		case ".xls":
			result = "application/vnd.ms-excel";
			break;
		case ".xlsx":
			result = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
			break;
		case ".gif":
			result = "image/gif";
			break;
		case ".jpg":
			result = "image/jpeg";
			break;
		case ".jpeg":
			result = "image/jpeg";
			break;
		case ".png":
			result = "image/png";
			break;
		case ".pdf":
			result = "application/pdf";
			break;
		case ".ppt":
			result = "application/vnd.ms-powerpoint";
			break;
		case ".pps":
			result = "application/vnd.ms-powerpoint";
			break;
		case ".pot":
			result = "application/vnd.ms-powerpoint";
			break;
		case ".pptx":
			result = "application/vnd.openxmlformats-officedocument.presentationml.presentation";
			break;
		case ".ppsx":
			result = "application/vnd.openxmlformats-officedocument.presentationml.slideshow";
			break;
		case ".potx":
			result = "application/vnd.openxmlformats-officedocument.presentationml.template";
			break;
		case ".zip":
			result = "application/zip";
			break;
		}
		return result;
	}

	private void SaveUploadFileFileMetadata(int fileId, string fileName, int fileSize, string fileDescription, string fileCategory, string userName, string refTable, string refKey, string dbShortname)
	{
		List<object> list = new List<object>();
		StringBuilder stringDelviner = new StringBuilder();
		stringDelviner.Append("INSERT INTO [ATTACHMENTS] ([FileID], [FileName], [FileSize], [FileDescription], [FileCategory], [CreatedUser], [RefTable], [RefKey]) \r\n\t\t\t\tVALUES (@FileID, @FileName, @FileSize, @FileDescription, @FileCategory, @CreatedUser, @RefTable, @RefKey)");
		list.Add("@FileID");
		list.Add(fileId);
		list.Add("@FileName");
		list.Add(fileName);
		list.Add("@FileSize");
		list.Add(fileSize);
		list.Add("@FileDescription");
		list.Add(fileDescription);
		list.Add("@FileCategory");
		list.Add(fileCategory);
		list.Add("@CreatedUser");
		list.Add(userName);
		list.Add("@RefTable");
		list.Add(refTable);
		list.Add("@RefKey");
		list.Add(refKey);
		DatabaseAdapter.Insert(stringDelviner.ToString(), list.ToArray(), dbShortname, 300);
	}

	public decimal GetAttachmentMaxSize(string eid)
	{
		object obj = "";
		decimal result = 0m;
		string text = "";
		try
		{
			text = text + "EID: " + eid + "<BR/>";
			object[] parms = new object[2] { "@EID", eid };
			StringBuilder stringDelviner = new StringBuilder();
			stringDelviner.Append("SELECT [ATTCHMAXMB] FROM [EORGS] WHERE [EID] = @EID");
			obj = DatabaseAdapter.GetScalar(stringDelviner.ToString(), parms, "USERS", 300);
			text = text + "fileSizeStr: " + ((obj == null) ? "NULL" : obj.ToString()) + "<BR/>";
			if (obj != null && !Convert.IsDBNull(obj) && decimal.TryParse(obj.ToString(), out result))
			{
				return result;
			}
		}
		catch (Exception ex)
		{
			throw new Exception(text + ex.Message);
		}
		return result;
	}

	public void MarkAttachmentAsDeleted(int recordId, string userName, string dbShortname)
	{
		object[] parms = new object[4] { "@UserName", userName, "@ID", recordId };
		StringBuilder stringDelviner = new StringBuilder();
		stringDelviner.Append("UPDATE [ATTACHMENTS] SET [IsDeleted] = 1, [DeletedUser] = @UserName, [DeletedDate] = GETDATE() WHERE [ID] = @ID and [IsDeleted] = 0");
		DatabaseAdapter.Update(stringDelviner.ToString(), parms, dbShortname, 300);
	}

	public DataSet GetAttachments(string refTable, string refKey, bool viewDeleted, string dbShortname)
	{
		DataSet dataSet = null;
		object[] parms = new object[4] { "@RefTable", refTable, "@RefKey", refKey };
		StringBuilder stringDelviner = new StringBuilder();
		stringDelviner.Append("SELECT [ID], [FileID], [FileName], [FileSize], [FileDescription], \r\n\t\t\t\t\t\t\t\t[ToEmail], [FileCategory], [CreatedDate], [CreatedUser], [RefTable], [RefKey], \r\n\t\t\t\t\t\t\t\t[IsDeleted], [DeletedUser], [DeletedDate], [LastUpdateUser], [LastUpdateDate], FromDate, ToDate \r\n\t\t\t\t\t\t\t\tFROM [ATTACHMENTS] \r\n\t\t\t\t\t\t\t\tWHERE [RefTable] = @RefTable and [RefKey] = @RefKey ");
		if (viewDeleted)
		{
			stringDelviner.Append("and [IsDeleted] = 1");
		}
		else
		{
			stringDelviner.Append("and [IsDeleted] = 0");
		}
		return DatabaseAdapter.GetDataSet(stringDelviner.ToString(), parms, dbShortname, 300);
	}

	public DataSet GetChildAttachments(string refTable, string refKey, bool viewDeleted, string dbShortname)
	{
		DataSet dataSet = null;
		object[] parms = new object[4] { "@RefTable", refTable, "@RefKey", refKey };
		StringBuilder stringDelviner = new StringBuilder();
		stringDelviner.Append("SELECT [ID], [FileID], [FileName], [FileSize], [FileDescription], \r\n\t\t\t\t\t\t\t\t[FileCategory], [CreatedDate], [CreatedUser], [RefTable], [RefKey], \r\n\t\t\t\t\t\t\t\t[IsDeleted], [DeletedUser], [DeletedDate], [LastUpdateUser], [LastUpdateDate], FromDate, ToDate \r\n\t\t\t\t\t\t\t\tFROM [ATTACHMENTS] \r\n\t\t\t\t\t\t\t\tWHERE [RefTable] = @RefTable \r\n\t\t\t\t\t\t\t\tand [RefKey] like @RefKey + '%' and [RefKey] <> @RefKey ");
		if (viewDeleted)
		{
			stringDelviner.Append("and [IsDeleted] = 1 and [FileID] <> -1");
		}
		else
		{
			stringDelviner.Append("and [IsDeleted] = 0 and [FileID] <> -1");
		}
		return DatabaseAdapter.GetDataSet(stringDelviner.ToString(), parms, dbShortname, 300);
	}

	public void SavePhysicalFile(string fileName, string mimetype, int fileSize, string fileDescr, string fileCategory, string userName, string refTable, string refKey, Stream upload, string dbShortname, string eid, bool toEmail, int userid = -1, string key = "", string seed = "")
	{
		int fileId = 0;
		decimal num = 0m;
		decimal attachmentMaxSize = GetAttachmentMaxSize(eid);
		if (num / 1048576m > attachmentMaxSize)
		{
			throw new ApplicationException($"The file size of {num / 1048576m:N2} MB exceeded the maximum attachment limit.");
		}
		if (fileName.Length > 100)
		{
			throw new ApplicationException($"The name of the file exceeded the maximum length of 100 characters. File Name: {fileName}");
		}
		if (mimetype.Length > 100)
		{
			throw new ApplicationException($"The mime-type of the file exceeded the maximum length of 100 characters. MIME-TYPE: {mimetype}");
		}
		DatabaseStore databaseStore = new DatabaseStore();
		databaseStore.SaveFile(ref fileId, fileName, mimetype, upload, "ATTACHMENTS", 300);
		SaveFileMetadata(fileId, fileName, fileSize, refTable, refKey, fileDescr, fileCategory, userName, dbShortname, toEmail, userid, key, seed);
	}

	public void SaveFileMetadata(int fileId, string fileName, int fileSize, string refTable, string refKey, string fileDescr, string fileCategory, string userName, string dbShortname, bool toEmail, int userid = -1, string key = "", string seed = "")
	{
		List<object> list = new List<object>();
		StringBuilder stringDelviner = new StringBuilder();
		if (refTable == "DIARYCOMMDETAIL")
		{
			stringDelviner.Append(" \r\n                            set @RefKey = dbo.Decrypt_Id(@RefKey, @key, @seed, @userid, 'detailid')\r\n                        ");
		}
		if (refTable == "DIARYCOMMHEADER")
		{
			stringDelviner.Append(" \r\n                            set @RefKey = dbo.Decrypt_Id(@RefKey, @key, @seed, @userid, 'headerid')\r\n                        ");
		}
		stringDelviner.Append("INSERT INTO [ATTACHMENTS] ([FileID], [FileName], [FileSize], [FileDescription], [FileCategory], [CreatedUser], [RefTable], [RefKey], [ToEmail]) \r\n\t\t\t\tVALUES (@FileID, @FileName, @FileSize, @FileDescription, @FileCategory, @CreatedUser, @RefTable, @RefKey, @ToEmail)");
		object[] parms = new object[24]
		{
			"@FileID", fileId, "@FileName", fileName, "@FileSize", fileSize, "@FileDescription", fileDescr, "@FileCategory", fileCategory,
			"@CreatedUser", userName, "@RefTable", refTable, "@RefKey", refKey, "@ToEmail", toEmail, "@userid", userid,
			"@key", key, "@seed", seed
		};
		DatabaseAdapter.Insert(stringDelviner.ToString(), parms, dbShortname, 300);
	}

	public void UpdateFileMetadata(int attachmentId, string fileDescr, string fileCategory, string userName, string logContext, string dbShortName, bool toEmail, string? fromdate = null, string? todate = null)
	{
		List<object> list = new List<object>();
		StringBuilder stringDelviner = new StringBuilder();
		stringDelviner.Append(logContext);
		stringDelviner.Append("\r\n\t\t\t\t\tUPDATE [ATTACHMENTS] \r\n\t\t\t\t\tSET [FileDescription] = @FileDescription, \r\n\t\t\t\t\t\t[FileCategory] = @FileCategory,\r\n\t\t\t\t\t\t[LastUpdateUser] = @LastUpdateUser,\r\n\t\t\t\t\t\t[LastUpdateDate] = getdate(),\r\n\t\t\t\t\t\t[ToEmail] = @ToEmail,\r\n\t\t\t\t\t\t[FromDate] = Convert(datetime, @FromDate, 106),\r\n\t\t\t\t\t\t[ToDate] = Convert(datetime, @ToDate, 106)\r\n\t\t\t\t\tWHERE [ID] = @ID ");
		list.Add("@ID");
		list.Add(attachmentId);
		list.Add("@FileDescription");
		list.Add(fileDescr);
		list.Add("@FileCategory");
		list.Add(fileCategory);
		list.Add("@LastUpdateUser");
		list.Add(userName);
		list.Add("@ToEmail");
		list.Add(toEmail);
		list.Add("@fromdate");
		list.Add(fromdate);
		list.Add("@todate");
		list.Add(todate);
		DatabaseAdapter.Update(stringDelviner.ToString(), list.ToArray(), dbShortName, 300);
	}

	public int GetattachmentCount(string refTable, string refKey, string dbShortName)
	{
		int num = 0;
		object[] parms = new object[4] { "@RefTable", refTable, "@RefKey", refKey };
		StringBuilder stringDelviner = new StringBuilder();
		stringDelviner.Append("SELECT COUNT([ID]) FROM [ATTACHMENTS] WHERE [RefTable] = @RefTable and [RefKey] = @RefKey and [IsDeleted] = 0");
		return DatabaseAdapter.GetCount(stringDelviner.ToString(), parms, dbShortName, 300);
	}

	public bool CheckFileExists(int fileId)
	{
		bool result = true;
		string sql = " SELECT FILENAME FROM FILESTORE WHERE FILESTORE.FILESTOREID = @FileId";
		object[] parms = new object[2] { "@FileId", fileId };
		try
		{
			string value = DatabaseAdapter.Read(sql, make, parms, "ATTACHMENTS", 300);
			if (string.IsNullOrEmpty(value))
			{
				throw new ApplicationException("The file is not available for download and is either deleted or the file reference may have changed. \nPlease contact your system administrator.");
			}
			return result;
		}
		catch
		{
			throw;
		}
	}
}
