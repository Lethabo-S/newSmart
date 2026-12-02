using System;
using System.Collections.Generic;
using System.Data;
using DelvinsmartWebAPI.Models.Organizations;
using DelvinsmartWebAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DelvinsmartWebAPI.Controllers;

[ApiController]
[Produces("application/json", new string[] { })]
public class OrganizationController : ControllerBase
{
	private readonly IOrganizationRepository _organizationRepository;

	private readonly IInfrastructureRepository _infrastructureRepository;

	public OrganizationController(IOrganizationRepository organizationRepository, IInfrastructureRepository infrastructureRepository)
	{
		_organizationRepository = organizationRepository;
		_infrastructureRepository = infrastructureRepository;
	}

	[AllowAnonymous]
	[Route("api/Organization/GetEIDs")]
	[HttpGet]
	public List<EID> GetEIDs()
	{
		DataTable eIDs = _organizationRepository.GetEIDs();
		return Infrastructure.DataTableToList<EID>(eIDs);
	}

	[Authorize]
	[Route("api/Organization/GetOrgs")]
	[HttpGet]
	[ProducesResponseType(200)]
	public List<BORG> GetOrgs()
	{
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "ShortName");
		if (valueFromClaim == null)
		{
			throw new Exception("Shortname is required in the Authentication Token");
		}
		DataTable orgs = _organizationRepository.GetOrgs(valueFromClaim);
		return Infrastructure.DataTableToList<BORG>(orgs);
	}

	[Authorize]
	[Route("api/Organization/GetPayrolls")]
	[HttpGet]
	[ProducesResponseType(200)]
	public List<Payrolls> GetPayrolls()
	{
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "ShortName");
		if (valueFromClaim == null)
		{
			throw new Exception("Shortname is required in the Authentication Token");
		}
		DataTable payrolls = _organizationRepository.GetPayrolls(valueFromClaim);
		return Infrastructure.DataTableToList<Payrolls>(payrolls);
	}
}
