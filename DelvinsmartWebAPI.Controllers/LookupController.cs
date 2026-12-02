using System.Collections.Generic;
using System.Data;
using DelvinsmartWebAPI.Data;
using DelvinsmartWebAPI.Models.Lookup;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DelvinsmartWebAPI.Controllers;

[Authorize]
[ApiController]
[Produces("application/json", new string[] { })]
public class LookupController : ControllerBase
{
	[Route("api/Lookup/GetLedgerCodesLU")]
	[HttpGet]
	public List<LedgerCodeLU> GetLedgerCodesLU(string LedgerCode = "", string LedgerName = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		object[] parms = new object[6] { "@OrgId", orgIdFromClaim, "@LedgerCode", LedgerCode, "@LedgerName", LedgerName };
		string sql = " SELECT DISTINCT RTRIM(LC.[LedgerCode]) LedgerCode,RTRIM(LC.[LedgerName]) LedgerName ,RTRIM(LC.[LedgerAlloc]) [LedgerAlloc],RTRIM(LC.[LedgerCurrency]) [LedgerCurrency],\r\n                                LC.[LedgerSummary],LC.[LedgerControl],LC.[LedgerID],LC.[LedgerStatus],LC.[CONTROLTYPE] [ContractControl],\r\n                                ISNULL((SELECT TOP 1 RTRIM(CC.CONTROLNAME) FROM CONTROLCODES CC WHERE LC.LedgerCode BETWEEN CC.ControlFromGL AND CC.ControlToGL),'') ControlName\r\n                            FROM [LEDGERCODES] LC\r\n                            WHERE LC.[LedgerCode] LIKE '%' + ISNULL(NULLIF(@LedgerCode,''),LC.[LedgerCode]) + '%' AND\r\n\t\t\t\t\t\t\t\t[LedgerName] LIKE '%' + ISNULL(NULLIF(@LedgerName,''),[LedgerName]) + '%' \r\n\t\t\t\t\t\t\tORDER BY [LedgerCode] ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<LedgerCodeLU>(table);
	}

	[Route("api/Lookup/GetActivitiesLU")]
	[HttpGet]
	public List<ActivityLU> GetActivitiesLU(string ActivityCode = "", string ActivityName = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		object[] parms = new object[6] { "@OrgId", orgIdFromClaim, "@ActivityCode", ActivityCode, "@ActivityName", ActivityName };
		string sql = "SELECT RTRIM([ActNumber]) [ActivityCode],RTRIM([ActName]) [ActivityName],[ActID] [ActivityId],[ACTSTATUS] [ActivityStatus]\r\n                              FROM [ACTIVITIES]\r\n                              WHERE [ActNumber]  LIKE '%' + ISNULL(NULLIF(@ActivityCode,''),[ActNumber]) + '%' AND\r\n\t\t\t\t\t\t\t\t                [ActName] LIKE '%' + ISNULL(NULLIF(@ActivityName,''),[ActName]) + '%' \r\n                             \r\n\t\t\t\t\t\t\tORDER BY [ActNumber]  ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<ActivityLU>(table);
	}

	[Route("api/Lookup/GetContractLU")]
	[HttpGet]
	public List<ContractLU> GetContractLU(string ContractCode = "", string ContractName = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		object[] parms = new object[6] { "@ContractCode", ContractCode, "@ContractName", ContractName, "@OrgId", orgIdFromClaim };
		string sql = "SELECT  C.[CONTRNUMBER] [ContractCode],RTRIM(C.[CONTRNAME]) [ContractName] ,C.[CONTRID] [ContractId],\r\n                                P.ProjNumber [ProjectCode],RTRIM(P.ProjName) [ProjectName]      \r\n                                FROM [CONTRACTS] C \r\n                                INNER JOIN [PROJECTS] P ON P.PROJID = C.PROJID\r\n                                WHERE P.BORGID = @OrgId \r\n                                AND C.[CONTRNUMBER]  LIKE '%' + ISNULL(NULLIF(@ContractCode,''),C.[CONTRNUMBER]) + '%' AND\r\n\t\t\t\t\t\t\t\tC.[CONTRNAME] LIKE '%' + ISNULL(NULLIF(@ContractName,''),C.[CONTRNAME]) + '%'\r\n                                ORDER BY C.[CONTRNUMBER]  ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<ContractLU>(table);
	}

