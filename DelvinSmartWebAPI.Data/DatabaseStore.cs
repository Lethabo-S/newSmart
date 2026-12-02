using System;
using System.Data;
using System.IO;
using System.Net.Mail;
using Microsoft.AspNetCore.Http;

namespace DelvinsmartWebAPI.Data;

public class DatabaseStore
{
	public static Func<IDataReader, string> make = (IDataReader reader) => reader["MimeType"].AsString();

	public void SaveFile(ref int fileId, string fileName, string mimetype, Stream upload, string dbShortName = "", int commandTimeout = 120)
	{
		if (string.IsNullOrEmpty(fileName))
		{
			throw new ArgumentNullException("filename", "The file name must have a value.");
		}
		if (string.IsNullOrEmpty(mimetype))
		{
			throw new ArgumentNullException("mimetype", "The MIME-TYPE must have a value.");
		}
		if (upload == null)
		{
			throw new ArgumentNullException("upload", "The file stream to be saved to the database may not be null.");
		}
		string sql = "INSERT FileStore (FileName, MimeType) Values (@FileName, @MimeType)";
		object[] parms = new object[4] { "@FileName", fileName, "@MimeType", mimetype };
		try
		{
			SaveFileContent(fileId = DatabaseAdapter.Insert(sql, parms, dbShortName, commandTimeout), upload, dbShortName, commandTimeout);
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public byte[] GetFile(string fileIdentifier)
	{
		return new byte[0];
	}

	private void SaveFileContent(int fileId, Stream upload, string dbShortName = "", int commandTimeout = 120)
	{
		string sqlInitial = "UPDATE FileStore SET FileContent=@Buffer WHERE FileStoreId=@FileId";
		string sqlPost = "UPDATE FileStore SET FileContent.WRITE(@Buffer,NULL, 0) WHERE FileStoreId=@FileId";
		object[] parms = new object[2] { "@FileId", fileId };
		try
		{
			DatabaseAdapter.SreamFileToDatabase(sqlInitial, sqlPost, upload, parms, dbShortName, commandTimeout);
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public void WriteFileToHttpStream(HttpContext context, int fileIdentifier, string dbShortName = "", int commandTimeout = 120)
	{
		DataTable dataTable = null;
		string empty = string.Empty;
		string text = string.Empty;
		int num = 0;
		object[] parms = new object[2] { "@FileId", fileIdentifier };
		string sql = " SELECT MimeType, FileName, DATALENGTH(FileContent) as [FileLength] FROM FILESTORE WHERE FILESTORE.FILESTOREID = @FileId";
		dataTable = DatabaseAdapter.GetTable(sql, parms, "ATTACHMENTS", commandTimeout);
		if (dataTable.Rows.Count > 0)
		{
			empty = dataTable.Rows[0]["MimeType"].AsString();
			text = dataTable.Rows[0]["FileName"].AsString();
			num = dataTable.Rows[0]["FileLength"].AsInt();
		}
		context.Response.ContentType = "application/octet-stream";
		context.Response.Headers.Add("Content-Disposition", "attachment; filename=\"" + text + "\"");
		string sql2 = "SELECT FileContent FROM FILESTORE WHERE FILESTORE.FILESTOREID = @FileId";
		DatabaseAdapter.ReadFileToHttpStream(sql2, context, parms, dbShortName, commandTimeout);
	}

	public void WriteFileToStream(Stream context, int fileIdentifier, string dbShortName = "", int commandTimeout = 120)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context", "The System.IO.Stream may not be null.");
		}
		if (fileIdentifier <= 0)
		{
			throw new ArgumentNullException("fileIdentifier", "The file identifier must have a valid value.");
		}
		object[] parms = new object[2] { "@FileId", fileIdentifier };
		string sql = " SELECT FileContent FROM FILESTORE WHERE FILESTORE.FILESTOREID = @FileId";
		DatabaseAdapter.ReadFileToStream(sql, context, parms, dbShortName, commandTimeout);
	}

	public Attachment GetMailAttachment(int fileIdentifier, string dbShortName = "", int commandTimeout = 120)
	{
		if (fileIdentifier <= 0)
		{
			throw new ArgumentNullException("fileIdentifier", "The file identifier must have a valid value.");
		}
		string sql = " SELECT MimeType FROM FILESTORE WHERE FILESTORE.FILESTOREID = @FileId";
		string sql2 = " SELECT FileName FROM FILESTORE WHERE FILESTORE.FILESTOREID = @FileId";
		string empty = string.Empty;
		string empty2 = string.Empty;
		object[] parms = new object[2] { "@FileId", fileIdentifier };
		empty2 = DatabaseAdapter.Read(sql, make, parms, dbShortName, commandTimeout);
		empty = DatabaseAdapter.GetScalar(sql2, parms, dbShortName, commandTimeout).ToString();
		MemoryStream memoryStream = new MemoryStream();
		WriteFileToStream(memoryStream, fileIdentifier, dbShortName, commandTimeout);
		return new Attachment(memoryStream, empty, empty2);
	}
}
