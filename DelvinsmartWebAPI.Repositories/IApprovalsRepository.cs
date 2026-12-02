using DelvinsmartWebAPI.Models.Approvals;

namespace DelvinsmartWebAPI.Repositories;

public interface IApprovalsRepository
{
	GetWorkflowApprovals GetWorkflowApprovals(string UserId, string OrgId, string ShortName);

	GetApprovals GetApprovalsMaster(string UserId, string OrgId, string ShortName);
}