	[Route("api/Lookup/GetProjectLU")]
	[HttpGet]
	public List<ProjectLU> GetProjectLU(string ProjectCode = "", string ProjectName = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		object[] parms = new object[8] { "@ProjectCode", ProjectCode, "@ProjectName", ProjectName, "@OrgId", orgIdFromClaim, "@UserId", valueFromClaim };
		string sql = "SELECT RTRIM(P.[ProjNumber]) [ProjectCode],RTRIM(P.[ProjName]) [ProjectName],P.[PROJID] [ProjectId], P.[BORGID] [BorgId] FROM [PROJECTS] P \r\n                                LEFT OUTER JOIN USERSINBORG ON USERSINBORG.BORGID = P.BORGID\r\n                                WHERE P.BORGID = @OrgId \r\n                                AND P.[ProjNumber] LIKE '%' + ISNULL(NULLIF(@ProjectCode,''),P.[ProjNumber]) + '%' AND\r\n\t\t\t\t\t\t\t\tP.[ProjName] LIKE '%' + ISNULL(NULLIF(@ProjectName,''),P.[ProjName]) + '%'\r\n                                AND USERSINBORG.USERID = @UserId\r\n\t\t\t\t\t\t\t    ORDER BY P.[ProjNumber] ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<ProjectLU>(table);
	}

	[Route("api/Lookup/GetDivisionsLU")]
	[HttpGet]
	public List<DivisionLU> GetDivisionsLU(string DivisionCode = "", string DivisionName = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		object[] parms = new object[8] { "@DivisionCode", DivisionCode, "@DivisionName", DivisionName, "@OrgId", orgIdFromClaim, "@UserId", valueFromClaim };
		string sql = "SELECT RTRIM([DIVCODE]) [DivisionCode],RTRIM([DivName]) [DivisionName] ,[DivID] [DivisionId],[IsWorkshop]\r\n\t                        ,[ISSTOCKHIREDIV] [IsStockHireDiv],[DIVSTATUS] [DivStatus]\r\n\t                        FROM [DIVISIONS] \r\n                            INNER JOIN USERSINBORG ON DIVISIONS.BorgID = USERSINBORG.BorgID\r\n                            WHERE DIVISIONS.BORGID = @OrgId \r\n\t                        AND [DIVCODE]  LIKE '%' + ISNULL(NULLIF(@DivisionCode,''),[DIVCODE]) + '%' AND\r\n\t                        [DivName] LIKE '%' + ISNULL(NULLIF(@DivisionName,''),[DivName]) + '%'\r\n                            AND USERSINBORG.USERID = @UserId\r\n\t                        ORDER BY DIVCODE";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<DivisionLU>(table);
	}

	[Route("api/Lookup/GetPlantItemsLU")]
	[HttpGet]
	public List<PlantItemLU> GetPlantItemsLU(string PlantCode = "", string PlantName = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		object[] parms = new object[8] { "@PlantCode", PlantCode, "@PlantName", PlantName, "@OrgId", orgIdFromClaim, "@UserId", valueFromClaim };
		string sql = "SELECT RTRIM(PL.PeNumber) [PlantCode], RTRIM(PL.PeName) [PlantName],\r\n                    RTRIM(PL.PeRegNo) [PlantRegNumber],PL.[PeStatus] PlantStatus,\r\n                    RTRIM(PC.CatNumber) [CategoryCode],RTRIM(PC.CatName) [CategoryName]\r\n                    FROM PLANTANDEQ PL\r\n                    INNER JOIN PLANTCATEGORIES PC ON PC.CatID = PL.CatID\r\n                    LEFT OUTER JOIN USERS ON PL.BorgID = USERS.HOMEORGID \r\n                    WHERE PL.BorgID = @OrgId \r\n                    AND PL.PeNumber  LIKE '%' + ISNULL(NULLIF(@PlantCode,''),PL.PeNumber) + '%' AND\r\n\t\t\t\t\tPL.PeName LIKE '%' + ISNULL(NULLIF(@PlantName,''),PL.PeName) + '%'\r\n                    AND USERS.USERID = @UserId\r\n\t\t\t\t\tORDER BY  PL.PeNumber  ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<PlantItemLU>(table);
	}

