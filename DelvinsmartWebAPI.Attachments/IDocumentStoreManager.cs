using System.Data;
using System.IO;

namespace DelvinsmartWebAPI.Attachments;

public interface IDocumentStoreManager
{
	bool CanConnectToAttachmentDB(string dbShortname);

	void UploadFileToDatabase(string fileName, string fileDescription, string fileCategory, string userName, string refTable, string refKey, string dbShortname);

	decimal GetAttachmentMaxSize(string eid);

	void MarkAttachmentAsDeleted(int recordId, string userName, string dbShortname);

	DataSet GetAttachments(string refTable, string refKey, bool viewDeleted, string dbShortname);

	DataSet GetChildAttachments(string refTable, string refKey, bool viewDeleted, string dbShortname);

	void SavePhysicalFile(string fileName, string mimetype, int fileSize, string fileDescr, string fileCategory, string userName, string refTable, string refKey, Stream upload, string dbShortname, string eid, bool toEmail, int userid = -1, string key = "", string seed = "");

	void SaveFileMetadata(int fileId, string fileName, int fileSize, string refTable, string refKey, string fileDescr, string fileCategory, string userName, string dbShortname, bool toEmail, int userid = -1, string key = "", string seed = "");

	void UpdateFileMetadata(int attachmentId, string fileDescr, string fileCategory, string userName, string logContext, string dbShortname, bool toEmail, string? fromdate = null, string? todate = null);

	int GetattachmentCount(string refTable, string refKey, string dbShortName);

	bool CheckFileExists(int fileId);
}
