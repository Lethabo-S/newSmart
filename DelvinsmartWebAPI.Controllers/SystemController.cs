using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using DelvinsmartWebAPI.Attachments;
using DelvinsmartWebAPI.Data;
using DelvinsmartWebAPI.Models.System;
using DelvinsmartWebAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DelvinsmartWebAPI.Controllers;

[Authorize]
[ApiController]
[Produces("application/json", new string[] { })]
public class SystemController : ControllerBase
{
	private readonly ISystemRepository _systemRepository;

	private readonly IInfrastructureRepository _infrastructureRepository;

	private readonly IDocumentStoreManager _documentStoreManager;

	public const decimal OneKiloByte = 1024m;

	public const decimal OneMegaByte = 1048576m;

	public const decimal OneGigaByte = 1073741824m;

	public SystemController(ISystemRepository systemRepository, IInfrastructureRepository infrastructureRepository, IDocumentStoreManager documentStoreManager)
	{
		_systemRepository = systemRepository;
		_infrastructureRepository = infrastructureRepository;
		_documentStoreManager = documentStoreManager;
	}

	[Route("api/System/UploadAttachment")]
	[HttpPost]
	public async Task<AttachmentResult> UploadAttachment(IFormFile Attachment, SystemEnums.ReferenceTable RefTable, string ReferenceKey, string Category = "", string Description = "")
	{
		Infrastructure.GetOrgIdFromClaim(User.Identity);
		string ShortName = Infrastructure.GetShortNameFromClaim(User.Identity);
		string UserId = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		_infrastructureRepository.CheckUserAccess(User.Identity, ShortName, "System", "AddAttachments");
		string FileName = Attachment.FileName.Replace("\\\\\\\\", "\\\\");
		string ContentType = Attachment.ContentType;
		AttachmentResult attachmentResult = new AttachmentResult();
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			await Attachment.CopyToAsync(memoryStream);
			int fileSize = memoryStream.Length.AsInt();
			switch (RefTable)
			{
			case SystemEnums.ReferenceTable.REQ:
			{
				string reqId = ReferenceKey.Split('|')[0];
				DataSet invoicePendingAndCategoryValidation = _systemRepository.GetRequisitionAndCategoryValidation(reqId, Category, ShortName);
				long num3 = int.Parse(invoicePendingAndCategoryValidation.Tables[0].Rows[0]["ReqCount"].ToString());
				if (num3 == 0L)
				{
					throw new Exception("The supplied ReferenceKey is not a valid RequisitionId");
				}
				if (Category != "")
				{
					long num4 = int.Parse(invoicePendingAndCategoryValidation.Tables[1].Rows[0]["LuCount"].ToString());
					if (num4 == 0L)
					{
						throw new Exception("The supplied Category is not a Category available in Delvinsmart");
					}
				}
				break;
			}
			case SystemEnums.ReferenceTable.INVOICEPENDING:
			{
				DataSet invoicePendingAndCategoryValidation = _systemRepository.GetInvoicePendingAndCategoryValidation(ReferenceKey, Category, ShortName);
				long num = int.Parse(invoicePendingAndCategoryValidation.Tables[0].Rows[0]["InvCount"].ToString());
				if (num == 0L)
				{
					throw new Exception("The supplied ReferenceKey is not a valid ID");
				}
				if (Category != "")
				{
					long num2 = int.Parse(invoicePendingAndCategoryValidation.Tables[1].Rows[0]["LuCount"].ToString());
					if (num2 == 0L)
					{
						throw new Exception("The supplied Category is not a Category available in Delvinsmart");
					}
				}
				break;
			}
			default:
				throw new Exception("Invalid Reference Table Supplied or Not Supported");
			}
			string userName = _systemRepository.GetUserName(UserId, ShortName);
			string eid = _systemRepository.GetEid(ShortName);
			_documentStoreManager.SavePhysicalFile(FileName, ContentType, fileSize, Description, Category, userName, RefTable.ToString(), ReferenceKey, memoryStream, ShortName, eid, toEmail: false, UserId.AsInt());
		}
		finally
		{
			memoryStream.Close();
			memoryStream.Dispose();
		}
		attachmentResult.FileName = FileName;
		attachmentResult.Status = "Uploaded";
		attachmentResult.ErrorMessage = "";
		return attachmentResult;
	}

	[Route("api/Procurement/GetAttachmentCategories")]
	[HttpGet]
	public List<AttachmentCategory> GetAttachmentCategories(SystemEnums.System DelvinsmartSystem)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		_infrastructureRepository.CheckUserAccess(User.Identity, shortNameFromClaim, "System", "AddAttachments");
		return _systemRepository.GetAttachmentCategories(DelvinsmartSystem, shortNameFromClaim);
	}
}
