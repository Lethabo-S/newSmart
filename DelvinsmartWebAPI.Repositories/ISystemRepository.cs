using System.Collections.Generic;
using System.Data;
using DelvinsmartWebAPI.Models.System;

namespace DelvinsmartWebAPI.Repositories;

public interface ISystemRepository
{
	DataSet GetRequisitionAndCategoryValidation(string reqId, string category, string shortName);

	DataSet GetInvoicePendingAndCategoryValidation(string id, string category, string shortName);

	string GetUserName(string userId, string shortName);

	string GetEid(string shortName);

	List<AttachmentCategory> GetAttachmentCategories(SystemEnums.System delvinsmartSystem, string shortName);
}
