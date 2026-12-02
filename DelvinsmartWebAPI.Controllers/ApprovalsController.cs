using DelvinsmartWebAPI.Models.Approvals;
using DelvinsmartWebAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DelvinsmartWebAPI.Controllers;

[Authorize]
[ApiController]
[ApiExplorerSettings(IgnoreApi = true)]
[Produces("application/json", new string[] { })]
public class ApprovalsController : Controller
{
	private readonly IApprovalsRepository _approvalsRepository;

	private readonly IInfrastructureRepository _infrastructureRepository;

	public ApprovalsController(IApprovalsRepository approvalsRepository, IInfrastructureRepository infrastructureRepository)
	{
		_approvalsRepository = approvalsRepository;
		_infrastructureRepository = infrastructureRepository;
	}

	[Route("api/Approvals/GetWorkflowApprovals")]
	[HttpGet]
	public GetWorkflowApprovals GetWorkflowApprovals()
	{
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		_infrastructureRepository.CheckUserAccess(User.Identity, shortNameFromClaim, "Approvals", "GetWorkflowApprovals");
		return _approvalsRepository.GetWorkflowApprovals(valueFromClaim, orgIdFromClaim, shortNameFromClaim);
	}

	[Route("api/Approvals/GetApprovalsMaster")]
	[HttpGet]
	public GetApprovals GetApprovalsMaster()
	{
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		_infrastructureRepository.CheckUserAccess(User.Identity, shortNameFromClaim, "Approvals", "GetApprovalsMaster");
		return _approvalsRepository.GetApprovalsMaster(valueFromClaim, orgIdFromClaim, shortNameFromClaim);
	}
}
