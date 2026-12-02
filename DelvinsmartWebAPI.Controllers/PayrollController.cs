using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;
using DelvinsmartWebAPI.Models.Generic;
using DelvinsmartWebAPI.Models.Payroll;
using DelvinsmartWebAPI.Models.PayrollLookup;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DelvinsmartWebAPI.Controllers;

[Authorize]
[ApiController]
[Produces("application/json", new string[] { })]
public class PayrollController : ControllerBase
{
	[Route("api/Payroll/GetEmployeeList")]
	[HttpGet]
	public List<Employee> GetEmployeeList(DateTime? LastChanged)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Payroll", "GetEmployeeList");
		object[] parms = new object[4] { "@PayrollId", payrollIdFromClaim, "@LastChanged", LastChanged };
		string sql = (LastChanged.HasValue ? "SELECT [EMPID] [EmpId],RTRIM([EMPNUMBER]) [EmpNumber],RTRIM([EMPNAME]) [EmpName] ,RTRIM([SURNAME]) [EmpSurname]\r\n                            FROM [EMPLOYEES] WHERE [PAYROLLID] = @PayrollId \r\n                            AND RTRIM([EMPNUMBER]) IN (SELECT RTRIM(EMPNUMBER) FROM EMPOTHERHISTORY EOH WHERE EOH.PRLID = @PayrollID AND EVENTDATE > @LastChanged) " : "SELECT [EMPID] [EmpId],RTRIM([EMPNUMBER]) [EmpNumber],RTRIM([EMPNAME]) [EmpName] ,RTRIM([SURNAME]) [EmpSurname]\r\n                        FROM [EMPLOYEES] WHERE [PAYROLLID] = @PayrollId ");
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<Employee>(table);
	}

	[Route("api/Payroll/GetEmployee/{EmpId}")]
	[HttpGet]
	public EmployeeDetail GetEmployee(long EmpId)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Payroll", "GetEmployee");
		object[] parms = new object[4] { "@PayrollId", payrollIdFromClaim, "@EmpId", EmpId };
		string sql = "DECLARE @OC TABLE (EmpOccCat INT,EmpOccCatDesc NVARCHAR(50)) \r\n                            DECLARE @OL TABLE (EmpOccLevel INT,EmpOccLevelDesc NVARCHAR(50))\r\n\r\n                        INSERT INTO @OC (EmpOccCat,EmpOccCatDesc)\r\n                        SELECT 0 [EmpOccCat],'Unknown' [EmpOccCatDesc]  UNION \r\n                        SELECT 1 [EmpOccCat],'Senior officials' [EmpOccCatDesc]  UNION \r\n                        SELECT 2 [EmpOccCat],'Professionals' [EmpOccCatDesc]  UNION \r\n                        SELECT 3 [EmpOccCat],'Technicians' [EmpOccCatDesc]  UNION \r\n                        SELECT 4 [EmpOccCat],'Clerks' [EmpOccCatDesc]  UNION \r\n                        SELECT 5 [EmpOccCat],'Service, shop' [EmpOccCatDesc]  UNION \r\n                        SELECT 6 [EmpOccCat],'Agriculture' [EmpOccCatDesc]  UNION \r\n                        SELECT 7 [EmpOccCat],'Craft' [EmpOccCatDesc]  UNION \r\n                        SELECT 8 [EmpOccCat],'Plant' [EmpOccCatDesc]  UNION \r\n                        SELECT 9 [EmpOccCat],'Labourers and related workers' [EmpOccCatDesc]  UNION \r\n                        SELECT 10 [EmpOccCat],'General Worker' [EmpOccCatDesc]  UNION \r\n                        SELECT 11 [EmpOccCat],'Site Support' [EmpOccCatDesc]  UNION \r\n                        SELECT 12 [EmpOccCat],'Construction Hand Grade IV' [EmpOccCatDesc]  UNION \r\n                        SELECT 13 [EmpOccCat],'Operator Grade V' [EmpOccCatDesc]  UNION \r\n                        SELECT 14 [EmpOccCat],'Checker' [EmpOccCatDesc]  UNION \r\n                        SELECT 15 [EmpOccCat],'Chainman' [EmpOccCatDesc]  UNION \r\n                        SELECT 16 [EmpOccCat],'Construction Hand Grade III' [EmpOccCatDesc]  UNION \r\n                        SELECT 17 [EmpOccCat],'Operator Grade IV' [EmpOccCatDesc]  UNION \r\n                        SELECT 18 [EmpOccCat],'Site Support' [EmpOccCatDesc]  UNION \r\n                        SELECT 19 [EmpOccCat],'Construction Hand Grade II' [EmpOccCatDesc]  UNION \r\n                        SELECT 20 [EmpOccCat],'Operator Grade III' [EmpOccCatDesc]  UNION \r\n                        SELECT 21 [EmpOccCat],'Driver Grade II' [EmpOccCatDesc]  UNION \r\n                        SELECT 22 [EmpOccCat],'Site Support' [EmpOccCatDesc]  UNION \r\n                        SELECT 23 [EmpOccCat],'Construction Hand Grade I' [EmpOccCatDesc]  UNION \r\n                        SELECT 24 [EmpOccCat],'Operator Grade II' [EmpOccCatDesc]  UNION \r\n                        SELECT 25 [EmpOccCat],'Driver Grade I' [EmpOccCatDesc]  UNION \r\n                        SELECT 26 [EmpOccCat],'Site Support' [EmpOccCatDesc]  UNION \r\n                        SELECT 27 [EmpOccCat],'Operator Grade I' [EmpOccCatDesc]  UNION \r\n                        SELECT 28 [EmpOccCat],'Artisan' [EmpOccCatDesc]   \r\n\r\n                        INSERT INTO @OL (EmpOccLevel,EmpOccLevelDesc)\r\n                        SELECT 0 [EmpOccLevel],'Unknown' [EmpOccLevelDesc] UNION\r\n                        SELECT 1 [EmpOccLevel],'Top Management' [EmpOccLevelDesc] UNION\r\n                        SELECT 2 [EmpOccLevel],'Senior Management' [EmpOccLevelDesc] UNION\r\n                        SELECT 3 [EmpOccLevel],'Professional, Mid Management' [EmpOccLevelDesc] UNION\r\n                        SELECT 4 [EmpOccLevel],'Skilled, Junior Management' [EmpOccLevelDesc] UNION\r\n                        SELECT 5 [EmpOccLevel],'Semi-skilled' [EmpOccLevelDesc] UNION\r\n                        SELECT 6 [EmpOccLevel],'Unskilled' [EmpOccLevelDesc] UNION\r\n                        SELECT 7 [EmpOccLevel],'Experienced Specialists' [EmpOccLevelDesc] UNION\r\n                        SELECT 8 [EmpOccLevel],'Supervisors' [EmpOccLevelDesc] UNION\r\n                        SELECT 9 [EmpOccLevel],'Academically Qualified' [EmpOccLevelDesc] UNION\r\n                        SELECT 10 [EmpOccLevel],'Foreman' [EmpOccLevelDesc] UNION\r\n                        SELECT 11 [EmpOccLevel],'Superintendent' [EmpOccLevelDesc] UNION\r\n                        SELECT 12 [EmpOccLevel],'Apprentice' [EmpOccLevelDesc]\r\n\r\n                        SELECT [EMPLOYEES].[PayrollId],[EmpId],RTRIM([EMPLOYEES].[EmpNumber]) [EmpNumber],RTRIM([EmpName]) [EmpName],RTRIM([KnownAs]) [KnownAs],RTRIM([PayPoint]) [PayPoint],\r\n                        RTRIM([Sex]) [Sex],RTRIM([SpouseName]) [SpouseName],RTRIM([SpouseAddr]) [SpouseAddr],RTRIM([SpouseTel]) [SpouseTel],RTRIM([SpouseCell]) [SpouseCell],\r\n                        CASE WHEN RTRIM([Race]) = 'Black' THEN 'African' ELSE RTRIM([Race]) END  [Race],RTRIM([MaritalStatus]) [MaritalStatus],[Birthday],[StartDate],RTRIM([Tel1]) [Tel1],RTRIM([Tel2]) [Tel2],RTRIM([Cell1]) [Cell1],\r\n                        RTRIM([Cell2]) [Cell2],RTRIM([Email]) [Email],RTRIM([TaxNumber]) [TaxNumber],RTRIM([IdNum]) [IdNum],RTRIM([Typepayment]) [Typepayment],\r\n                        RTRIM([Occupation]) [Occupation],RTRIM([Initials]) [Initials],RTRIM([PassportNo]) [PassportNo],[TobetermDate],RTRIM([Taxalloc]) [Taxalloc],\r\n\t\t\t\t\t\tRTRIM([Surname]) [Surname],[GrstartDate],RTRIM([Payby]) [Payby],RTRIM([Statuscode]) [Statuscode],RTRIM(ESC.DESCR) [StatusDesc] ,RTRIM([Grade]) [Grade],RTRIM([Empstatus]) [Empstatus],\r\n                        RTRIM([Empdisability]) [Empdisability],RTRIM([Nature]) [Nature],[EMPLOYEES].[EmpOccCat],OC.EmpOccCatDesc EmpOccCatDesc,EMPLOYEES.[EmpOccLevel],OL.EmpOccLevelDesc [EmpOccLevelDesc],[Dependents],RTRIM([EMPLOYEES].[Countryorg]) [Countryorg],\r\n                        RTRIM([Title]) [Title],[PassportExpDate],[IdExpDate],RTRIM([LabcardNo]) [LabcardNo],[LabcardExpDate],RTRIM([VisaNo]) [VisaNo],[VisaExpDate],\r\n                        [RejoiningDate],RTRIM([Passcountryissue]) [Passcountryissue],RTRIM([AddrunitNum]) [AddrunitNum],RTRIM([Addrcomplex]) [Addrcomplex],\r\n                        RTRIM([AddrStreetNum]) [AddrStreetNum],RTRIM([AddrStreet]) [AddrStreet],RTRIM([Addrsuburb]) [Addrsuburb],RTRIM([Addrcity]) [Addrcity],[EMPLOYEESEXT].ADDRCOUNTRYCODE AddrCountryCode,\r\n\t\t\t\t\t\t[EMPLOYEESCOUNTRIES].[DESCRIPTION] AddrCountry,RTRIM([Addr1]) [Addr1],RTRIM([Addr2]) [Addr2],RTRIM([Addr3]) [Addr3],\r\n\t\t\t\t\t\t[EMPLOYEESEXT].[CAREADDR] CareAddress,RTRIM([Pcode]) [Pcode],\r\n                        RTRIM([PostalAddr1]) [PostalAddr1],RTRIM([PostalAddr2]) [PostalAddr2],RTRIM([PostalAddr3]) [PostalAddr3],[Postalavailable],RTRIM([Wpsroutingcode]) [Wpsroutingcode],\r\n                        RTRIM([IndustryNo]) [IndustryNo],RTRIM([EMPLOYEES].[DefCostAlloc]) [DefCostAlloc],RTRIM([EMPLOYEES].[DefContrNum]) [DefContrNum],RTRIM([EMPLOYEES].[DefActNum]) [DefActNum],RTRIM([EMPLOYEES].[DefLedgerCode]) [DefLedgerCode],\r\n                        RTRIM([EMPLOYEES].[DefPlant]) [DefPlant],CASE WHEN RTRIM([EMPLOYEES].[DefDivisionID]) = '-1' THEN '' ELSE CAST(RTRIM([EMPLOYEES].[DefDivisionID]) AS NVARCHAR(10)) END [DefDivisionID]\r\n                        FROM [EMPLOYEES] \r\n\t\t\t\t\t\tINNER JOIN [EMPLOYEESEXT] ON EMPLOYEESEXT.PAYROLLID = EMPLOYEES.PAYROLLID AND EMPLOYEESEXT.[EMPNUMBER] = EMPLOYEES.[EMPNUMBER]\r\n\t\t\t\t\t\tLEFT JOIN [EMPLOYEESCOUNTRIES] ON [EMPLOYEESCOUNTRIES].[CODE] = EMPLOYEESEXT.ADDRCOUNTRYCODE\r\n                        LEFT JOIN [EMPSTATUSCODES] ESC ON ESC.CODE = EMPLOYEES.STATUSCODE\r\n                        LEFT JOIN @OC OC ON OC.EmpOccCat = EMPLOYEES.[EmpOccCat]\r\n                        LEFT JOIN @OL OL ON OL.EmpOccLevel = EMPLOYEES.[EmpOccLevel]\r\n                        WHERE [EMPLOYEES].[PAYROLLID] = @PayrollId AND EmpId = @EmpId";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		EmployeeDetail result = new EmployeeDetail();
		if (table.Rows.Count != 0)
		{
			result = Infrastructure.DataRowToObject<EmployeeDetail>(table.Rows[0]);
		}
		return result;
	}

	[Route("api/Payroll/GetEmployeeAttributes/{EmpId}")]
	[HttpGet]
	public List<EmployeeAttribute> GetEmployeeAttributes(long EmpId)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Payroll", "GetEmployee");
		object[] parms = new object[4] { "@PayrollId", payrollIdFromClaim, "@EmpId", EmpId };
		string sql = "SELECT A.[ATTRIBUTE] [Attribute],A.[VALUE] [AttribValue],AD.[COLTYPE] [ColType],AD.[COLSIZE] ColSize \r\n                            FROM [ATTRIBVALUE] A\r\n                            INNER JOIN [ATTRIBDEFINITION] AD ON AD.[ATTRIBUTE] = A.ATTRIBUTE AND AD.[TABLENAME] = A.[TABLENAME]\r\n                            INNER JOIN [EMPLOYEES] E ON E.[EMPID] = A.[COLKEY] AND E.[PAYROLLID] = @PayrollId\r\n                            WHERE A.[TABLENAME] = 'EMPLOYEES' AND COLKEY = @EmpId";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<EmployeeAttribute>(table);
	}

	[Route("api/Payroll/GetOccupationCategories")]
	[HttpGet]
	public List<OccupationCategory> GetOccupationCategories()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string sql = "SELECT 0 [EmpOccCat],'Unknown' [EmpOccCatDesc]  UNION \r\n                        SELECT 1 [EmpOccCat],'Senior officials' [EmpOccCatDesc]  UNION \r\n                        SELECT 2 [EmpOccCat],'Professionals' [EmpOccCatDesc]  UNION \r\n                        SELECT 3 [EmpOccCat],'Technicians' [EmpOccCatDesc]  UNION \r\n                        SELECT 4 [EmpOccCat],'Clerks' [EmpOccCatDesc]  UNION \r\n                        SELECT 5 [EmpOccCat],'Service, shop' [EmpOccCatDesc]  UNION \r\n                        SELECT 6 [EmpOccCat],'Agriculture' [EmpOccCatDesc]  UNION \r\n                        SELECT 7 [EmpOccCat],'Craft' [EmpOccCatDesc]  UNION \r\n                        SELECT 8 [EmpOccCat],'Plant' [EmpOccCatDesc]  UNION \r\n                        SELECT 9 [EmpOccCat],'Labourers and related workers' [EmpOccCatDesc]  UNION \r\n                        SELECT 10 [EmpOccCat],'General Worker' [EmpOccCatDesc]  UNION \r\n                        SELECT 11 [EmpOccCat],'Site Support' [EmpOccCatDesc]  UNION \r\n                        SELECT 12 [EmpOccCat],'Construction Hand Grade IV' [EmpOccCatDesc]  UNION \r\n                        SELECT 13 [EmpOccCat],'Operator Grade V' [EmpOccCatDesc]  UNION \r\n                        SELECT 14 [EmpOccCat],'Checker' [EmpOccCatDesc]  UNION \r\n                        SELECT 15 [EmpOccCat],'Chainman' [EmpOccCatDesc]  UNION \r\n                        SELECT 16 [EmpOccCat],'Construction Hand Grade III' [EmpOccCatDesc]  UNION \r\n                        SELECT 17 [EmpOccCat],'Operator Grade IV' [EmpOccCatDesc]  UNION \r\n                        SELECT 18 [EmpOccCat],'Site Support' [EmpOccCatDesc]  UNION \r\n                        SELECT 19 [EmpOccCat],'Construction Hand Grade II' [EmpOccCatDesc]  UNION \r\n                        SELECT 20 [EmpOccCat],'Operator Grade III' [EmpOccCatDesc]  UNION \r\n                        SELECT 21 [EmpOccCat],'Driver Grade II' [EmpOccCatDesc]  UNION \r\n                        SELECT 22 [EmpOccCat],'Site Support' [EmpOccCatDesc]  UNION \r\n                        SELECT 23 [EmpOccCat],'Construction Hand Grade I' [EmpOccCatDesc]  UNION \r\n                        SELECT 24 [EmpOccCat],'Operator Grade II' [EmpOccCatDesc]  UNION \r\n                        SELECT 25 [EmpOccCat],'Driver Grade I' [EmpOccCatDesc]  UNION \r\n                        SELECT 26 [EmpOccCat],'Site Support' [EmpOccCatDesc]  UNION \r\n                        SELECT 27 [EmpOccCat],'Operator Grade I' [EmpOccCatDesc]  UNION \r\n                        SELECT 28 [EmpOccCat],'Artisan' [EmpOccCatDesc]";
		DataTable table = DatabaseAdapter.GetTable(sql, null, shortNameFromClaim);
		return Infrastructure.DataTableToList<OccupationCategory>(table);
	}

	[Route("api/Payroll/GetOccupationLevels")]
	[HttpGet]
	public List<OccupationLevel> GetOccupationLevels()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string sql = "SELECT 0 [EmpOccLevel],'Unknown' [EmpOccLevelDesc] UNION\r\n                            SELECT 1 [EmpOccLevel],'Top Management' [EmpOccLevelDesc] UNION\r\n                            SELECT 2 [EmpOccLevel],'Senior Management' [EmpOccLevelDesc] UNION\r\n                            SELECT 3 [EmpOccLevel],'Professional, Mid Management' [EmpOccLevelDesc] UNION\r\n                            SELECT 4 [EmpOccLevel],'Skilled, Junior Management' [EmpOccLevelDesc] UNION\r\n                            SELECT 5 [EmpOccLevel],'Semi-skilled' [EmpOccLevelDesc] UNION\r\n                            SELECT 6 [EmpOccLevel],'Unskilled' [EmpOccLevelDesc] UNION\r\n                            SELECT 7 [EmpOccLevel],'Experienced Specialists' [EmpOccLevelDesc] UNION\r\n                            SELECT 8 [EmpOccLevel],'Supervisors' [EmpOccLevelDesc] UNION\r\n                            SELECT 9 [EmpOccLevel],'Academically Qualified' [EmpOccLevelDesc] UNION\r\n                            SELECT 10 [EmpOccLevel],'Foreman' [EmpOccLevelDesc] UNION\r\n                            SELECT 11 [EmpOccLevel],'Superintendent' [EmpOccLevelDesc] UNION\r\n                            SELECT 12 [EmpOccLevel],'Apprentice' [EmpOccLevelDesc]";
		DataTable table = DatabaseAdapter.GetTable(sql, null, shortNameFromClaim);
		return Infrastructure.DataTableToList<OccupationLevel>(table);
	}

	[Route("api/Payrol/GetPayPeriods")]
	[HttpGet]
	public List<PayPeriods> GetPayPeriods()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		object[] parms = new object[2] { "@PayrollId", payrollIdFromClaim };
		string sql = "SELECT YEARNO [YearNo],PERIODNO [PeriodNo],PSTARTDATE [PeriodStartDate],PENDDATE [PeriodEndDate],\r\n                            RIGHT('0' + CONVERT(VARCHAR(3), PERIODNO), 2) + ' (' + ISNULL(CONVERT(VARCHAR(10), CAST(PSTARTDATE AS DATE)),'Unknown') + ' - ' \r\n                            + ISNULL(CONVERT(VARCHAR(10), CAST(PENDDATE AS DATE)), 'Unknown') + ')' as [PeriodDescription]\r\n                            FROM PERIODENDDATES WHERE PAYROLLID = @PayrollId ORDER BY YEARNO,PERIODNO ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<PayPeriods>(table);
	}

	[Route("api/Payroll/GetPayrollValues")]
	[HttpGet]
	public List<PayrollValues> GetPayrollValues(int YearNo, int PeriodNo)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Payroll", "GetPayrollValues");
		object[] parms = new object[6] { "@PayrollId", payrollIdFromClaim, "@YearNo", YearNo, "@PeriodNo", PeriodNo };
		string sql = "SELECT E.EMPID [EmpId], EMPED.PRLID [PayrollId],EMPED.YEARNO [YearNo],EMPED.PERIODNO [PeriodNo], RTRIM(EMPED.EMPNUMBER) EmpNumber, RTRIM(EMPED.EDSNUMBER) EDSNumber, \r\n                            RTRIM(EDSETS.EDSCODE) [EDSCode],RTRIM(EDSETS.EDSDESCR) [EDSDescription],\r\n                            EMPED.THEMONEY [PayValue]\r\n                            FROM EMPED \r\n                            INNER JOIN EDSETS ON EMPED.EDSNUMBER = EDSETS.EDSNUMBER AND EMPED.PRLID = EDSETS.PAYROLLID AND EMPED.EDSHID = EDSETS.EDSHID\r\n                            INNER JOIN EMPLOYEES E ON E.EMPNUMBER = EMPED.EMPNUMBER AND E.PAYROLLID = EMPED.PRLID\r\n                            WHERE EMPED.PRLID = @PayrollId AND EMPED.YEARNO = @YearNo AND EMPED.PERIODNO = @PeriodNo AND ISNULL(EMPED.THEMONEY,0) <> 0\r\n                            ORDER BY EMPED.PRLID, EMPED.EMPNUMBER, EMPED.EDSHID, EMPED.EDSNUMBER";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<PayrollValues>(table);
	}

	[Route("api/Payroll/GetPayrollValuesPaged")]
	[HttpGet]
	public PayrollValuesPaged GetPayrollValuesPaged(int YearNo, int PeriodNo, long SkipRows = 0L)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Payroll", "GetPayrollValues");
		object[] parms = new object[8] { "@PayrollId", payrollIdFromClaim, "@YearNo", YearNo, "@PeriodNo", PeriodNo, "@SkipRows", SkipRows };
		string text = " WHERE EMPED.PRLID = @PayrollId AND EMPED.YEARNO = @YearNo AND EMPED.PERIODNO = @PeriodNo AND ISNULL(EMPED.THEMONEY,0) <> 0  ";
		string text2 = "SELECT COUNT(*) TotalCount FROM EMPED " + text;
		string text3 = "SELECT E.EMPID [EmpId], EMPED.PRLID [PayrollId],EMPED.YEARNO [YearNo],EMPED.PERIODNO [PeriodNo], RTRIM(EMPED.EMPNUMBER) EmpNumber, RTRIM(EMPED.EDSNUMBER) EDSNumber, \r\n                            RTRIM(EDSETS.EDSCODE) [EDSCode],RTRIM(EDSETS.EDSDESCR) [EDSDescription],\r\n                            EMPED.THEMONEY [PayValue]\r\n                            FROM EMPED \r\n                            INNER JOIN EDSETS ON EMPED.EDSNUMBER = EDSETS.EDSNUMBER AND EMPED.PRLID = EDSETS.PAYROLLID AND EMPED.EDSHID = EDSETS.EDSHID\r\n                            INNER JOIN EMPLOYEES E ON E.EMPNUMBER = EMPED.EMPNUMBER AND E.PAYROLLID = EMPED.PRLID " + text;
		text3 = text2 + " " + text3;
		text3 += " ORDER BY EMPED.PRLID, EMPED.EMPNUMBER, EMPED.EDSHID, EMPED.EDSNUMBER \r\n                            OFFSET @SkipRows ROWS \r\n                                    FETCH NEXT 1000 ROWS ONLY";
		DataSet dataSet = DatabaseAdapter.GetDataSet(text3, parms, shortNameFromClaim);
		long totalCount = long.Parse(dataSet.Tables[0].Rows[0]["TotalCount"].ToString());
		List<PayrollValues> payrollValues = Infrastructure.DataTableToList<PayrollValues>(dataSet.Tables[1]);
		PayrollValuesPaged payrollValuesPaged = new PayrollValuesPaged();
		payrollValuesPaged.TotalCount = totalCount;
		payrollValuesPaged.payrollValues = payrollValues;
		payrollValuesPaged.SkipRows = SkipRows;
		return payrollValuesPaged;
	}

	[Route("api/Payroll/GetPayrollCosts")]
	[HttpGet]
	public List<PayrollCost> GetPayrollCosts(int YearNo, int PeriodNo)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Payroll", "GetPayrollCosts");
		object[] parms = new object[6] { "@PayrollId", payrollIdFromClaim, "@YearNo", YearNo, "@PeriodNo", PeriodNo };
		string sql = "SELECT E.EMPID [EmpId], CC.[PAYROLLID] [PayrollId],CC.YEARNO [YearNo],CC.PERIODNO [PeriodNo], RTRIM(CC.EMPNUMBER) EmpNumber, SUM(CC.COST) [Cost]\r\n                           FROM CLOCKCARDS CC\r\n                            INNER JOIN EMPLOYEES E ON E.EMPNUMBER = CC.EMPNUMBER AND E.PAYROLLID = CC.PAYROLLID\r\n                            WHERE CC.PAYROLLID = @PayrollId AND CC.YEARNO = @YearNo AND CC.PERIODNO = @PeriodNo\r\n                            GROUP BY E.EMPID, CC.PAYROLLID,CC.YEARNO,CC.PERIODNO, CC.EMPNUMBER";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<PayrollCost>(table);
	}

	[Route("api/Payroll/CreateEmployeeLeave")]
	[HttpPost]
	public PostResult CreateEmployeeLeave(EmployeeLeave employeeLeaveDTO)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		EmployeeLeave employeeLeave = Infrastructure.HtmlEncodeClass(employeeLeaveDTO);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Payroll", "CreateLeave");
		Infrastructure.CheckLockedPayroll(payrollIdFromClaim, shortNameFromClaim);
		PostResult postResult = new PostResult();
		LeaveTypes leaveTypes = new LeaveTypes(shortNameFromClaim, payrollIdFromClaim);
		if (!leaveTypes.CheckExists(employeeLeave.LeaveType))
		{
			postResult.Reference = "";
			postResult.creationErrors = new List<InsertErrors>
			{
				new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid Leave Type"
				}
			};
			return postResult;
		}
		object[] parms = new object[18]
		{
			"@PayrollId", payrollIdFromClaim, "@EmployeeNumber", employeeLeave.EmployeeNumber, "@FromDate", employeeLeave.FromDate, "@ToDate", employeeLeave.ToDate, "@LeaveType", employeeLeave.LeaveType,
			"@BatchNo", employeeLeave.BatchNo, "@IsLeaveEncashment", employeeLeave.IsLeaveEncashment, "@Notes", employeeLeave.Notes, "@InDuration", employeeLeave.Duration
		};
		string sql = "DECLARE @YearNo INT, \r\n                            @PeriodNo INT,\r\n                            @PeriodStart DATETIME,\r\n                            @PeriodEnd DATETIME,\r\n                            @Duration DECIMAL(18,4) = @InDuration,\r\n                            @LeaveId INT = 0\r\n\r\n                            DECLARE @ErrTbl TABLE (RowNumber INT, RowError NVARCHAR(100))\r\n\r\n                            SELECT @FromDate = DATEADD(dd, DATEDIFF(dd, 0, @FromDate), 0),@ToDate = DATEADD(dd, DATEDIFF(dd, 0, @ToDate), 0)\r\n\r\n                            IF @Duration IS NULL\r\n                                BEGIN\r\n                                    SET @Duration = DATEDIFF(d,@FromDate,@ToDate) + 1\r\n                                END\r\n                                \r\n                            SELECT @YearNo = P.CURRYEARNO, @PeriodNo = P.CURRPERIOD,@PeriodStart = PD.PSTARTDATE,@PeriodEnd = PD.PENDDATE\r\n                            FROM PAYROLLS P \r\n                            INNER JOIN PERIODENDDATES PD ON PD.PAYROLLID = P.PAYROLLID and PD.PERIODNO = P.CURRPERIOD and PD.YEARNO = P.CURRYEARNO\r\n                            WHERE P.PAYROLLID = @PayrollId\r\n\r\n                            IF (@LeaveType <> 'LD' AND @IsLeaveEncashment =1 )\r\n                                BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Encashment only available for LeaveType LD - Annual Leave')\r\n\t                            END\r\n\r\n                            IF (@FromDate > @ToDate) \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'To Date earlier than From Date')\r\n\t                            END \r\n                    \r\n                            IF (@FromDate NOT BETWEEN @PeriodStart AND @PeriodEnd) \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Leave start not between period start (' + CONVERT(NVARCHAR,@PeriodStart,121) + ') and end (' + CONVERT(NVARCHAR,@PeriodEnd,121) + ')')\r\n\t                            END \r\n\r\n                            IF NOT EXISTS (SELECT EMPNUMBER FROM EMPLOYEES WHERE EMPNUMBER = @EmployeeNumber AND TERMDATE IS NULL AND PAYROLLID = @PayrollId) \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Employee does not exist or terminated')\r\n\t                            END \r\n                             IF EXISTS (SELECT ERID FROM [EMPREGLDSD] WHERE [PAYROLLID]=@PayrollId AND [EMPNUMBER]=@EmployeeNumber AND [FROMDATE]=@FromDate AND [TODATE]=@ToDate)\r\n\t\t\t                    BEGIN\r\n                                    INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Record already exists.')\r\n                                END\r\n\r\n                            IF (SELECT COUNT(*) FROM @ErrTbl WHERE RowError <> '') = 0 \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO [EMPREGLDSD]\r\n\t\t\t\t                    ([PAYROLLID],[EMPNUMBER],[PERIODNO],[YEARNO],[DNO],[FROMDATE],[TODATE],[RECTYPE],[BATCHNO],[HRLEAVERECORDID],[CALCDATE],[ISCALCULATED],[ISLEAVEENCASHMENT],[Notes],[STPLeaveType])\r\n\t\t\t\t                    VALUES \r\n\t\t\t\t                    (@PayrollId,@EmployeeNumber,@PeriodNo,@YearNo,@Duration,@FromDate,@ToDate,@LeaveType,@BatchNo,-1,DATEADD(d, -1, DATEADD(m, DATEDIFF(m, 0, @FromDate) + 1, 0)),0,@IsLeaveEncashment,@Notes,'')\r\n                                    SELECT @LeaveId =  SCOPE_IDENTITY() \r\n\t\t\t\t                    SELECT @LeaveId Reference\r\n\t\t\t                    END\r\n                            ELSE \r\n\t                            BEGIN\r\n\t\t                            SELECT NULL Reference\r\n\t\t                            SELECT * FROM @ErrTbl WHERE RowError <> ''\r\n\t                            END";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql, parms, shortNameFromClaim);
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		postResult.Reference = dataRow["Reference"].ToString();
		if (dataSet.Tables.Count == 2)
		{
			postResult.creationErrors = Infrastructure.DataTableToList<InsertErrors>(dataSet.Tables[1]);
		}
		return postResult;
	}

	[Route("api/Payroll/CreateEmployeeLeaveDateBased")]
	[HttpPost]
	public PostResult CreateEmployeeLeaveDateBased(EmployeeLeaveDateBased employeeLeavedatebasedDTO)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		EmployeeLeaveDateBased employeeLeaveDateBased = Infrastructure.HtmlEncodeClass(employeeLeavedatebasedDTO);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Payroll", "CreateLeave");
		Infrastructure.CheckLockedPayroll(payrollIdFromClaim, shortNameFromClaim);
		PostResult postResult = new PostResult();
		LeaveTypes leaveTypes = new LeaveTypes(shortNameFromClaim, payrollIdFromClaim);
		if (!leaveTypes.CheckExists(employeeLeaveDateBased.LeaveType))
		{
			postResult.Reference = "";
			postResult.creationErrors = new List<InsertErrors>
			{
				new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid Leave Type"
				}
			};
			return postResult;
		}
		object[] parms = new object[20]
		{
			"@PayrollId", payrollIdFromClaim, "@EmployeeNumber", employeeLeaveDateBased.EmployeeNumber, "@FromDate", employeeLeaveDateBased.FromDate, "@ToDate", employeeLeaveDateBased.ToDate, "@LeaveType", employeeLeaveDateBased.LeaveType,
			"@BatchNo", employeeLeaveDateBased.BatchNo, "@IsLeaveEncashment", employeeLeaveDateBased.IsLeaveEncashment, "@Notes", employeeLeaveDateBased.Notes, "@InDuration", employeeLeaveDateBased.Duration, "@CalcDate", employeeLeaveDateBased.CalcDate
		};
		string sql = "DECLARE @YearNo INT, \r\n                            @PeriodNo INT,\r\n                            @PeriodStart DATETIME,\r\n                            @PeriodEnd DATETIME,\r\n                            @Duration DECIMAL(18,4) = @InDuration,\r\n                            @LeaveId INT = 0,\r\n                            @LeavePayDateDriven BIT\r\n\r\n                            DECLARE @ErrTbl TABLE (RowNumber INT, RowError NVARCHAR(100))\r\n\r\n                            SELECT @FromDate = DATEADD(dd, DATEDIFF(dd, 0, @FromDate), 0),@ToDate = DATEADD(dd, DATEDIFF(dd, 0, @ToDate), 0)\r\n\r\n                            IF @Duration IS NULL\r\n                                BEGIN\r\n                                    SET @Duration = DATEDIFF(d,@FromDate,@ToDate) + 1\r\n                                END\r\n                                \r\n                            SELECT @YearNo = P.CURRYEARNO, @PeriodNo = P.CURRPERIOD,@PeriodStart = PD.PSTARTDATE,@PeriodEnd = PD.PENDDATE, @LeavePayDateDriven = P.LEAVEPAYDATEDRIVEN\r\n                            FROM PAYROLLS P \r\n                            INNER JOIN PERIODENDDATES PD ON PD.PAYROLLID = P.PAYROLLID and PD.PERIODNO = P.CURRPERIOD and PD.YEARNO = P.CURRYEARNO\r\n                            WHERE P.PAYROLLID = @PayrollId \r\n\r\n                            IF (@LeaveType <> 'LD' AND @IsLeaveEncashment =1 )\r\n                                BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Encashment only available for LeaveType LD - Annual Leave')\r\n\t                            END\r\n\r\n                            IF (@FromDate > @ToDate) \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'To Date earlier than From Date')\r\n\t                            END \r\n                    \r\n                            IF (@LeavePayDateDriven = 0)\r\n                                BEGIN\r\n                                    INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Payroll not configured for date based leave')\r\n                                END\r\n\r\n                            IF NOT EXISTS (SELECT EMPNUMBER FROM EMPLOYEES WHERE EMPNUMBER = @EmployeeNumber AND TERMDATE IS NULL AND PAYROLLID = @PayrollId) \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Employee does not exist or terminated')\r\n\t                            END \r\n                             IF EXISTS (SELECT ERID FROM [EMPREGLDSD] WHERE [PAYROLLID]=@PayrollId AND [EMPNUMBER]=@EmployeeNumber AND [FROMDATE]=@FromDate AND [TODATE]=@ToDate)\r\n\t\t\t                    BEGIN\r\n                                    INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Record already exists.')\r\n                                END\r\n\r\n                            IF (SELECT COUNT(*) FROM @ErrTbl WHERE RowError <> '') = 0 \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO [EMPREGLDSD]\r\n\t\t\t\t                    ([PAYROLLID],[EMPNUMBER],[PERIODNO],[YEARNO],[DNO],[FROMDATE],[TODATE],[RECTYPE],[BATCHNO],[HRLEAVERECORDID],[CALCDATE],[ISCALCULATED],[ISLEAVEENCASHMENT],[Notes],[STPLeaveType])\r\n\t\t\t\t                    VALUES \r\n\t\t\t\t                    (@PayrollId,@EmployeeNumber,@PeriodNo,@YearNo,@Duration,@FromDate,@ToDate,@LeaveType,@BatchNo,-1,@CalcDate,0,@IsLeaveEncashment,@Notes,'')\r\n                                    SELECT @LeaveId =  SCOPE_IDENTITY() \r\n\t\t\t\t                    SELECT @LeaveId Reference\r\n\t\t\t                    END\r\n                            ELSE \r\n\t                            BEGIN\r\n\t\t                            SELECT NULL Reference\r\n\t\t                            SELECT * FROM @ErrTbl WHERE RowError <> ''\r\n\t                            END";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql, parms, shortNameFromClaim);
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		postResult.Reference = dataRow["Reference"].ToString();
		if (dataSet.Tables.Count == 2)
		{
			postResult.creationErrors = Infrastructure.DataTableToList<InsertErrors>(dataSet.Tables[1]);
		}
		return postResult;
	}

	[Route("api/Payroll/GetLeave")]
	[HttpGet]
	public List<EmployeeLeave> GetLeave([Required] string EmployeeNumber)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Payroll", "CreateLeave");
		object[] parms = new object[4] { "@PayrollId", payrollIdFromClaim, "@EmployeeNumber", EmployeeNumber };
		string sql = "SELECT LR.ERID LeaveId,LR.EMPNUMBER EmployeeNumber,LR.FROMDATE FromDate,LR.TODATE ToDate,LR.DNO Duration,LR.RECTYPE LeaveType,LR.BATCHNO BatchNo,LR.ISLEAVEENCASHMENT IsLeaveEncashment,LR.Notes  \r\n                            FROM EMPREGLDSD LR\r\n                            INNER JOIN PAYROLLS P ON LR.PAYROLLID = P.PAYROLLID and LR.PERIODNO = P.CURRPERIOD and LR.YEARNO = P.CURRYEARNO\r\n                            WHERE ISCALCULATED = 0 AND EMPNUMBER = @EmployeeNumber AND LR.PAYROLLID = @PayrollId";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<EmployeeLeave>(table);
	}

	[Route("api/Payroll/UpdateEmployeeLeave")]
	[HttpPost]
	public PostResult UpdateEmployeeLeave(EmployeeLeave employeeLeaveDTO)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		EmployeeLeave employeeLeave = Infrastructure.HtmlEncodeClass(employeeLeaveDTO);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Payroll", "CreateLeave");
		Infrastructure.CheckLockedPayroll(payrollIdFromClaim, shortNameFromClaim);
		PostResult postResult = new PostResult();
		LeaveTypes leaveTypes = new LeaveTypes(shortNameFromClaim, payrollIdFromClaim);
		if (!leaveTypes.CheckExists(employeeLeave.LeaveType))
		{
			postResult.Reference = "";
			postResult.creationErrors = new List<InsertErrors>
			{
				new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid Leave Type"
				}
			};
			return postResult;
		}
		object[] parms = new object[20]
		{
			"@LeaveId", employeeLeave.LeaveId, "@PayrollId", payrollIdFromClaim, "@EmployeeNumber", employeeLeave.EmployeeNumber, "@FromDate", employeeLeave.FromDate, "@ToDate", employeeLeave.ToDate,
			"@LeaveType", employeeLeave.LeaveType, "@BatchNo", employeeLeave.BatchNo, "@IsLeaveEncashment", employeeLeave.IsLeaveEncashment, "@Notes", employeeLeave.Notes, "@InDuration", employeeLeave.Duration
		};
		string sql = "DECLARE @YearNo INT, \r\n                            @PeriodNo INT,\r\n                            @PeriodStart DATETIME,\r\n                            @PeriodEnd DATETIME,\r\n                            @Duration DECIMAL(18,4) = @InDuration\r\n\r\n                            DECLARE @ErrTbl TABLE (RowNumber INT, RowError NVARCHAR(100))\r\n\r\n                            SELECT @FromDate = DATEADD(dd, DATEDIFF(dd, 0, @FromDate), 0),@ToDate = DATEADD(dd, DATEDIFF(dd, 0, @ToDate), 0)\r\n                            IF (@Duration IS NULL)  \r\n                                BEGIN\r\n                                    SET @Duration = DATEDIFF(d,@FromDate,@ToDate) + 1\r\n                                END\r\n\r\n                            SELECT @YearNo = P.CURRYEARNO, @PeriodNo = P.CURRPERIOD,@PeriodStart = PD.PSTARTDATE,@PeriodEnd = PD.PENDDATE\r\n                            FROM PAYROLLS P \r\n                            INNER JOIN PERIODENDDATES PD ON PD.PAYROLLID = P.PAYROLLID and PD.PERIODNO = P.CURRPERIOD and PD.YEARNO = P.CURRYEARNO\r\n                            WHERE P.PAYROLLID = @PayrollId\r\n                            \r\n                             IF (@LeaveType <> 'LD' AND @IsLeaveEncashment =1 )\r\n                                BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Encashment only available for LeaveType LD - Annual Leave')\r\n\t                            END \r\n\r\n                            IF (@FromDate > @ToDate) \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'To Date earlier than From Date')\r\n\t                            END \r\n\r\n                            IF (@FromDate NOT BETWEEN @PeriodStart AND @PeriodEnd) \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Leave start not between period start (' + CONVERT(NVARCHAR,@PeriodStart,121) + ') and end (' + CONVERT(NVARCHAR,@PeriodEnd,121) + ')')\r\n\t                            END \r\n\r\n                            IF NOT EXISTS (SELECT EMPNUMBER FROM EMPLOYEES WHERE EMPNUMBER = @EmployeeNumber AND TERMDATE IS NULL AND PAYROLLID = @PayrollId) \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Employee does not exist or terminated')\r\n\t                            END \r\n\t\t\t\t\t\t\tIF NOT EXISTS (SELECT ERID FROM [EMPREGLDSD] WHERE ERID = @LeaveId AND EMPNUMBER = @EmployeeNumber AND PAYROLLID = @PayrollId AND ISCALCULATED = 0\r\n\t\t\t\t\t\t\t\t\t\t\tAND PERIODNO = @PeriodNo AND YEARNO = @YearNo)\r\n\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\tINSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Leave record does not exist or not updatable')\r\n\t\t\t\t\t\t\t\tEND\r\n\r\n                            IF EXISTS (SELECT ERID FROM [EMPREGLDSD] WHERE [PAYROLLID]=@PayrollId AND [EMPNUMBER]=@EmployeeNumber AND [FROMDATE]=@FromDate AND [TODATE]=@ToDate AND ERID <> @LeaveId)\r\n\t\t\t                    BEGIN\r\n                                    INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Update will cause a duplicate.')\r\n                                END\r\n\r\n                            IF (SELECT COUNT(*) FROM @ErrTbl WHERE RowError <> '') = 0 \r\n\t                            BEGIN\r\n\t\t                            UPDATE [EMPREGLDSD]\r\n\t\t\t\t                    SET\t[DNO] = @Duration,[FROMDATE] = @FromDate,[TODATE] = @ToDate,[RECTYPE] = @LeaveType,[BATCHNO] = @BatchNo,\r\n\t\t\t\t\t\t\t\t\t[ISLEAVEENCASHMENT] = @IsLeaveEncashment,[Notes] = @Notes\r\n\t\t\t\t\t\t\t\t\tWHERE ERID = @LeaveId\r\n\t\t\t\t                    SELECT 'Updated' Reference\r\n\t\t\t                    END\r\n                            ELSE \r\n\t                            BEGIN\r\n\t\t                            SELECT NULL Reference\r\n\t\t                            SELECT * FROM @ErrTbl WHERE RowError <> ''\r\n\t                            END";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql, parms, shortNameFromClaim);
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		postResult.Reference = dataRow["Reference"].ToString();
		if (dataSet.Tables.Count == 2)
		{
			postResult.creationErrors = Infrastructure.DataTableToList<InsertErrors>(dataSet.Tables[1]);
		}
		return postResult;
	}

	[Route("api/Payroll/UpdateEmployeeLeaveDateBased")]
	[HttpPost]
	public PostResult UpdateEmployeeLeaveDateBased(EmployeeLeaveDateBased employeeLeavedatebasedDTO)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		EmployeeLeaveDateBased employeeLeaveDateBased = Infrastructure.HtmlEncodeClass(employeeLeavedatebasedDTO);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Payroll", "CreateLeave");
		Infrastructure.CheckLockedPayroll(payrollIdFromClaim, shortNameFromClaim);
		PostResult postResult = new PostResult();
		LeaveTypes leaveTypes = new LeaveTypes(shortNameFromClaim, payrollIdFromClaim);
		if (!leaveTypes.CheckExists(employeeLeaveDateBased.LeaveType))
		{
			postResult.Reference = "";
			postResult.creationErrors = new List<InsertErrors>
			{
				new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid Leave Type"
				}
			};
			return postResult;
		}
		object[] parms = new object[22]
		{
			"@LeaveId", employeeLeaveDateBased.LeaveId, "@PayrollId", payrollIdFromClaim, "@EmployeeNumber", employeeLeaveDateBased.EmployeeNumber, "@FromDate", employeeLeaveDateBased.FromDate, "@ToDate", employeeLeaveDateBased.ToDate,
			"@LeaveType", employeeLeaveDateBased.LeaveType, "@BatchNo", employeeLeaveDateBased.BatchNo, "@IsLeaveEncashment", employeeLeaveDateBased.IsLeaveEncashment, "@Notes", employeeLeaveDateBased.Notes, "@InDuration", employeeLeaveDateBased.Duration,
			"@CalcDate", employeeLeaveDateBased.CalcDate
		};
		string sql = "DECLARE @YearNo INT, \r\n                            @PeriodNo INT,\r\n                            @PeriodStart DATETIME,\r\n                            @PeriodEnd DATETIME,\r\n                            @Duration DECIMAL(18,4) = @InDuration,\r\n                            @LeavePayDateDriven BIT\r\n\r\n                            DECLARE @ErrTbl TABLE (RowNumber INT, RowError NVARCHAR(100))\r\n\r\n                            SELECT @FromDate = DATEADD(dd, DATEDIFF(dd, 0, @FromDate), 0),@ToDate = DATEADD(dd, DATEDIFF(dd, 0, @ToDate), 0)\r\n                            IF (@Duration IS NULL)  \r\n                                BEGIN\r\n                                    SET @Duration = DATEDIFF(d,@FromDate,@ToDate) + 1\r\n                                END\r\n\r\n                            SELECT @YearNo = P.CURRYEARNO, @PeriodNo = P.CURRPERIOD,@PeriodStart = PD.PSTARTDATE,@PeriodEnd = PD.PENDDATE, @LeavePayDateDriven = P.LEAVEPAYDATEDRIVEN\r\n                            FROM PAYROLLS P \r\n                            INNER JOIN PERIODENDDATES PD ON PD.PAYROLLID = P.PAYROLLID and PD.PERIODNO = P.CURRPERIOD and PD.YEARNO = P.CURRYEARNO\r\n                            WHERE P.PAYROLLID = @PayrollId \r\n                            \r\n                             IF (@LeaveType <> 'LD' AND @IsLeaveEncashment =1 )\r\n                                BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Encashment only available for LeaveType LD - Annual Leave')\r\n\t                            END \r\n\r\n                            IF (@FromDate > @ToDate) \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'To Date earlier than From Date')\r\n\t                            END \r\n\r\n                            IF (@LeavePayDateDriven = 0) \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Payroll not configured for date based leave')\r\n\t                            END \r\n\r\n                            IF NOT EXISTS (SELECT EMPNUMBER FROM EMPLOYEES WHERE EMPNUMBER = @EmployeeNumber AND TERMDATE IS NULL AND PAYROLLID = @PayrollId) \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Employee does not exist or terminated')\r\n\t                            END \r\n\t\t\t\t\t\t\tIF NOT EXISTS (SELECT ERID FROM [EMPREGLDSD] WHERE ERID = @LeaveId AND EMPNUMBER = @EmployeeNumber AND PAYROLLID = @PayrollId AND ISCALCULATED = 0\r\n\t\t\t\t\t\t\t\t\t\t\tAND PERIODNO = @PeriodNo AND YEARNO = @YearNo)\r\n\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\tINSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Leave record does not exist or not updatable')\r\n\t\t\t\t\t\t\t\tEND\r\n\r\n                            IF EXISTS (SELECT ERID FROM [EMPREGLDSD] WHERE [PAYROLLID]=@PayrollId AND [EMPNUMBER]=@EmployeeNumber AND [FROMDATE]=@FromDate AND [TODATE]=@ToDate AND ERID <> @LeaveId)\r\n\t\t\t                    BEGIN\r\n                                    INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Update will cause a duplicate.')\r\n                                END\r\n\r\n                            IF (SELECT COUNT(*) FROM @ErrTbl WHERE RowError <> '') = 0 \r\n\t                            BEGIN\r\n\t\t                            UPDATE [EMPREGLDSD]\r\n\t\t\t\t                    SET\t[DNO] = @Duration,[FROMDATE] = @FromDate,[TODATE] = @ToDate,[RECTYPE] = @LeaveType,[BATCHNO] = @BatchNo,\r\n\t\t\t\t\t\t\t\t\t[ISLEAVEENCASHMENT] = @IsLeaveEncashment,[Notes] = @Notes, [CALCDATE] = @CalcDate \r\n\t\t\t\t\t\t\t\t\tWHERE ERID = @LeaveId\r\n\t\t\t\t                    SELECT 'Updated' Reference\r\n\t\t\t                    END\r\n                            ELSE \r\n\t                            BEGIN\r\n\t\t                            SELECT NULL Reference\r\n\t\t                            SELECT * FROM @ErrTbl WHERE RowError <> ''\r\n\t                            END";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql, parms, shortNameFromClaim);
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		postResult.Reference = dataRow["Reference"].ToString();
		if (dataSet.Tables.Count == 2)
		{
			postResult.creationErrors = Infrastructure.DataTableToList<InsertErrors>(dataSet.Tables[1]);
		}
		return postResult;
	}

	[Route("api/Payroll/DeleteEmployeeLeave")]
	[HttpDelete]
	public PostResult DeleteEmployeeLeave([Required] int LeaveId, [Required] string EmployeeNumber)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Payroll", "CreateLeave");
		Infrastructure.CheckLockedPayroll(payrollIdFromClaim, shortNameFromClaim);
		PostResult postResult = new PostResult();
		object[] parms = new object[6] { "@PayrollId", payrollIdFromClaim, "@EmployeeNumber", EmployeeNumber, "@LeaveId", LeaveId };
		string sql = "DECLARE @YearNo INT, \r\n                            @PeriodNo INT,\r\n                            @PeriodStart DATETIME,\r\n                            @PeriodEnd DATETIME,\r\n                            @Duration INT\r\n\r\n                            DECLARE @ErrTbl TABLE (RowNumber INT, RowError NVARCHAR(100))\r\n\r\n                            SELECT @YearNo = P.CURRYEARNO, @PeriodNo = P.CURRPERIOD,@PeriodStart = PD.PSTARTDATE,@PeriodEnd = PD.PENDDATE\r\n                            FROM PAYROLLS P \r\n                            INNER JOIN PERIODENDDATES PD ON PD.PAYROLLID = P.PAYROLLID and PD.PERIODNO = P.CURRPERIOD and PD.YEARNO = P.CURRYEARNO\r\n                            WHERE P.PAYROLLID = @PayrollId\r\n\r\n              \t\t\t\tIF NOT EXISTS (SELECT ERID FROM [EMPREGLDSD] WHERE ERID = @LeaveId AND EMPNUMBER = @EmployeeNumber AND PAYROLLID = @PayrollId AND ISCALCULATED = 0\r\n\t\t\t\t\t\t\t\t\t\t\tAND PERIODNO = @PeriodNo AND YEARNO = @YearNo)\r\n\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\tINSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Leave record does not exist or not updatable')\r\n\t\t\t\t\t\t\t\tEND\r\n\t\t\t\t\t\t\t\r\n                            IF (SELECT COUNT(*) FROM @ErrTbl WHERE RowError <> '') = 0 \r\n\t                            BEGIN\r\n\t\t                            DELETE FROM [EMPREGLDSD]\r\n\t\t\t\t\t\t\t\t\tWHERE ERID = @LeaveId\r\n\t\t\t\t                    SELECT 'DELETED' Reference\r\n\t\t\t                    END\r\n                            ELSE \r\n\t                            BEGIN\r\n\t\t                            SELECT NULL Reference\r\n\t\t                            SELECT * FROM @ErrTbl WHERE RowError <> ''\r\n\t                            END";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql, parms, shortNameFromClaim);
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		postResult.Reference = dataRow["Reference"].ToString();
		if (dataSet.Tables.Count == 2)
		{
			postResult.creationErrors = Infrastructure.DataTableToList<InsertErrors>(dataSet.Tables[1]);
		}
		return postResult;
	}

	[Route("api/Payroll/SaveEmployee")]
	[HttpPost]
	public PostResult SaveEmployee(EmployeeUpdate employeeDTO)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		EmployeeUpdate employee = Infrastructure.HtmlEncodeClass(employeeDTO);
		employee.TermDate = null;
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Payroll", "CreateEmployee");
		Infrastructure.CheckLockedPayroll(payrollIdFromClaim, shortNameFromClaim);
		PostResult postResult = new PostResult();
		postResult.Reference = "";
		postResult.creationErrors = new List<InsertErrors>();
		if (employee.EmpNumber == null || employee.EmpNumber == "")
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Invalid EmpNumber"
			});
		}
		if (employee.EmpName == null || employee.EmpName == "")
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "EmpName is required"
			});
		}
		if (employee.Initials == null || employee.Initials == "")
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Initials is required"
			});
		}
		if (employee.Birthday == default(DateTime))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Birthday is required"
			});
		}
		if ((employee.IdNum == null || employee.IdNum == "") && (employee.PassportNo == null || employee.PassportNo == ""))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "IdNum or PassportNo is required"
			});
		}
		EmployeeCountries employeeCountries = new EmployeeCountries(shortNameFromClaim);
		if (employee.PassCountryIssue == null || employee.PassCountryIssue == "" || !employeeCountries.CheckPassportCodeExists(employee.PassCountryIssue))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Valid PassCountryIssue is required"
			});
		}
		Genders genders = new Genders();
		if (employee.Sex == null || employee.Sex == "" || !genders.CheckExists(employee.Sex))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Valid Sex(Gender) is required"
			});
		}
		EthnicGroups ethnicGroups = new EthnicGroups();
		if (employee.Race == null || employee.Race == "" || !ethnicGroups.CheckExists(employee.Race))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Valid Race(Ethnic Group) is required"
			});
		}
		MaritalStatus maritalStatus = new MaritalStatus();
		if (employee.MaritalStatus == null || employee.MaritalStatus == "" || !maritalStatus.CheckExists(employee.MaritalStatus))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Valid Marital Status is required"
			});
		}
		NatureOfPerson natureOfPerson = new NatureOfPerson();
		if (employee.Nature == null || employee.Nature == "" || !natureOfPerson.CheckExists(employee.Nature))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Valid Nature is required"
			});
		}
		if (employee.Tel2 == null || employee.Tel2 == "")
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Tel2 is required"
			});
		}
		if (employee.AddrStreet == null || employee.AddrStreet == "")
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "AddrStreet is required"
			});
		}
		if ((employee.AddrSuburb == null || employee.AddrSuburb == "") && (employee.AddrCity == null || employee.AddrCity == ""))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "AddrSuburb or AddrCity is required"
			});
		}
		if (employee.PCode == null || employee.PCode == "")
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "PCode is required"
			});
		}
		if (employee.PCode == null || employee.PCode == "")
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "PCode is required"
			});
		}
		if (employee.AccountHolderName == null || employee.AccountHolderName == "")
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "AccountHolderName is required"
			});
		}
		BankAccountRelationships bankAccountRelationships = new BankAccountRelationships();
		if (!employee.AccountHolderRelationship.HasValue || !bankAccountRelationships.CheckExists(employee.AccountHolderRelationship.ToString()))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Valid AccountHolderRelationship is required"
			});
		}
		if (employee.BankAccount == null || employee.BankAccount == "")
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "BankAccount is required"
			});
		}
		BankAccountTypes bankAccountTypes = new BankAccountTypes();
		if (employee.BankAccType == null && !bankAccountTypes.CheckExists(employee.BankAccType))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Valid BankAccType is required"
			});
		}
		if (employee.BankBranchCode == null || employee.BankBranchCode == "")
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "BankBranchCode is required"
			});
		}
		if (!employee.Dependents.HasValue)
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Dependents is required"
			});
		}
		if (employee.StartDate == default(DateTime))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "StartDate is required"
			});
		}
		PayTypes payTypes = new PayTypes();
		if (employee.TypePayment == null || !payTypes.CheckExists(employee.TypePayment))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Valid TypePayment is required"
			});
		}
		PaymentMethods paymentMethods = new PaymentMethods();
		if (employee.PayBy == null || !paymentMethods.CheckExists(employee.PayBy))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Valid Payby is required"
			});
		}
		if (!employee.Rate1.HasValue)
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Rate1 is required"
			});
		}
		EDSets eDSets = new EDSets(shortNameFromClaim, payrollIdFromClaim);
		if (!employee.EdshId.HasValue || !eDSets.CheckExists(employee.EdshId))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Valid EdshId is required"
			});
		}
		TaxAllocations taxAllocations = new TaxAllocations(shortNameFromClaim);
		if (employee.TaxAlloc == null || employee.TaxAlloc == "" || !taxAllocations.CheckExists(employee.TaxAlloc))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Valid TaxAlloc is required"
			});
		}
		if (employee.SicCode == null || employee.SicCode == "")
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "SicCode is required"
			});
		}
		if (employee.Grade == null || employee.Grade == "")
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Grade is required"
			});
		}
		if (employee.ProvinceId.HasValue)
		{
			Provinces provinces = new Provinces(shortNameFromClaim);
			if (!provinces.CheckExists(employee.ProvinceId))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid ProvinceId"
				});
			}
		}
		if (employee.AltIdNumType.HasValue)
		{
			AltIdentificationTypes altIdentificationTypes = new AltIdentificationTypes();
			if (!altIdentificationTypes.CheckExists(employee.AltIdNumType.ToString()))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid AltIdNumType"
				});
			}
		}
		if (employee.AddrCountryCode != null && !employeeCountries.CheckExists(employee.AddrCountryCode))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Invalid AddrCountryCode"
			});
		}
		if (employee.PostStructure.HasValue)
		{
			PostalStructures postalStructures = new PostalStructures();
			if (!postalStructures.CheckExists(employee.PostStructure.ToString()))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid PostStructure"
				});
			}
		}
		if (employee.PosAddrType.HasValue)
		{
			PostalAddressTypes postalAddressTypes = new PostalAddressTypes();
			if (!postalAddressTypes.CheckExists(employee.PosAddrType.ToString()))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid PosAddrType"
				});
			}
		}
		if (employee.PosAddrCountry != null && !employeeCountries.CheckExists(employee.PosAddrCountry))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Invalid PosAddrCountry"
			});
		}
		if (employee.DepDiv.HasValue && employee.DepDiv != 0)
		{
			Divisions divisions = new Divisions(shortNameFromClaim, payrollIdFromClaim);
			if (!divisions.CheckExists(employee.DepDiv))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid DepDiv"
				});
			}
		}
		if (employee.PayPoint != null)
		{
			Paypoints paypoints = new Paypoints(shortNameFromClaim, payrollIdFromClaim);
			if (!paypoints.CheckExists(employee.PayPoint))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid PayPoint"
				});
			}
		}
		if (employee.ForemanNum != null)
		{
			Foremen foremen = new Foremen(shortNameFromClaim, payrollIdFromClaim);
			if (!foremen.CheckExists(employee.ForemanNum))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid ForemanNum"
				});
			}
		}
		if (employee.CarCat != null)
		{
			CarCategories carCategories = new CarCategories();
			if (!carCategories.CheckExists(employee.CarCat))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid CarCat"
				});
			}
		}
		DirectiveTypes directiveTypes = new DirectiveTypes();
		if (employee.DirectiveType.HasValue && !directiveTypes.CheckExists(employee.DirectiveType.ToString()))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Invalid DirectiveType"
			});
		}
		if (employee.DirectiveType2.HasValue && !directiveTypes.CheckExists(employee.DirectiveType2.ToString()))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Invalid DirectiveType2"
			});
		}
		if (employee.DirectiveType3.HasValue && !directiveTypes.CheckExists(employee.DirectiveType3.ToString()))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Invalid DirectiveType3"
			});
		}
		if (employee.DirectiveType4.HasValue && !directiveTypes.CheckExists(employee.DirectiveType4.ToString()))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Invalid DirectiveType4"
			});
		}
		if (employee.DirectiveType5.HasValue && !directiveTypes.CheckExists(employee.DirectiveType5.ToString()))
		{
			postResult.creationErrors.Add(new InsertErrors
			{
				RowNumber = 0,
				RowError = "Invalid DirectiveType5"
			});
		}
		if (employee.SSCode != null)
		{
			RateStamps rateStamps = new RateStamps(shortNameFromClaim, payrollIdFromClaim);
			if (!rateStamps.CheckExists(employee.SSCode))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid SSCode"
				});
			}
		}
		if (employee.It3ReasonCode != null)
		{
			IT3Reasons iT3Reasons = new IT3Reasons();
			if (!iT3Reasons.CheckExists(employee.It3ReasonCode))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid It3ReasonCode"
				});
			}
		}
		if (employee.EmpOccCat.HasValue)
		{
			OccupationalCategories occupationalCategories = new OccupationalCategories();
			if (!occupationalCategories.CheckExists(employee.EmpOccCat.ToString()))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid EmpOccCat"
				});
			}
		}
		if (employee.EmpOcclevel.HasValue)
		{
			OccupationalLevels occupationalLevels = new OccupationalLevels();
			if (!occupationalLevels.CheckExists(employee.EmpOcclevel.ToString()))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid EmpOcclevel"
				});
			}
		}
		if (employee.Employlevel.HasValue)
		{
			EmploymentLevels employmentLevels = new EmploymentLevels();
			if (!employmentLevels.CheckExists(employee.Employlevel.ToString()))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid Employlevel"
				});
			}
		}
		if (employee.EmpStatus != null)
		{
			EmployeeStatus employeeStatus = new EmployeeStatus();
			if (!employeeStatus.CheckExists(employee.EmpStatus))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid EmpStatus"
				});
			}
		}
		if (employee.EqMove.HasValue)
		{
			EquityMovements equityMovements = new EquityMovements();
			if (!equityMovements.CheckExists(employee.EqMove.ToString()))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid EqMove"
				});
			}
		}
		if (employee.TaskGrade != null)
		{
			TaskGrades taskGrades = new TaskGrades();
			if (!taskGrades.CheckExists(employee.TaskGrade))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid TaskGrade"
				});
			}
		}
		if (employee.UnionCode != null)
		{
			UnionCodes unionCodes = new UnionCodes();
			if (!unionCodes.CheckExists(employee.UnionCode))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid UnionCode"
				});
			}
		}
		if (employee.AvgWeekdays != null)
		{
			NumberOfWorkingDays numberOfWorkingDays = new NumberOfWorkingDays();
			if (!numberOfWorkingDays.CheckExists(employee.AvgWeekdays))
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid AvgWeekdays"
				});
			}
		}
		if (employee.DefCostAlloc != null)
		{
			CostAllocationTypes costAllocationTypes = new CostAllocationTypes();
			ScreenLookup screenLookup = costAllocationTypes.CheckExists(employee.DefCostAlloc);
			if (screenLookup == null)
			{
				postResult.creationErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid DefCostAlloc"
				});
			}
			else
			{
				employee.DefCostAlloc = screenLookup.Code;
				LedgerCodes ledgerCodes = new LedgerCodes(shortNameFromClaim, employee.DefCostAlloc);
				switch (employee.DefCostAlloc)
				{
				case "Contracts":
				{
					Contracts contracts = new Contracts(shortNameFromClaim, payrollIdFromClaim);
					Activities activities = new Activities(shortNameFromClaim);
					if (!employee.DefContrId.HasValue || !contracts.CheckExists(employee.DefContrId) || !employee.DefLedgerId.HasValue || !ledgerCodes.CheckExists(employee.DefLedgerId) || !employee.DefActId.HasValue || !activities.CheckExists(employee.DefActId))
					{
						postResult.creationErrors.Add(new InsertErrors
						{
							RowNumber = 0,
							RowError = "DefCostAlloc = 'Contracts' - DefContrId + DefLedgerId + DefActId required"
						});
						break;
					}
					employee.DefContrNum = contracts.Items.FirstOrDefault((Contract x) => x.Id == employee.DefContrId)?.Code ?? "";
					employee.DefActNum = activities.Items.FirstOrDefault((Activity x) => x.Id == employee.DefActId)?.Code ?? "";
					employee.DefLedgerCode = ledgerCodes.Items.FirstOrDefault((LedgerCode x) => x.Id == employee.DefLedgerId)?.Code ?? "";
					break;
				}
				case "Plant":
				{
					PlantItems plantItems = new PlantItems(shortNameFromClaim, payrollIdFromClaim);
					if (employee.DefPlant == null || !plantItems.CheckExists(employee.DefPlant) || !ledgerCodes.CheckExists(employee.DefLedgerId))
					{
						postResult.creationErrors.Add(new InsertErrors
						{
							RowNumber = 0,
							RowError = "DefCostAlloc = 'Plant' - DefLedgerId + DefPlant required"
						});
					}
					else
					{
						employee.DefLedgerCode = ledgerCodes.Items.FirstOrDefault((LedgerCode x) => x.Id == employee.DefLedgerId)?.Code ?? "";
					}
					break;
				}
				case "Overheads":
				{
					Divisions divisions2 = new Divisions(shortNameFromClaim, payrollIdFromClaim);
					int.TryParse(employee.DefDivisionId, out var result);
					if (!divisions2.CheckExists(result) || !ledgerCodes.CheckExists(employee.DefLedgerId))
					{
						postResult.creationErrors.Add(new InsertErrors
						{
							RowNumber = 0,
							RowError = "DefCostAlloc = 'Overheads' - DefLedgerId + DefDivisionId required"
						});
					}
					else
					{
						employee.DefLedgerCode = ledgerCodes.Items.FirstOrDefault((LedgerCode x) => x.Id == employee.DefLedgerId)?.Code ?? "";
					}
					break;
				}
				case "Balance Sheet":
					if (!employee.DefLedgerId.HasValue || !ledgerCodes.CheckExists(employee.DefLedgerId))
					{
						postResult.creationErrors.Add(new InsertErrors
						{
							RowNumber = 0,
							RowError = "DefCostAlloc = 'Balance Sheet' - DefLedgerId required"
						});
					}
					break;
				}
			}
		}
		if (postResult.creationErrors.Count != 0)
		{
			return postResult;
		}
		List<object> list = new List<object> { "@PayrollId", payrollIdFromClaim, "@UserId", valueFromClaim, "@EmpNumber", employee.EmpNumber };
		List<EmployeeDBMap> dBFieldList = new EmployeeDBMap().GetDBFieldList();
		List<EmployeeDBMap> extDBFieldList = new EmployeeDBMap().GetExtDBFieldList();
		string text = "DECLARE @PeriodNo INT = 0,@YearNo INT = 0,@RunNo INT = 0,@EmpId INT = 0, \n";
		string text2 = "SELECT ";
		string text3 = "";
		bool flag = false;
		int num = 1;
		foreach (EmployeeDBMap item in dBFieldList)
		{
			if (item.SchemaField != "" && item.SchemaField != "EmpNumber")
			{
				text = text + "@C_" + item.DBFieldName + " " + item.DataType + ",";
				text2 = ((!item.StringField || !(item.DBFieldName != "NOTES")) ? (text2 + " @C_" + item.DBFieldName + " = [E].[" + item.DBFieldName + "] ,") : (text2 + " @C_" + item.DBFieldName + " = RTRIM([E].[" + item.DBFieldName + "]) ,"));
				if (num == 3)
				{
					text += "\n";
					text2 += "\n";
					num = 0;
				}
				num++;
				if ((item.DBFieldName == "RATE1" || item.DBFieldName == "RATE2" || item.DBFieldName == "RATE3" || item.DBFieldName == "TRAVELRATE") && !flag)
				{
					text3 += " IF (@C_RATE1 <> @RATE1 AND @RATE1 IS NOT NULL) OR  (@C_RATE2 <> @RATE2 AND @RATE2 IS NOT NULL) OR  (@C_RATE3 <> @RATE3 AND @RATE3 IS NOT NULL) OR  (@C_TRAVELRATE <> @TRAVELRATE AND @TRAVELRATE IS NOT NULL)  \n BEGIN \nINSERT INTO EMPRATEHISTORY (PRLID, EMPNUMBER, RATE1FROM, RATE1TO, RATE2FROM, RATE2TO, RATE3FROM,RATE3TO, TRRATEFROM, TRRATETO, THEDATE, USERID, PERIODNO, YEARNO) \n VALUES (@PayrollId,@EmpNumber, CASE WHEN @C_RATE1 <> @RATE1 THEN @C_RATE1 ELSE 0 END, \nCASE WHEN @C_RATE1 <> @RATE1 THEN @RATE1 ELSE 0 END, \nCASE WHEN @C_RATE2 <> @RATE2 THEN @C_RATE2 ELSE 0 END, \nCASE WHEN @C_RATE2 <> @RATE2 THEN @RATE2 ELSE 0 END, \nCASE WHEN @C_RATE3 <> @RATE3 THEN @C_RATE3 ELSE 0 END, \nCASE WHEN @C_RATE3 <> @RATE3 THEN @RATE3 ELSE 0 END, \nCASE WHEN @C_TRAVELRATE <> @TRAVELRATE THEN @C_TRAVELRATE ELSE 0 END, \nCASE WHEN @C_TRAVELRATE <> @TRAVELRATE THEN @TRAVELRATE ELSE 0 END, \nGETDATE(),@UserId,@PeriodNo,@YearNo)\nUPDATE EMPLOYEES SET COST=0,NETT=0,ISREADY=0,CHEQUENO=-1,PSLPTIMESPRINT=0 WHERE EMPNUMBER = @EMPNUMBER\nINSERT INTO EMPOTHERHISTORY (PRLID, EMPNUMBER, EVENTDESCR, EVENTDATE, USERID, PERIODNO, ColumnName, ColumnDataType, OldValue, NewValue) VALUES \n(@PayrollId,@EMPNUMBER,'Rates changed for Employee Number ' + @EMPNUMBER + ''''\n,GETDATE(), @UserId,@PeriodNo,NULL,NULL,NULL,NULL) \nEND \n";
					flag = true;
				}
				else if (item.DBFieldName != "RATE1" && item.DBFieldName != "RATE2" && item.DBFieldName != "RATE3" && item.DBFieldName != "TRAVELRATE")
				{
					text3 = text3 + " IF @C_" + item.DBFieldName + " <> @" + item.DBFieldName + " AND @" + item.DBFieldName + " IS NOT NULL \n BEGIN \nINSERT INTO EMPOTHERHISTORY (PRLID, EMPNUMBER, EVENTDESCR, EVENTDATE, USERID, PERIODNO, ColumnName, ColumnDataType, OldValue, NewValue) VALUES \n(@PayrollId,@EmpNumber,'Web API Update ' + @EmpNumber + ' " + item.Desc + " from ' + CAST(@C_" + item.DBFieldName + " AS NVARCHAR) + ' to ' + CAST(@" + item.DBFieldName + " AS NVARCHAR) + ''''\n,GETDATE(), @UserId,@PeriodNo,NULL,NULL,NULL,NULL) \nEND \n";
				}
			}
		}
		num = 1;
		foreach (EmployeeDBMap item2 in extDBFieldList)
		{
			if (item2.SchemaField != "" && item2.SchemaField != "EmpNumber")
			{
				text = text + "@C_" + item2.DBFieldName + " " + item2.DataType + ",";
				text2 = ((!item2.StringField) ? (text2 + "@C_" + item2.DBFieldName + " = [EX].[" + item2.DBFieldName + "] ,") : (text2 + "@C_" + item2.DBFieldName + " = RTRIM([EX].[" + item2.DBFieldName + "]) ,"));
				if (num == 3)
				{
					text += "\n";
					text2 += "\n";
					num = 0;
				}
				num++;
				text3 = text3 + " IF @C_" + item2.DBFieldName + " <> @" + item2.DBFieldName + " AND @" + item2.DBFieldName + " IS NOT NULL \n BEGIN \nINSERT INTO EMPOTHERHISTORY (PRLID, EMPNUMBER, EVENTDESCR, EVENTDATE, USERID, PERIODNO, ColumnName, ColumnDataType, OldValue, NewValue) VALUES \n(@PayrollId,@EmpNumber,'Web API Update ' + @EmpNumber + ' " + item2.Desc + " from ' + CAST(@C_" + item2.DBFieldName + " AS NVARCHAR) + ' to ' + CAST(@" + item2.DBFieldName + " AS NVARCHAR) + ''''\n,GETDATE(), @UserId,@PeriodNo,NULL,NULL,NULL,NULL) \nEND \n";
			}
		}
		text2 = text2.Remove(text2.LastIndexOf(","), 1);
		text2 += " FROM EMPLOYEES E\r\n                INNER JOIN EMPLOYEESEXT EX\r\n                ON E.PAYROLLID = EX.PAYROLLID AND E.EMPNUMBER = EX.EMPNUMBER\r\n                WHERE E.PAYROLLID = @PayrollId AND EX.EMPNUMBER = @EmpNumber ";
		text2 += "\n SELECT @PeriodNo = CURRPERIOD,@YearNo = CURRYEARNO,@RunNo = RUNNO FROM PAYROLLS WHERE PayrollId = @PayrollId \n";
		string text4 = "IF EXISTS (SELECT EMPID FROM EMPLOYEES WHERE EMPNUMBER = @EMPNUMBER AND PAYROLLID = @PayrollId)";
		string text5 = "UPDATE EMPLOYEES SET ";
		string text6 = "UPDATE EMPLOYEESEXT SET ";
		string text7 = "INSERT INTO EMPLOYEES (";
		string text8 = "INSERT INTO EMPLOYEESEXT (";
		string text9 = "PAYROLLID,EMPNUMBER,";
		string text10 = "@PayrollId,@EMPNUMBER,";
		string text11 = "PAYROLLID,EMPNUMBER,";
		string text12 = "@PayrollId,@EMPNUMBER,";
		num = 1;
		int num2 = 1;
		foreach (EmployeeDBMap item3 in dBFieldList)
		{
			text9 = text9 + "[" + item3.DBFieldName + "],";
			if (item3.FieldNullable)
			{
				text10 = text10 + "@" + item3.DBFieldName + ",";
			}
			else
			{
				text10 = ((!item3.StringField) ? (text10 + "ISNULL(@" + item3.DBFieldName + ",'" + item3.FieldDefault + "'),") : (text10 + "SUBSTRING(ISNULL(@" + item3.DBFieldName + ",''),1," + item3.FieldLength + "),"));
			}
			if (num == 3)
			{
				text9 += "\n";
				text10 += "\n";
				num = 0;
			}
			num++;
			if (item3.SchemaField != "")
			{
				text5 = text5 + "[" + item3.DBFieldName + "]";
				text5 = ((!(item3.DBFieldName == "ISREADY")) ? (text5 + (item3.StringField ? (" = SUBSTRING(ISNULL(@" + item3.DBFieldName + "," + item3.DBFieldName + "),1," + item3.FieldLength + "),") : (" = ISNULL(@" + item3.DBFieldName + "," + item3.DBFieldName + "),"))) : (text5 + "[ISREADY] = 0,"));
				if (num2 == 3)
				{
					text5 += "\n";
					num2 = 0;
				}
				num2++;
			}
			list.Add("@" + item3.DBFieldName);
			if (item3.SchemaField != "")
			{
				list.Add(employee.GetType().GetProperty(item3.SchemaField).GetValue(employee));
			}
			else
			{
				list.Add(item3.FieldDefault);
			}
		}
		num = 1;
		num2 = 1;
		foreach (EmployeeDBMap item4 in extDBFieldList)
		{
			text11 = text11 + "[" + item4.DBFieldName + "],";
			if (item4.FieldNullable)
			{
				text12 = text12 + "@" + item4.DBFieldName + ",";
			}
			else
			{
				text12 = ((!item4.StringField) ? (text12 + "ISNULL(@" + item4.DBFieldName + ",'" + item4.FieldDefault + "'),") : (text12 + "SUBSTRING(ISNULL(@" + item4.DBFieldName + ",''),1," + item4.FieldLength + "),"));
			}
			if (num == 3)
			{
				text11 += "\n";
				text12 += "\n";
				num = 0;
			}
			num++;
			if (item4.SchemaField != "" && item4.DBFieldName != "EDSHID")
			{
				text6 = text6 + "[" + item4.DBFieldName + "]";
				text6 += (item4.StringField ? (" = SUBSTRING(ISNULL(@" + item4.DBFieldName + "," + item4.DBFieldName + "),1," + item4.FieldLength + "),") : (" = ISNULL(@" + item4.DBFieldName + "," + item4.DBFieldName + "),"));
				if (num2 == 3)
				{
					text6 += "\n";
					num2 = 0;
				}
				num2++;
			}
			list.Add("@" + item4.DBFieldName);
			if (item4.SchemaField != "")
			{
				list.Add(employee.GetType().GetProperty(item4.SchemaField).GetValue(employee));
			}
			else
			{
				list.Add(item4.FieldDefault);
			}
		}
		text = text.Remove(text.LastIndexOf(","), 1);
		text5 = text5.Remove(text5.LastIndexOf(","), 1);
		text9 = text9.Remove(text9.LastIndexOf(","), 1);
		text10 = text10.Remove(text10.LastIndexOf(","), 1);
		text6 = text6.Remove(text6.LastIndexOf(","), 1);
		text11 = text11.Remove(text11.LastIndexOf(","), 1);
		text12 = text12.Remove(text12.LastIndexOf(","), 1);
		string text13 = " INSERT INTO EMPED ([PRLID], [EMPNUMBER], [EDSNUMBER], [EDSCODE], [PERIODNO], [RUNNO], [YEARNO], [THEMONEY], [OVERWRITE], [EDSHID], [MONEYTAXABLE])\n SELECT @PayrollId [PRLID],@EmpNumber [EMPNUMBER],[EDSNUMBER],[EDSCODE],@PeriodNo [PERIODNO],@RunNo [RUNNO],@YearNo [YEARNO],0 [THEMONEY],0 [OVERWRITE],@EDSHID [EDSHID],0 [MONEYTAXABLE] \n  FROM [EDSETS] WHERE EDSHID = @EDSHID ORDER BY [ISDEDUCTION], [EDSNUMBER] \n INSERT INTO [EMPEDSETT] ([PRLID], [EMPNUMBER], [EDSNUMBER], [EDSCODE], [EDSHID], [USEIT], [OVERRITE]) \nSELECT @PayrollId [PRLID],@EmpNumber [EMPNUMBER],[EDSNUMBER], [EDSCODE],[EDSETS].[EDSHID],\nCASE WHEN EDSETS.EDSCODE IN ('NTM','OT1','OT2','OT3','OT4','OT5','UIF','TAX') THEN 1 ELSE 0 END [USEIT], 0 [OVERRITE] \nFROM [EDSETS] WHERE EDSHID = @EDSHID ORDER BY [ISDEDUCTION], [EDSNUMBER] \n";
		text5 += " WHERE EMPNUMBER = @EMPNUMBER AND PAYROLLID = @PayrollId ";
		text7 = text7 + text9 + ") VALUES (" + text10 + ") SET @EmpId = SCOPE_IDENTITY()";
		text6 += " WHERE EMPNUMBER = @EMPNUMBER AND PAYROLLID = @PayrollId \n\r SELECT @EmpId = EMPID FROM EMPLOYEES WHERE EMPNUMBER = @EMPNUMBER AND PAYROLLID = @PayrollId \nSELECT 'Updated:' + CAST(@EmpId AS VARCHAR) AS [Result] FROM EMPLOYEES WHERE EMPNUMBER = @EMPNUMBER AND PAYROLLID = @PayrollId";
		text8 = text8 + text11 + ") VALUES (" + text12 + ")  \n\r SELECT 'Inserted:' + CAST(@EmpId AS VARCHAR) AS [Result]";
		string text14 = text + "SET NOCOUNT ON \n\r BEGIN TRANSACTION [IE] \n\r BEGIN TRY \n\r";
		text14 += text2;
		text14 = text14 + text4 + "\n\r BEGIN \n\r" + text3 + "\n\r" + text5 + "\n\r" + text6 + "\n\r END\n\r ELSE\n\r BEGIN\n\r " + text7 + "\n\r" + text8 + "\n\r" + text13 + "\n\r END \n\r";
		text14 += "COMMIT TRANSACTION [IE] \n\r SET NOCOUNT OFF \n\r END TRY \n\r";
		text14 += "BEGIN CATCH \r\n                                ROLLBACK TRANSACTION [IE] \r\n                                SET NOCOUNT OFF \r\n                                DECLARE @Message varchar(MAX) = ERROR_MESSAGE(),\r\n                                    @Severity int = ERROR_SEVERITY(),\r\n                                    @State smallint = ERROR_STATE()\r\n                                RAISERROR(@Message, @Severity, @State)\r\n                        END CATCH";
		DataTable table = DatabaseAdapter.GetTable(text14, list.ToArray(), shortNameFromClaim);
		if (table.Rows.Count > 0)
		{
			postResult.Reference = table.Rows[0]["Result"].ToString();
		}
		return postResult;
	}

	[Route("api/Payroll/TerminateEmployee")]
	[HttpPost]
	public PostResult TerminateEmployee(EmployeeTermination employeeTerminationDTO)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		EmployeeTermination employeeTermination = Infrastructure.HtmlEncodeClass(employeeTerminationDTO);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Payroll", "CreateEmployee");
		Infrastructure.CheckLockedPayroll(payrollIdFromClaim, shortNameFromClaim);
		PostResult postResult = new PostResult();
		postResult.Reference = "";
		postResult.creationErrors = new List<InsertErrors>();
		object[] parms = new object[12]
		{
			"@UserId", valueFromClaim, "@PayrollId", payrollIdFromClaim, "@EmpNumber", employeeTermination.EmployeeNumber, "@TerminationDate", employeeTermination.TerminationDate, "@TerminationCode", employeeTermination.TerminationCode,
			"@TerminationNote", employeeTermination.TerminationNote
		};
		string sql = "DECLARE \r\n                            @EmpId INT,\r\n                            @TaxYearEndDate DATETIME,\r\n                            @TaxYearStart DATETIME,\r\n                            @PeriodStartDate DATETIME,\r\n                            @PeriodEndDate DATETIME,\r\n                            @YearNumber SMALLINT,\r\n                            @EmpStartDate DATETIME\r\n\r\n                            DECLARE @ErrTbl TABLE (RowNumber INT, RowError NVARCHAR(100))\r\n\r\n                            SELECT @EmpId = EMPID, @EmpStartDate = STARTDATE FROM EMPLOYEES WHERE EMPNUMBER = @EmpNumber AND PAYROLLID = @PayrollId\r\n                            SELECT @TaxYearEndDate = P.TAXYEARENDDATE,@TaxYearStart = P.TAXYEARSTART,@YearNumber = P.CURRYEARNO ,@PeriodStartDate = PED.PSTARTDATE,@PeriodEndDate = PED.PENDDATE\r\n                            FROM PAYROLLS P\r\n                            INNER JOIN PERIODENDDATES PED ON PED.YEARNO = P.CURRYEARNO AND PED.PERIODNO = P.CURRPERIOD\r\n                            WHERE P.PAYROLLID = @PayrollId\r\n\r\n                            IF @TerminationCode NOT IN ( SELECT CODE [Code] FROM EMPSTATUSCODES \r\n                                                        WHERE REGION IN ('Default',(SELECT PRLSPEC FROM PAYROLLS WHERE PAYROLLID = @PayrollID)) AND [CODE] NOT IN ('00','01','17'))\r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Invalid Termination Code supplied')\r\n\t                            END\r\n                            IF @EmpId IS NULL \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Employee Not Found in PayrollID ' + CAST(@PayrollId as NVARCHAR))\r\n\t                            END\r\n                            IF @TerminationDate < @TaxYearStart\r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'The Termination Date can not be before tax year start date ' + CONVERT(NVARCHAR(10),@TaxYearStart,120))\r\n\t                            END\r\n                            IF @TerminationDate > @TaxYearEndDate \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'The Termination Date can not be greater than this tax year end date ' + CONVERT(NVARCHAR(10),@TaxYearEndDate,120) )\r\n\t                            END\r\n                            IF @TerminationDate < @EmpStartDate\r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Termination date cannot be before start date ' + CONVERT(NVARCHAR(10),@EmpStartDate,120))\r\n\t                            END\r\n\t\r\n                             IF (SELECT COUNT(*) FROM @ErrTbl WHERE RowError <> '') = 0 \r\n\t                            BEGIN\r\n\t\t\r\n\t\t                            BEGIN TRANSACTION [TE]\r\n\t\t                            BEGIN TRY\r\n\t\t\t                            UPDATE EMPLOYEES SET TOBETERMDATE = @TerminationDate, STATUSCODE = @TerminationCode,[BLOCKED]=0,TERMNOTE = @TerminationNote\r\n\t\t\t                            WHERE EMPID = @EmpId AND PAYROLLID = @PayrollId\r\n\r\n\t\t\t                            UPDATE EMPLOYEESEXT SET ETPTERMINATIONTYPE =  1,ETPPaymentDate = @PeriodEndDate\r\n                                        WHERE EMPNUMBER = @EmpNumber and PAYROLLID =  @PayrollId\r\n\r\n\t\t\t                            INSERT [LOG] \r\n\t\t\t                            ([LOGDATE], [LOGACTION], [LOGUSERID], [PAYROLLID]) \r\n\t\t\t                            VALUES \r\n\t\t\t                            (GETDATE(), 'Employee Number ' + @EmpNumber + ' Prepared for termination at the end of the pay period ',  @UserId , @PayrollId) \r\n\r\n\t\t\t                            INSERT INTO [dbo].[EMPTERMINATIONS]  \r\n\t\t\t                            (PAYROLLID, YEARNO, EDSHID, EMPNUMBER, IDNUMBER, PASSPORTNUMBER, TOBETERMDATE, TERMREASONCODE, TERMNOTE)\r\n\t\t\t                            SELECT @PayrollId PAYROLLID, @YearNumber , EDSHID, EMPNUMBER, IDNUM, PASSPORTNO,\r\n\t\t\t                            @TerminationDate TOBETERMDATE, @TerminationCode STATUSCODE, @TerminationNote TERMNOTE \r\n\t\t\t                            FROM EMPLOYEES \r\n\t\t\t                            WHERE EMPID = @EmpId AND PAYROLLID = @PayrollId\r\n\r\n\t\t\t                            SELECT @EmpId Reference\r\n\r\n\t\t\t                            COMMIT TRANSACTION [TE]\r\n\t\t                            END TRY\r\n\t\t                            BEGIN CATCH\r\n\t\t\t                            ROLLBACK TRANSACTION [TE]\r\n\t\t\t                            SET NOCOUNT OFF\r\n\t\t\t                            DECLARE @Message varchar(MAX) = ERROR_MESSAGE(),\r\n\t\t\t\t\t\t                            @Severity int = ERROR_SEVERITY(),\r\n\t\t\t\t\t\t                            @State smallint = ERROR_STATE()\r\n\t\r\n\t\t\t                            RAISERROR(@Message, @Severity, @State)\r\n\r\n\t\t\t\t\t\t\r\n\t\t                            END CATCH\r\n\r\n\t                            END\r\n                            ELSE\r\n\t                            BEGIN\r\n\t\t                            SELECT NULL Reference\r\n\t\t                            SELECT * FROM @ErrTbl WHERE RowError <> ''\r\n\t                            END";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql, parms, shortNameFromClaim);
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		postResult.Reference = dataRow["Reference"].ToString();
		if (dataSet.Tables.Count == 2)
		{
			postResult.creationErrors = Infrastructure.DataTableToList<InsertErrors>(dataSet.Tables[1]);
		}
		return postResult;
	}

	[Route("api/Payroll/ReinstateEmployee")]
	[HttpPost]
	public PostResult ReinstateEmployee(string EmployeeNumber)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Payroll", "CreateEmployee");
		Infrastructure.CheckLockedPayroll(payrollIdFromClaim, shortNameFromClaim);
		PostResult postResult = new PostResult();
		postResult.Reference = "";
		postResult.creationErrors = new List<InsertErrors>();
		object[] parms = new object[6] { "@UserId", valueFromClaim, "@PayrollId", payrollIdFromClaim, "@EmpNumber", EmployeeNumber };
		string sql = "DECLARE @EmpId INT\r\n\r\n                            DECLARE @ErrTbl TABLE (RowNumber INT, RowError NVARCHAR(100))\r\n\r\n                            SELECT @EmpId = EMPID FROM EMPLOYEES WHERE EMPNUMBER = @EmpNumber AND PAYROLLID = @PayrollId\r\n\r\n                            IF @EmpId IS NULL \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Employee Not Found in PayrollID ' + CAST(@PayrollId as NVARCHAR))\r\n\t                            END\r\n\r\n\t\t\r\n                             IF (SELECT COUNT(*) FROM @ErrTbl WHERE RowError <> '') = 0 \r\n\t                            BEGIN\r\n\t\t\r\n\t\t                            BEGIN TRANSACTION [TE]\r\n\t\t                            BEGIN TRY\r\n\r\n\t\t\t                            UPDATE [EMPLOYEES] SET [TOBETERMDATE]=null, [TERMDATE]=null, [STATUSCODE]='01', [TERMNOTE]='' \r\n\t\t\t                            WHERE EMPID = @EmpId AND PAYROLLID = @PayrollId\r\n\r\n                                        UPDATE EMPLOYEESEXT SET ETPTERMINATIONTYPE = -1 \r\n                                        WHERE EMPNUMBER = @EmpNumber and PAYROLLID =  @PayrollId \r\n          \r\n\t\t\t                            INSERT [LOG] \r\n\t\t\t                            ([LOGDATE], [LOGACTION], [LOGUSERID], [PAYROLLID]) \r\n\t\t\t                            VALUES \r\n\t\t\t                            (GETDATE(), 'Employee Number ' + @EmpNumber + ' unterminated ',  @UserId , @PayrollId) \r\n\r\n\t\t\t                            SELECT @EmpId Reference\r\n\r\n\t\t\t                            COMMIT TRANSACTION [TE]\r\n\t\t                            END TRY\r\n\t\t                            BEGIN CATCH\r\n\t\t\t                            ROLLBACK TRANSACTION [TE]\r\n\t\t\t                            SET NOCOUNT OFF\r\n\t\t\t                            DECLARE @Message varchar(MAX) = ERROR_MESSAGE(),\r\n\t\t\t\t\t\t                            @Severity int = ERROR_SEVERITY(),\r\n\t\t\t\t\t\t                            @State smallint = ERROR_STATE()\r\n\t\r\n\t\t\t                            RAISERROR(@Message, @Severity, @State)\r\n\r\n\t\t\t\t\t\t\r\n\t\t                            END CATCH\r\n\r\n\t                            END\r\n                            ELSE\r\n\t                            BEGIN\r\n\t\t                            SELECT NULL Reference\r\n\t\t                            SELECT * FROM @ErrTbl WHERE RowError <> ''\r\n\t                            END";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql, parms, shortNameFromClaim);
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		postResult.Reference = dataRow["Reference"].ToString();
		if (dataSet.Tables.Count == 2)
		{
			postResult.creationErrors = Infrastructure.DataTableToList<InsertErrors>(dataSet.Tables[1]);
		}
		return postResult;
	}

	[Route("api/Payroll/SaveCCBatch")]
	[HttpPost]
	public PostResult SaveCCBatch([FromBody] CCBatch ccBatchDTO)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string payrollIdFromClaim = Infrastructure.GetPayrollIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		CCBatch cCBatch = Infrastructure.HtmlEncodeClass(ccBatchDTO);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Payroll", "SaveCCBatch");
		Infrastructure.CheckLockedPayroll(payrollIdFromClaim, shortNameFromClaim);
		PostResult postResult = new PostResult();
		postResult.Reference = "";
		postResult.creationErrors = new List<InsertErrors>();
		string tableName = "WACLOCKCARDS";
		string createScript = "CREATE TABLE ### ( \r\n                           \t[RowNumber] [int] IDENTITY(1,1) NOT NULL,\r\n                            [EMPNUMBER] [nvarchar](15) NOT NULL,\r\n                            [LEDGERCODE] [nvarchar](10) NULL,\r\n                            [CONTRNUMBER] [nvarchar](10) NULL,\r\n                            [ACTNUMBER] [nvarchar](10)  NULL,\r\n                            [DIVCODE] [nvarchar](10) NULL,\r\n                            [PLANTCODE] [nvarchar](10) NULL,\r\n                            [WEEKNO] [int] NOT NULL,\r\n                            [DAYNO] [int] NOT NULL,\r\n                            [USERATE] [nvarchar](3) NOT NULL,\r\n                            [NT] [decimal](18, 2) NOT NULL,\r\n                            [OT1] [decimal](18, 2) NOT NULL,\r\n                            [OT2] [decimal](18, 2) NOT NULL,\r\n                            [OT3] [decimal](18, 2) NOT NULL,\r\n                            [OT4] [decimal](18, 2) NOT NULL,\r\n                            [OT5] [decimal](18, 2) NOT NULL,\r\n                            [SHIFTS] [decimal](18, 2) NULL,                            \r\n                            [STAMPS] [decimal](18, 2) NULL,\r\n                            [GANGCODE] nvarchar(50) NULL,\r\n                            [JOBTITLECODE] INT NULL,\r\n                            [ABSENTDAYS] INT NULL,\r\n                            [SICKDAYS] INT NULL,\r\n                            [LEAVEDAYS] INT NULL\r\n                        )";
		tableName = Infrastructure.CreateTempTable(tableName, shortNameFromClaim, valueFromClaim, createScript);
		List<CCBatchLine> ccBatchLines = cCBatch.ccBatchLines;
		string sql = "INSERT INTO " + tableName + " \r\n                            ([EMPNUMBER],[LEDGERCODE],[CONTRNUMBER],[ACTNUMBER],[DIVCODE],[PLANTCODE],[WEEKNO],[DAYNO],[USERATE],[NT],[OT1],[OT2],[OT3],[OT4],[OT5],[SHIFTS],[STAMPS])\t\r\n                            VALUES  \r\n                            (@EMPNUMBER,@LEDGERCODE,@CONTRNUMBER,@ACTNUMBER,@DIVCODE,@PLANTCODE,@WEEKNO,@DAYNO,@USERATE,@NT,@OT1,@OT2,@OT3,@OT4,@OT5,@SHIFTS,@STAMPS)";
		foreach (CCBatchLine item in ccBatchLines)
		{
			object[] parms = new object[34]
			{
				"@EMPNUMBER", item.EmpNumber, "@LEDGERCODE", item.LedgerCode, "@CONTRNUMBER", item.ContractCode, "@ACTNUMBER", item.ActivityCode, "@DIVCODE", item.DivisionCode,
				"@PLANTCODE", item.PlantCode, "@WEEKNO", item.WeekNumber, "@DAYNO", item.DayNumber, "@USERATE", item.UseRate, "@NT", item.NT,
				"@OT1", item.OT1, "@OT2", item.OT2, "@OT3", item.OT3, "@OT4", item.OT4, "@OT5", item.OT5,
				"@SHIFTS", item.Shifts, "@STAMPS", item.Stamps
			};
			int num = DatabaseAdapter.ExecuteNonQuery(sql, parms, "TEMP");
		}
		object[] parms2 = new object[8] { "@PAYROLLID", payrollIdFromClaim, "@UserId", valueFromClaim, "@SiteRef", cCBatch.SiteReference, "@BatchRef", cCBatch.BatchReference };
		string sql2 = "DECLARE\r\n                                @ContrBonus BIT,\r\n                                @WorkDoneRates BIT,\r\n                                @PRLSpec NVARCHAR(20),\r\n                                @TmpWeekNo INT = 0,\r\n                                @TmpHeaderId INT = 0,\r\n                                @RetRefs NVARCHAR(50) = '',\r\n                                @CurrentPeriod SMALLINT = 0,\r\n                                @CurrentYear SMALLINT = 0,\r\n                                @UseStamps BIT = 0,\r\n                                @UseShifts BIT = 0,\r\n                                @IsUAE BIT = 0\r\n\r\n                                DECLARE @ErrTbl TABLE (RowNumber INT, RowError NVARCHAR(100))\r\n\r\n                                INSERT INTO @ErrTbl (RowNumber,RowError)\r\n                                SELECT WCC.[RowNumber],\r\n                                CASE \r\n                                WHEN ISNULL(EM.[EMPNUMBER],'') = '' THEN 'Invalid Employee' \r\n                                WHEN WCC.[WEEKNO] NOT BETWEEN 0 AND 55 THEN 'Invalid Week Number'\r\n                                ELSE \r\n                                CASE RTRIM(ISNULL(LC.LedgerAlloc,'')) \r\n\t\t                                WHEN 'Contracts' THEN \r\n\t\t\t                                CASE \r\n\t\t\t\t                                WHEN ISNULL(C.ContrNumber,'') = '' THEN 'Invalid Contract'  \r\n\t\t\t\t                                WHEN ISNULL(A.ActNumber,'') = '' THEN 'Invalid Activity'\r\n\t\t\t\t                                WHEN ISNULL(WCC.[DIVCODE],'') <> '' THEN 'Division should be blank'\r\n\t\t\t\t                                WHEN ISNULL(WCC.[PLANTCODE],'') <> '' THEN 'PlantNumber should be blank'\r\n\t\t\t\t                                ELSE '' \r\n\t\t\t                                END \r\n\t\t                                WHEN 'Overheads' THEN \r\n\t\t\t                                CASE \r\n\t\t\t\t                                WHEN ISNULL(D.DIVCODE,'') = '' THEN 'Invalid Division' \r\n\t\t\t\t                                WHEN ISNULL(WCC.[CONTRNUMBER],'') <> '' THEN 'Contract should be blank'  \r\n\t\t\t\t                                WHEN ISNULL(WCC.[ACTNUMBER],'') <> '' THEN 'Activity should be blank'\r\n\t\t\t\t                                WHEN ISNULL(WCC.[PLANTCODE],'') <> '' THEN 'PlantNumber should be blank'\r\n\t\t\t\t                                ELSE '' \r\n\t\t\t                                END\r\n\t\t                                WHEN 'Plant' THEN \r\n\t\t\t                                CASE \r\n\t\t\t\t                                WHEN ISNULL(PL.PeNumber,'') = '' THEN 'Invalid PlantNumber' \r\n\t\t\t\t                                WHEN ISNULL(WCC.[CONTRNUMBER],'') <> '' THEN 'Contract should be blank'  \r\n\t\t\t\t                                WHEN ISNULL(WCC.[ACTNUMBER],'') <> '' THEN 'Activity should be blank'\r\n\t\t\t\t                                ELSE '' \r\n\t\t\t                                END\r\n\t\t                                WHEN 'Balance Sheet' THEN\r\n\t\t\t                                'Invalid Ledgercode'\r\n\t\t                                WHEN '' THEN \r\n\t\t\t                                'Invalid Ledgercode'\r\n\t\t                                ELSE  \r\n\t\t\t                                ''\r\n\t\t                                END\r\n\t                                END [ErrorText]\r\n                                FROM [BSBS_TEMP].[dbo].[" + tableName + "] WCC\r\n                                LEFT JOIN PAYROLLS PR ON PR.PAYROLLID = @PAYROLLID\r\n                                LEFT JOIN EMPLOYEES EM ON EM.EMPNUMBER = WCC.EMPNUMBER AND EM.PAYROLLID = @PAYROLLID\r\n                                LEFT JOIN LEDGERCODES LC ON WCC.LedgerCode = LC.LedgerCode AND LC.LedgerSummary = 0 AND LC.LedgerControl = 0 AND LC.LedgerStatus = 0 \r\n                                LEFT JOIN CONTRACTS C ON C.[CONTRNUMBER] = WCC.[CONTRNUMBER] \r\n                                LEFT JOIN PROJECTS P ON P.BORGID = PR.BORGID AND C.PROJID = P.PROJID\r\n                                LEFT JOIN ACTIVITIES A ON A.ActNumber = WCC.[ACTNUMBER]\r\n                                LEFT JOIN DIVISIONS D ON D.DIVCODE = WCC.[DIVCODE] AND D.BorgID = PR.BORGID\r\n                                LEFT JOIN PLANTANDEQ PL ON PL.PeNumber = WCC.[PLANTCODE] AND PL.BorgID = PR.BORGID\r\n\r\n                                IF (SELECT COUNT(*) FROM @ErrTbl WHERE RowError <> '') = 0 \r\n\t                                BEGIN\r\n\t\t\r\n\t\t                                SELECT \r\n\t\t                                @ContrBonus = CASE WHEN CONTRBONBASICAMOUNT = 0 THEN 0 ELSE 1 END, \r\n\t\t                                @WorkDoneRates = CASE WHEN USEWORKDONERATES = 0 THEN 0 ELSE 1 END,\r\n\t\t                                @PRLSpec = UPPER(PRLSPEC),\r\n\t\t                                @CurrentPeriod = [CURRPERIOD],\r\n\t\t                                @CurrentYear = [CURRYEARNO],\r\n\t\t                                @UseStamps  = CASE WHEN UPPER(PRLSPEC) IN ('SOUTH AFRICA','BOTSWANA','LESOTHO','MOZAMBIQUE','SWAZILAND','ZIMBABWE','ZAMBIA','MAURITIUS','NAMIBIA') THEN 1 ELSE 0 END,\r\n\t\t                                @UseShifts = CASE WHEN UPPER(PRLSPEC) IN ('SOUTH AFRICA','BOTSWANA','LESOTHO','MOZAMBIQUE','SWAZILAND','ZIMBABWE','ZAMBIA','MAURITIUS','NAMIBIA') THEN 1 ELSE 0 END,\r\n\t\t                                @IsUAE = CASE WHEN UPPER(PRLSPEC) IN ('UAE','OMAN') THEN 1 ELSE 0 END\r\n\r\n\t\t                                FROM PAYROLLS WHERE PAYROLLID = @PAYROLLID\r\n\t\t\r\n\t\t                                BEGIN TRANSACTION [CCI]\r\n\t\t\t                                BEGIN TRY\r\n\t\t\t\t\r\n\t\t\t\t                                DECLARE WEEKNO_CUR CURSOR FOR \r\n\t\t\t\t                                SELECT DISTINCT WEEKNO FROM [BSBS_TEMP].[dbo].[" + tableName + "]\r\n\r\n\t\t\t\t                                OPEN WEEKNO_CUR \r\n\t\t\t\t                                FETCH NEXT FROM WEEKNO_CUR INTO @TmpWeekNo\r\n\r\n\t\t\t\t                                WHILE @@FETCH_STATUS = 0 \r\n\t\t\t\t\t                                BEGIN\r\n\t\t\t\t\t\t                                INSERT INTO CCBATCHHEADER \r\n\t\t\t\t\t\t                                (SiteRef, BatchRef, PAYROLLID, WEEKNO, PERIODNO, RUNNO, YEARNO, totStamps, totShifts, useStamps, useShifts,totRecords, totEmployees, totNO, totO1, totO2, totO3, totO4, totO5, BATCHOWNER)\r\n\t\t\t\t\t\t                                VALUES \r\n\t\t\t\t\t\t                                (@SiteRef,@BatchRef,@PAYROLLID,@TmpWeekNo,@CurrentPeriod,1,@CurrentYear,0,0,@UseStamps,@UseShifts, 0, 0, 0, 0, 0, 0, 0, 0,@UserId)\r\n\r\n\t\t\t\t\t\t                                SELECT @TmpHeaderId = SCOPE_IDENTITY(),@RetRefs = @RetRefs + CAST(SCOPE_IDENTITY() AS NVARCHAR)\r\n\r\n\t\t\t\t\t\t                                INSERT INTO CCBATCHDETAIL\r\n                                                        (HEADERID,EMPNUMBER,DAYNO,NT,OT1,OT2,OT3,OT4,OT5,LEDGERCODE,COSTALLOCATION,ACTNUMBER,\r\n\t\t\t\t\t\t                                SHIFTS,STAMPS,GANGCODE,JOBTITLECODE,ABSENTDAYS,SICKDAYS,LEAVEDAYS,USERATE,RATEUSED,RecDate)\r\n\t\t\t\t\t\t                                SELECT \r\n\t\t\t\t\t\t                                @TmpHeaderId ,WCC.[EMPNUMBER],WCC.[DAYNO],WCC.[NT],WCC.[OT1],WCC.[OT2],WCC.[OT3],WCC.[OT4],WCC.[OT5],\r\n\t\t\t\t\t\t                                WCC.[LEDGERCODE],\r\n\t\t\t\t\t\t                                CASE RTRIM(ISNULL(LC.LedgerAlloc,'')) \r\n\t\t\t\t\t\t                                WHEN 'Contracts' THEN WCC.[CONTRNUMBER] \r\n\t\t\t\t\t\t                                WHEN 'Overheads' THEN CAST(D.[DivID] AS NVARCHAR) \r\n\t\t\t\t\t\t                                WHEN 'Plant' THEN WCC.[PLANTCODE]\r\n\t\t\t\t\t\t                                ELSE ''\r\n\t\t\t\t\t\t                                END,\r\n\t\t\t\t\t\t                                CASE WHEN RTRIM(ISNULL(LC.LedgerAlloc,'')) = 'Contracts' THEN WCC.[ACTNUMBER] ELSE '' END,\r\n\t\t\t\t\t\t                                CASE WHEN @UseShifts = 1 THEN WCC.[SHIFTS] ELSE 0 END,CASE WHEN @UseStamps = 1 THEN WCC.[STAMPS] ELSE 0 END,\r\n\t\t\t\t\t\t                                CASE WHEN @ContrBonus = 1 THEN WCC.[GANGCODE] ELSE '' END, CASE WHEN @ContrBonus = 1 THEN WCC.[JOBTITLECODE] ELSE 0 END,\r\n\t\t\t\t\t\t                                CASE WHEN @IsUAE = 1 THEN WCC.[ABSENTDAYS] ELSE 0 END,CASE WHEN @IsUAE = 1 THEN WCC.[SICKDAYS] ELSE 0 END,CASE WHEN @IsUAE = 1 THEN WCC.[LEAVEDAYS] ELSE 0 END,\r\n\t\t\t\t\t\t                                CASE WHEN @WorkDoneRates = 0 OR WCC.NT != 0 THEN WCC.USERATE ELSE 0 END,\r\n\t\t\t\t\t\t                                CASE WHEN @WorkDoneRates = 1 AND WCC.NT = 0 AND (WCC.OT4 <> 0 OR WCC.OT5 <> 0) THEN WCC.USERATE ELSE 0 END\r\n\t\t\t\t\t\t                                ,GETDATE()\r\n\t\t\t\t\t\t                                FROM [BSBS_TEMP].[dbo].[" + tableName + "] WCC\r\n\t\t\t\t\t\t                                LEFT JOIN PAYROLLS PR ON PR.PAYROLLID = @PAYROLLID\r\n\t\t\t\t\t\t                                LEFT JOIN LEDGERCODES LC ON WCC.LedgerCode = LC.LedgerCode AND LC.LedgerSummary = 0 AND LC.LedgerControl = 0 AND LC.LedgerStatus = 0\r\n\t\t\t\t\t\t                                LEFT JOIN DIVISIONS D ON D.DIVCODE = WCC.[DIVCODE] AND D.BorgID = PR.BORGID\r\n\t\t\t\t\t\t                                WHERE WEEKNO = @TmpWeekNo \r\n\r\n\t\t\t\t\t\t                                FETCH NEXT FROM WEEKNO_CUR INTO @TmpWeekNo\r\n\r\n\t\t\t\t\t                                END\r\n\r\n\t\t\t\t\t                                CLOSE WEEKNO_CUR\r\n\t\t\t\t\t                                DEALLOCATE WEEKNO_CUR\r\n\t\t\t\t\r\n\t\t\t\t                                COMMIT TRANSACTION [CCI]\r\n\t\t\t\t\r\n\t\t\t\t                                SELECT @RetRefs [Reference]\r\n\t\t\t\t\r\n\r\n\t\t\t                                END TRY\r\n\t\t\t                                BEGIN CATCH\r\n\t\t\t\t                                ROLLBACK TRANSACTION [CCI]\r\n\t\t\t\t                                SET NOCOUNT OFF\r\n\t\t\t\t                                DECLARE @Message varchar(MAX) = ERROR_MESSAGE(),\r\n\t\t\t\t\t\t\t                                @Severity int = ERROR_SEVERITY(),\r\n\t\t\t\t\t\t\t                                @State smallint = ERROR_STATE()\r\n\t\r\n\t\t\t\t                                RAISERROR(@Message, @Severity, @State)\r\n\t\t\t                                END CATCH\r\n\t                                END\r\n                                ELSE \r\n\t                                BEGIN\r\n\t\t                                SELECT NULL [Reference]\r\n\r\n\t\t                                SELECT [RowNumber],[RowError] FROM @ErrTbl WHERE RowError <> ''\r\n\t                                END    ";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql2, parms2, shortNameFromClaim);
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		postResult.Reference = dataRow["Reference"].ToString();
		if (dataSet.Tables.Count == 2)
		{
			postResult.creationErrors = Infrastructure.DataTableToList<InsertErrors>(dataSet.Tables[1]);
		}
		return postResult;
	}
}
