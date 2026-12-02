using System.Collections.Generic;
using System.Data;
using DelvinsmartWebAPI.Data;
using DelvinsmartWebAPI.Models.PayrollLookup;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DelvinsmartWebAPI.Controllers;

[Authorize]
[ApiController]
[Produces("application/json", new string[] { })]
public class PayrollLookupController : ControllerBase
{
	[Route("api/PayrollLookup/GetLeaveTypes")]
	[HttpGet]
	public LeaveTypes GetLeaveTypes()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		return new LeaveTypes(shortNameFromClaim, payrollIdFromClaim);
	}

	[Route("api/PayrollLookup/GetGenders")]
	[HttpGet]
	public Genders GetGenders()
	{
		return new Genders();
	}

	[Route("api/PayrollLookup/GetEthnicGroups")]
	[HttpGet]
	public EthnicGroups GetEthnicGroups()
	{
		return new EthnicGroups();
	}

	[Route("api/PayrollLookup/GetAltIdentificationTypes")]
	[HttpGet]
	public AltIdentificationTypes GetAltIdentificationTypes()
	{
		return new AltIdentificationTypes();
	}

	[Route("api/PayrollLookup/GetMaritalStatus")]
	[HttpGet]
	public MaritalStatus GetMaritalStatus()
	{
		return new MaritalStatus();
	}

	[Route("api/PayrollLookup/GetNatureOfPerson")]
	[HttpGet]
	public NatureOfPerson GetNatureOfPerson()
	{
		return new NatureOfPerson();
	}

	[Route("api/PayrollLookup/GetPostalStructures")]
	[HttpGet]
	public PostalStructures GetPostalStructures()
	{
		return new PostalStructures();
	}

	[Route("api/PayrollLookup/GetPostalAddressTypes")]
	[HttpGet]
	public PostalAddressTypes GetPostalAddressTypes()
	{
		return new PostalAddressTypes();
	}

	[Route("api/PayrollLookup/GetBankAccountRelationships")]
	[HttpGet]
	public BankAccountRelationships GetBankAccountRelationships()
	{
		return new BankAccountRelationships();
	}

	[Route("api/PayrollLookup/GetBankAccountTypes")]
	[HttpGet]
	public BankAccountTypes GetBankAccountTypes()
	{
		return new BankAccountTypes();
	}

	[Route("api/PayrollLookup/GetPayTypes")]
	[HttpGet]
	public PayTypes GetPayTypes()
	{
		return new PayTypes();
	}

	[Route("api/PayrollLookup/GetPaymentMethods")]
	[HttpGet]
	public PaymentMethods GetPaymentMethods()
	{
		return new PaymentMethods();
	}

	[Route("api/PayrollLookup/GetCarCategories")]
	[HttpGet]
	public CarCategories GetCarCategories()
	{
		return new CarCategories();
	}

	[Route("api/PayrollLookup/GetDirectiveTypes")]
	[HttpGet]
	public DirectiveTypes GetDirectiveTypes()
	{
		return new DirectiveTypes();
	}

	[Route("api/PayrollLookup/GetIT3Reasons")]
	[HttpGet]
	public IT3Reasons GetIT3Reasons()
	{
		return new IT3Reasons();
	}

	[Route("api/PayrollLookup/GetOccupationalCategories")]
	[HttpGet]
	public OccupationalCategories GetOccupationalCategories()
	{
		return new OccupationalCategories();
	}

	[Route("api/PayrollLookup/GetOccupationalLevels")]
	[HttpGet]
	public OccupationalLevels GetOccupationalLevels()
	{
		return new OccupationalLevels();
	}

	[Route("api/PayrollLookup/GetEmploymentLevels")]
	[HttpGet]
	public EmploymentLevels GetEmploymentLevels()
	{
		return new EmploymentLevels();
	}

	[Route("api/PayrollLookup/GetEmployeeStatus")]
	[HttpGet]
	public EmployeeStatus GetEmployeeStatus()
	{
		return new EmployeeStatus();
	}

	[Route("api/PayrollLookup/GetEquityMovements")]
	[HttpGet]
	public EquityMovements GetEquityMovements()
	{
		return new EquityMovements();
	}

	[Route("api/PayrollLookup/GetTaskGrades")]
	[HttpGet]
	public TaskGrades GetTaskGrades()
	{
		return new TaskGrades();
	}

	[Route("api/PayrollLookup/GetUnionCodes")]
	[HttpGet]
	public UnionCodes GetUnionCodes()
	{
		return new UnionCodes();
	}

	[Route("api/PayrollLookup/GetNumberOfWorkingDays")]
	[HttpGet]
	public NumberOfWorkingDays GetNumberOfWorkingDays()
	{
		return new NumberOfWorkingDays();
	}

	[Route("api/PayrollLookup/GetCostAllocationTypes")]
	[HttpGet]
	public CostAllocationTypes GetCostAllocationTypes()
	{
		return new CostAllocationTypes();
	}

	[Route("api/PayrollLookup/GetProvinces")]
	[HttpGet]
	public List<Province> GetProvinces()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		Provinces provinces = new Provinces(shortNameFromClaim);
		return provinces.Items;
	}

	[Route("api/PayrollLookup/GetEmployeeCountries")]
	[HttpGet]
	public List<EmployeeCountry> GetEmployeeCountries()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		EmployeeCountries employeeCountries = new EmployeeCountries(shortNameFromClaim);
		return employeeCountries.Items;
	}

	[Route("api/PayrollLookup/GetRoutingCodesLU")]
	[HttpGet]
	public List<RoutingCodeLU> GetRoutingCodesLU(string Code = "", string Name = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		object[] parms = new object[4] { "@Code", Code, "@Name", Name };
		string sql = "SELECT [Code] [Code],[DESCR] [Name]\r\n                            FROM PAYROLLLOOKUP \r\n                            WHERE [CODE] LIKE '%' + ISNULL(NULLIF(@Code,''),[CODE]) + '%' AND\r\n                            [DESCR] LIKE '%' + ISNULL(NULLIF(@Name,''),[DESCR]) + '%'\r\n\t\t\t\t\t\t\tAND TYPE = 'Routing Code' AND [PRLSPEC] = 'UAE'\r\n                            ORDER BY [CODE] ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<RoutingCodeLU>(table);
	}

	[Route("api/PayrollLookup/GetPaypoints")]
	[HttpGet]
	public List<Paypoint> GetPaypoints()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		Paypoints paypoints = new Paypoints(shortNameFromClaim, payrollIdFromClaim);
		return paypoints.Items;
	}

	[Route("api/PayrollLookup/GetForemen")]
	[HttpGet]
	public List<Foreman> GetForemen()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		Foremen foremen = new Foremen(shortNameFromClaim, payrollIdFromClaim);
		return foremen.Items;
	}

	[Route("api/PayrollLookup/GetEDSets")]
	[HttpGet]
	public List<EDSet> GetEDSets()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		EDSets eDSets = new EDSets(shortNameFromClaim, payrollIdFromClaim);
		return eDSets.Items;
	}

	[Route("api/PayrollLookup/GetRateStamps")]
	[HttpGet]
	public List<RateStamp> GetRateStamps()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		RateStamps rateStamps = new RateStamps(shortNameFromClaim, payrollIdFromClaim);
		return rateStamps.Items;
	}

	[Route("api/PayrollLookup/GetTaxAllocations")]
	[HttpGet]
	public List<TaxAllocation> GetTaxAllocations()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		TaxAllocations taxAllocations = new TaxAllocations(shortNameFromClaim);
		return taxAllocations.Items;
	}

	[Route("api/PayrollLookup/GetOccupations")]
	[HttpGet]
	public List<Occupation> GetOccupations()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		Occupations occupations = new Occupations(shortNameFromClaim);
		return occupations.Items;
	}

	[Route("api/PayrollLookup/GetDivisions")]
	[HttpGet]
	public List<Division> GetDivisions()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		Divisions divisions = new Divisions(shortNameFromClaim, payrollIdFromClaim);
		return divisions.Items;
	}

	[Route("api/PayrollLookup/GetContracts")]
	[HttpGet]
	public List<Contract> GetContracts()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		Contracts contracts = new Contracts(shortNameFromClaim, payrollIdFromClaim);
		return contracts.Items;
	}

	[Route("api/PayrollLookup/GetAllContracts")]
	[HttpGet]
	public List<GetAllContracts> GetAllContracts()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		string sql = "SELECT  C.[CONTRID] [Id],RTRIM(C.[CONTRNAME]) [Name] ,C.[CONTRNUMBER] [Code],P.[BORGID] [OrgId]\r\n                                FROM [CONTRACTS] C \r\n                                INNER JOIN [PROJECTS] P ON P.PROJID = C.PROJID\r\n                                ORDER BY C.[CONTRNUMBER] ";
		DataTable table = DatabaseAdapter.GetTable(sql, null, shortNameFromClaim);
		Contracts contracts = new Contracts();
		contracts.AllItems = Infrastructure.DataTableToList<GetAllContracts>(table);
		return contracts.AllItems;
	}

	[Route("api/PayrollLookup/GetActivities")]
	[HttpGet]
	public List<Activity> GetActivities()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		Activities activities = new Activities(shortNameFromClaim);
		return activities.Items;
	}

	[Route("api/PayrollLookup/GetPlantItems")]
	[HttpGet]
	public List<PlantItemPR> GetPlantItems()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		PlantItems plantItems = new PlantItems(shortNameFromClaim, payrollIdFromClaim);
		return plantItems.Items;
	}

	[Route("api/PayrollLookup/GetLedgerCodes")]
	[HttpGet]
	public List<LedgerCode> GetLedgerCodes(string Allocation)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		LedgerCodes ledgerCodes = new LedgerCodes(shortNameFromClaim, Allocation.ToString());
		return ledgerCodes.Items;
	}

	[Route("api/PayrollLookup/GetTerminationCodes")]
	[HttpGet]
	public List<TerminationCode> GetTerminationCodes()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		TerminationCodes terminationCodes = new TerminationCodes(shortNameFromClaim, payrollIdFromClaim);
		return terminationCodes.Items;
	}

	[Route("api/PayrollLookup/GetGangCodes")]
	[HttpGet]
	public List<GangCode> GetGangCodes()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		GangCodes gangCodes = new GangCodes(shortNameFromClaim);
		return gangCodes.Items;
	}
}