	[Route("api/Lookup/GetCreditorsLU")]
	[HttpGet]
	public List<CreditorLU> GetCreditorsLU(string CreditorCode = "", string CreditorName = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		object[] parms = new object[8] { "@CreditorCode", CreditorCode, "@CreditorName", CreditorName, "@OrgId", orgIdFromClaim, "@UserId", valueFromClaim };
		string sql = "DECLARE @PFF CHAR(10), @PFT CHAR(10)\r\n                                SELECT @PFF = RTRIM([DCSPREFIXFROM]),@PFT = RTRIM([DCSPREFIXTO]) FROM [BORGS] \r\n                                LEFT OUTER JOIN USERS on BORGS.BORGID = USERS.HOMEORGID\r\n                                WHERE [BORGS].[BORGID] = @OrgID AND USERS.USERID = @UserId \r\n\r\n                                SELECT RTRIM(CredNumber) [CreditorCode],RTRIM(CredName) [CreditorName],CredStatus [CreditorStatus] FROM CREDITORS \r\n                                WHERE CredNumber >= @PFF and CredNumber <= @PFT \r\n                                AND CredNumber  LIKE '%' + ISNULL(NULLIF(@CreditorCode,''),CredNumber) + '%' AND\r\n                                CredName LIKE '%' + ISNULL(NULLIF(@CreditorName,''),CredName) + '%'\r\n                                ORDER BY CredNumber ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<CreditorLU>(table);
	}

	[Route("api/Lookup/GetSubContractorsLU")]
	[HttpGet]
	public List<SubContractorLU> GetSubContractorsLU(string SubContractorCode = "", string SubContractorName = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		object[] parms = new object[8] { "@SubContractorCode", SubContractorCode, "@SubContractorName", SubContractorName, "@OrgId", orgIdFromClaim, "@UserId", valueFromClaim };
		string sql = "DECLARE @PFF CHAR(10), @PFT CHAR(10)\r\n                            SELECT @PFF = RTRIM([DCSPREFIXFROM]),@PFT = RTRIM([DCSPREFIXTO]) FROM [BORGS] \r\n                            LEFT OUTER JOIN USERS on BORGS.BORGID = USERS.HOMEORGID\r\n                            WHERE [BORGS].[BORGID] = @OrgID AND USERS.USERID = @UserId\r\n\r\n                            SELECT RTRIM(SubNumber) [SubContractorCode],RTRIM(SubName) [SubContractorName],SubStatus [SubContractorStatus] FROM SUBCONTRACTORS \r\n                            WHERE SubNumber >= @PFF and SubNumber <= @PFT \r\n                            AND SubNumber  LIKE '%' + ISNULL(NULLIF(@SubContractorCode,''),SubNumber) + '%' AND\r\n                            SubName LIKE '%' + ISNULL(NULLIF(@SubContractorName,''),SubName) + '%'\r\n                            ORDER BY SubNumber  ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<SubContractorLU>(table);
	}

	[Route("api/Lookup/GetDebtorsLU")]
	[HttpGet]
	public List<DebtorLU> GetDebtorsLU(string DebtorCode = "", string DebtorName = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		object[] parms = new object[8] { "@DebtorCode", DebtorCode, "@DebtorName", DebtorName, "@OrgId", orgIdFromClaim, "@UserId", valueFromClaim };
		string sql = "DECLARE @PFF CHAR(10), @PFT CHAR(10)\r\n                            SELECT @PFF = RTRIM([DCSPREFIXFROM]),@PFT = RTRIM([DCSPREFIXTO]) FROM [BORGS] \r\n                            LEFT OUTER JOIN USERS on BORGS.BORGID = USERS.HOMEORGID\r\n                            WHERE [BORGS].[BORGID] = @OrgID AND USERS.USERID = @UserId\r\n\r\n                            SELECT RTRIM(DebtNumber) [DebtorCode],RTRIM(DebtName) [DebtorName],DebtStatus [DebtorStatus] FROM DEBTORS \r\n                            WHERE DebtNumber >= @PFF and DebtNumber <= @PFT \r\n                            AND DebtNumber  LIKE '%' + ISNULL(NULLIF(@DebtorCode,''),DebtNumber) + '%' AND\r\n                            DebtName LIKE '%' + ISNULL(NULLIF(@DebtorName,''),DebtName) + '%'\r\n                            ORDER BY DebtNumber  ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<DebtorLU>(table);
	}

	[Route("api/Lookup/GetVatTypesLU")]
	[HttpGet]
	public List<VatTypesLU> GetVatTypesLU(string VatCode = "", string VatName = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		object[] parms = new object[8] { "@VatCode", VatCode, "@VatName", VatName, "@OrgId", orgIdFromClaim, "@UserId", valueFromClaim };
		string sql = "SELECT RTRIM([VATID]) [VatCode] ,RTRIM([VATNAME]) [VatName] ,[VATPERC] [VatPercentage] ,[VATIN] [InputVat]\r\n                            FROM [VATTYPES] \r\n                            LEFT OUTER JOIN USERS ON [VATTYPES].BORGID = USERS.HOMEORGID\r\n                            WHERE BORGID = @OrgId \r\n                            AND [VATID]  LIKE '%' + ISNULL(NULLIF(@VatCode,''),[VATID]) + '%' AND\r\n                            [VATNAME] LIKE '%' + ISNULL(NULLIF(@VatName,''),[VATNAME]) + '%'\r\n                            AND USERS.USERID = @UserId\r\n                            ORDER BY VATIN DESC,VATID ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<VatTypesLU>(table);
	}

	[Route("api/Lookup/GetPeriodsLU")]
	[HttpGet]
	public List<PeriodLU> GetPeriodsLU(string Year = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		object[] parms = new object[6] { "@Year", Year, "@OrgId", orgIdFromClaim, "@UserId", valueFromClaim };
		string sql = "SELECT [YEAR] [Year] ,[PERIOD] [Period] ,[DESCR] [Description] ,[ISYEAREND] [IsYearEnd],[PEDATE] [PeriodEndDate],[STATUS] [Status]\r\n                            FROM [PERIODSETUP] \r\n                            LEFT OUTER JOIN USERS ON PERIODSETUP.ORGID = USERS.HOMEORGID\r\n                            WHERE ORGID = @OrgId \r\n                            AND [YEAR] = ISNULL(NULLIF(@Year,''),[YEAR]) \r\n                            AND USERS.USERID = @UserId\r\n                            ORDER BY [PERIOD] ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<PeriodLU>(table);
	}

	[Route("api/Lookup/GetStoresLU")]
	[HttpGet]
	public List<StoreLU> GetStoresLU()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		object[] parms = new object[4] { "@OrgId", orgIdFromClaim, "@UserId", valueFromClaim };
		string sql = "SELECT RTRIM([StoreCode]) [StoreCode],RTRIM([StoreName]) [StoreName],RTRIM(ISNULL([StoreDefContGL],'')) [StoreDefContractLC],[STKCTL] [StockControlLC],[ISYARDSTORE] [IsYardStore],[STORESTATUS] [StoreStatus]\r\n                              FROM [INVSTORES]\r\n                              WHERE [StoreCode] IN (SELECT StkStore FROM INVENTORY\r\n                              LEFT OUTER JOIN USERS ON INVENTORY.BorgID = USERS.HOMEORGID\r\n                              WHERE BORGID = @OrgId AND USERS.USERID = @UserId)\r\n                              ORDER BY StoreCode";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<StoreLU>(table);
	}

	[Route("api/Lookup/GetStockItemsLU")]
	[HttpGet]
	public List<StockItemLU> GetStockItemsLU(string StoreCode)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		object[] parms = new object[4] { "@StoreCode", StoreCode, "@OrgId", orgIdFromClaim };
		string sql = "SELECT RTRIM([StkStore]) [StoreCode],RTRIM([StkCode]) [StockCode],RTRIM([StkDesc]) [Description],RTRIM([StkUnit]) [Unit],[StkQuantity] [Quantity], [StkCostRate] [CostRate],\r\n                        [StkSellRate] [SellRate],RTRIM([StkGLCode]) [LedgerCode], [StkHireRate] [HireRate],[StkStatus] [Status]      \r\n                        FROM [INVENTORY]\r\n                        WHERE StkStore = @StoreCode AND INVENTORY.BorgID = @OrgId \r\n                        ORDER BY [StockCode]";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<StockItemLU>(table);
	}

	[Route("api/Lookup/GetInvoiceTypesLU")]
	[HttpGet]
	public List<InvoiceTypeLU> GetInvoiceTypesLU()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		List<InvoiceTypeLU> list = new List<InvoiceTypeLU>();
		list.Add(new InvoiceTypeLU
		{
			InvoiceType = "Tax Invoice"
		});
		list.Add(new InvoiceTypeLU
		{
			InvoiceType = "Vat Invoice"
		});
		list.Add(new InvoiceTypeLU
		{
			InvoiceType = "Fiscal Tax Invoice"
		});
		list.Add(new InvoiceTypeLU
		{
			InvoiceType = "Invoice"
		});
		list.Add(new InvoiceTypeLU
		{
			InvoiceType = "Credit Note"
		});
		list.Add(new InvoiceTypeLU
		{
			InvoiceType = "TAX Credit Note"
		});
		list.Add(new InvoiceTypeLU
		{
			InvoiceType = "Vat Credit Note"
		});
		list.Add(new InvoiceTypeLU
		{
			InvoiceType = "Debit Note"
		});
		list.Add(new InvoiceTypeLU
		{
			InvoiceType = "Commercial Invoice"
		});
		list.Add(new InvoiceTypeLU
		{
			InvoiceType = "Pro Forma"
		});
		list.Add(new InvoiceTypeLU
		{
			InvoiceType = "Quotation"
		});
		return list;
	}

	[Route("api/Lookup/GetCurrenciesLU")]
	[HttpGet]
	public List<CurrencyLU> GetCurrenciesLU()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		string sql = "SELECT [CURRCODE] [CurrencyCode],CURRNAME [CurrencyName],[CURRSTATUS] CurrencyStatus FROM [CURRENCIES] ORDER BY [CURRNAME]";
		DataTable table = DatabaseAdapter.GetTable(sql, null, shortNameFromClaim);
		return Infrastructure.DataTableToList<CurrencyLU>(table);
	}

	[Route("api/Lookup/GetWithHoldingTaxesLU")]
	[HttpGet]
	public List<WithHoldingTaxLU> GetWithHoldingTaxesLU()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		string sql = "  SELECT [WHTID] [WhtId], [SECTION] [Section], CODE [Code], [DESCRIPTION] [Description], CAST(ISNULL(RATE1, 0) + ISNULL(RATE2, 0) + ISNULL(RATE3, 0) AS NVARCHAR(10)) AS WHTRate \r\n                            FROM TAXWHT \r\n\t                        ORDER BY SECTION, CODE";
		DataTable table = DatabaseAdapter.GetTable(sql, null, shortNameFromClaim);
		return Infrastructure.DataTableToList<WithHoldingTaxLU>(table);
	}

	[Route("api/Lookup/GetInvoiceTermsLU")]
	[HttpGet]
	public List<InvoiceTermsLU> GetInvoiceTermsLU()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		string sql = "SELECT LU.[CODE] [Code],LU.[VALUE] [Value]\r\n                          FROM [LOOKUP] LU\r\n                          INNER JOIN [LOOKUPTYPE] LUT ON LUT.ID = LU.LOOKUPTYPEID\r\n                          WHERE LUT.CODE = 'InvTerms'\r\n                          ORDER BY 1";
		DataTable table = DatabaseAdapter.GetTable(sql, null, shortNameFromClaim);
		return Infrastructure.DataTableToList<InvoiceTermsLU>(table);
	}

	[Route("api/Lookup/GetUomLU")]
	[HttpGet]
	public List<UomLU> GetUomLU(string UomCode = "", string UomName = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		object[] parms = new object[4] { "@UomCode", UomCode, "@UomName", UomName };
		string sql = "SELECT [UOMCODE] [UomCode],[UOMDESCR] [UomName],[OURCODE] [OurCode],[OURDESCR] [OurName],[ISACTIVE] [IsActive]\r\n                            FROM [UOM] \r\n                            WHERE [UOMCODE]  LIKE '%' + ISNULL(NULLIF(@UomCode,''),[UOMCODE]) + '%' AND\r\n                            [UOMDESCR] LIKE '%' + ISNULL(NULLIF(@UomName,''),[UOMDESCR]) + '%'\r\n                            ORDER BY [UOMCODE] ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<UomLU>(table);
	}

	[Route("api/Lookup/GetTermsLU")]
	[HttpGet]
	public List<TermsLU> GetTermsLU(string TermsCode = "", string TermsName = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		object[] parms = new object[4] { "@TermsCode", TermsCode, "@TermsName", TermsName };
		string sql = "SELECT CAST([TERM] AS NVARCHAR) [Code],[TERMNAME] [Name] \r\n                            FROM TERMS \r\n                            WHERE [TERM] LIKE '%' + ISNULL(NULLIF(@TermsCode,''),[TERM]) + '%' AND\r\n                            [TERMNAME] LIKE '%' + ISNULL(NULLIF(@TermsName,''),[TERMNAME]) + '%'\r\n                            ORDER BY [TERM] ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<TermsLU>(table);
	}

	[Route("api/Lookup/GetCountriesLU")]
	[HttpGet]
	public List<CountryLU> GetCountriesLU(string CountryCode = "", string CountryName = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		object[] parms = new object[4] { "@CountryCode", CountryCode, "@CountryName", CountryName };
		string sql = "SELECT CAST([CODE] AS NVARCHAR) [Code],[NAME] [Name] \r\n                            FROM COUNTRIES \r\n                            WHERE [CODE] LIKE '%' + ISNULL(NULLIF(@CountryCode,''),[CODE]) + '%' AND\r\n                            [NAME] LIKE '%' + ISNULL(NULLIF(@CountryName,''),[NAME]) + '%'\r\n                            ORDER BY [CODE] ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<CountryLU>(table);
	}

	[Route("api/Lookup/GetContactLU")]
	[HttpGet]
	public List<ContactLU> GetContactLU(string ContactName = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Lookup", "Get Lookups");
		object[] parms = new object[6] { "@ContactName", ContactName, "@OrgId", orgIdFromClaim, "@UserId", valueFromClaim };
		string sql = "SELECT C.[CONTACTID] [ContactId],RTRIM(C.[Name]) [ContactName],RTRIM(C.[Location]) [Location],RTRIM(C.[Telephone]) [Telephone],RTRIM(C.[CELL]) [Mobile],RTRIM(C.[Email]) [EmailAddress]\r\n                            FROM [CONTACTS] C\r\n                            LEFT OUTER JOIN USERS US ON C.HOMEBORGID = US.HOMEORGID\r\n                            WHERE C.[HomeBorgID] IN (@OrgId,-1,0) AND C.[Name] LIKE '%' + ISNULL(NULLIF(@ContactName,''),C.[Name]) + '%' \r\n                            AND US.USERID = @UserId\r\n                            ORDER BY C.[Name] ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<ContactLU>(table);
	}
}
