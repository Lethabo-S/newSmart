using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text.Json.Serialization;
using DelvinsmartWebAPI.Data;
using DelvinsmartWebAPI.Models.Generic;
using DelvinsmartWebAPI.Models.MasterData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DelvinsmartWebAPI.Controllers;

[Authorize]
[ApiController]
[Produces("application/json", new string[] { })]
public class MasterDataController : ControllerBase
{
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum AttributeTableName
	{
		CREDITORS,
		DEBTORS,
		SUBCONTRACTORS,
		PLANTANDEQ,
		DIVISIONS,
		CATALOGS,
		INVENTORY
	}

	[Route("api/MasterData/GetCreditors")]
	[HttpGet]
	public List<Creditor> GetCreditors(string Code, string Name)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "MasterData", "Creditors");
		object[] parms = new object[8] { "@CreditorCode", Code, "@CreditorName", Name, "@OrgId", orgIdFromClaim, "@UserId", valueFromClaim };
		string sql = "DECLARE @PFF CHAR(10), @PFT CHAR(10)\r\n                            SELECT @PFF = RTRIM([DCSPREFIXFROM]),@PFT = RTRIM([DCSPREFIXTO]) FROM [BORGS] \r\n                            LEFT OUTER JOIN USERS on BORGS.BORGID = USERS.HOMEORGID\r\n                            WHERE [BORGS].[BORGID] = @OrgID AND USERS.USERID = @UserId\r\n\r\n                            SELECT RTRIM(CredNumber) [CreditorCode],RTRIM(CredName) [CreditorName],CredStatus [CreditorStatus],\r\n                            RTRIM([CREDBUSREG]) [RegistrationNumber], RTRIM([CredVAT]) [TaxNumber],\r\n                            RTRIM([CredAddress1]) Address1,RTRIM([CredAddress2]) Address2,RTRIM([CredAddress3]) Address3,RTRIM([CredPcode]) PostalCode,\r\n                            C.PROVINCEID ProvinceID,RTRIM(ISNULL(P.[PROVINCENAME],'')) Province,RTRIM([COUNTRY]) Country,\r\n                            RTRIM([CredTel]) Telephone,RTRIM([CredFax]) FaxNumber,RTRIM([CredeMail]) Email,RTRIM(ISNULL([RemittanceEmail],'')) RemittanceEmail, \r\n                            RTRIM([CredURL]) WebAddress,RTRIM([CredContact]) ContactName,RTRIM([CredContactCell]) ContactCell,RTRIM([CredOurContact]) OurContact, \r\n                            RTRIM([CredCate]) Category, RTRIM([CredSelect]) SelectCode,[CredPayMethod] [PaymentMethodID],\r\n                            CASE [CredPayMethod] \r\n                            WHEN 1 THEN 'Bank Transfer' \r\n                            WHEN 2 THEN 'Cheque'\r\n                            WHEN 3 THEN 'Cash'\r\n                            WHEN 4 THEN 'Other'\r\n                            ELSE '' END PaymentMethod,[CredCredLimit] CreditLimit,\r\n                            [CredPerc] DiscountPercentage,[CredTerms] PaymentTermsID,RTRIM(T.[TERMNAME]) PaymentTerms,ISNULL([TERMSEOM],0) TermsEndOfMonth,\r\n                            rtrim(isnull(C.INTERFACECODE, '')) InterfaceCode\r\n                            FROM CREDITORS C\r\n                            LEFT JOIN PROVINCES P ON P.PROVINCEID = C.PROVINCEID\r\n                            LEFT JOIN TERMS T ON T.TERM = C.CredTerms\r\n                            WHERE CredNumber >= @PFF and CredNumber <= @PFT \r\n                            AND CredNumber  LIKE '%' + ISNULL(NULLIF(@CreditorCode,''),CredNumber) + '%' AND\r\n                            CredName LIKE '%' + ISNULL(NULLIF(@CreditorName,''),CredName) + '%'\r\n                            ORDER BY CredNumber";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<Creditor>(table);
	}

	[Route("api/MasterData/GetSubContractors")]
	[HttpGet]
	public List<SubContractor> GetSubContractors(string Code = "", string Name = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "MasterData", "SubContractors");
		object[] parms = new object[8] { "@SubContractorCode", Code, "@SubContractorName", Name, "@OrgId", orgIdFromClaim, "@UserId", valueFromClaim };
		string sql = "DECLARE @PFF CHAR(10), @PFT CHAR(10)\r\n                        SELECT @PFF = RTRIM([DCSPREFIXFROM]),@PFT = RTRIM([DCSPREFIXTO]) FROM [BORGS] \r\n                        LEFT OUTER JOIN USERS on BORGS.BORGID = USERS.HOMEORGID\r\n                        WHERE [BORGS].[BORGID] = @OrgID AND USERS.USERID = @UserId\r\n\r\n                        SELECT RTRIM(SubNumber) [SubContractorCode],RTRIM(SubName) [SubContractorName],SubStatus [SubContractorStatus],\r\n                        RTRIM([SUBBUSREG]) RegistrationNumber,RTRIM([SubVATNo]) TaxNumber,\r\n                        RTRIM([SubAddress1]) Address1,RTRIM([SubAddress2]) Address2,RTRIM([SubAddress3]) Address3,RTRIM([SubPCode]) PostalCode,\r\n                        S.[PROVINCEID] ProvinceID, RTRIM(ISNULL(P.[PROVINCENAME],'')) Province,RTRIM([COUNTRY]) Country, \r\n                        RTRIM([SubTel]) Telephone,RTRIM([SubFax]) FaxNumber,RTRIM([SubeMail]) Email,RTRIM(ISNULL([RemittanceEmail],'')) RemittanceEmail,\r\n                        RTRIM([SubURL]) WebAddress,RTRIM([SubContact]) ContactName,RTRIM([SubContactCell]) ContactCell,\r\n                        RTRIM([CATEGORY]) Category,RTRIM([SubSelect]) SelectCode,\r\n                        [SubPayMethod] PaymentMethod,ISNULL([TERMS],0) PaymentTermsID,RTRIM(ISNULL(T.TERMNAME,'')) PaymentTerms, ISNULL(S.[TERMSEOM],0) TermsEndOfMonth,\r\n                        RTRIM([SubType]) ContractorType,S.[Actid] ActivityID,RTRIM(A.ActNumber) ActivityCode,RTRIM([SubGLCode]) LedgerCode,[HaveSelfInvoice] HaveSelfInvoice,\r\n                        rtrim(isnull(S.INTERFACECODE, '')) InterfaceCode\r\n                        FROM [SUBCONTRACTORS] S\r\n                        LEFT JOIN PROVINCES P ON P.PROVINCEID = S.PROVINCEID\r\n                        LEFT JOIN TERMS T ON T.TERM = S.TERMS\r\n                        LEFT JOIN ACTIVITIES A ON A.ActID = S.Actid \r\n                        WHERE SubNumber >= @PFF and SubNumber <= @PFT \r\n                        AND SubNumber  LIKE '%' + ISNULL(NULLIF(@SubContractorCode,''),SubNumber) + '%' AND\r\n                        SubName LIKE '%' + ISNULL(NULLIF(@SubContractorName,''),SubName) + '%'\r\n                        ORDER BY SubNumber  ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<SubContractor>(table);
	}

	[Route("api/MasterData/GetDebtors")]
	[HttpGet]
	public List<Debtor> GetDebtors(string Code = "", string Name = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "MasterData", "Debtors");
		object[] parms = new object[8] { "@DebtorCode", Code, "@DebtorName", Name, "@OrgId", orgIdFromClaim, "@UserId", valueFromClaim };
		string sql = "DECLARE @PFF CHAR(10), @PFT CHAR(10)\r\n                            SELECT @PFF = RTRIM([DCSPREFIXFROM]),@PFT = RTRIM([DCSPREFIXTO]) FROM [BORGS]\r\n                            LEFT OUTER JOIN USERS on BORGS.BORGID = USERS.HOMEORGID\r\n                            WHERE [BORGS].[BORGID] = @OrgID AND USERS.USERID = @UserId\r\n\r\n                            SELECT RTRIM(DebtNumber) [DebtorCode],RTRIM(DebtName) [DebtorName],DebtStatus [DebtorStatus],\r\n                            RTRIM([DEBTBUSREG]) RegistrationNumber,RTRIM([DebtVatNo]) TaxNumber,\r\n                            RTRIM([DebtAddress1]) Address1,RTRIM([DebtAddress2]) Address2,RTRIM([DebtAddress3]) Address3,RTRIM([DebtPCode]) PostalCode,\r\n                            D.[PROVINCEID] ProvinceID, RTRIM(ISNULL(P.[PROVINCENAME],'')) Province,RTRIM([COUNTRY]) Country,\r\n                            RTRIM([DebtTel]) Telephone,RTRIM([DebtFax]) FaxNumber,RTRIM([DebteMail]) Email,RTRIM(ISNULL([InvoiceEmailAddress],'')) StatementEmailAddress,\r\n                            RTRIM([DebtURL]) WebAddress,RTRIM([DebtContact]) ContactName,\r\n                            RTRIM([DebtGLCode]) ContractLedgerCode,RTRIM([DebtControl]) ControlLedgerCode,[DebtInvPerPltNun] InvoicePerPlantItem,\r\n                            RTRIM([DebtPenDesc]) PlantPenaltyDescription,ISNULL([TERMS],-1) PaymentTermsID, RTRIM(ISNULL(T.TERMNAME,'')) PaymentTerms,\r\n                            rtrim(isnull(D.INTERFACECODE, '')) InterfaceCode\r\n                            FROM [DEBTORS] D\r\n                            LEFT JOIN PROVINCES P ON P.PROVINCEID = D.PROVINCEID\r\n                            LEFT JOIN TERMS T ON T.TERM = D.TERMS\r\n                            WHERE DebtNumber >= @PFF and DebtNumber <= @PFT \r\n                            AND DebtNumber  LIKE '%' + ISNULL(NULLIF(@DebtorCode,''),DebtNumber) + '%' AND\r\n                            DebtName LIKE '%' + ISNULL(NULLIF(@DebtorName,''),DebtName) + '%'\r\n                            ORDER BY DebtNumber  ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<Debtor>(table);
	}

	[Route("api/MasterData/GetAttributes")]
	[HttpGet]
	public List<AttributeValue> GetAttributeValues(AttributeTableName attributeTableName, string AttributeKey)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		object[] parms = new object[4]
		{
			"@TableName",
			attributeTableName.ToString(),
			"@AttributeKey",
			AttributeKey
		};
		string sql = "SELECT A.[ATTRIBUTE] [Name],A.[VALUE] [Value],AD.[COLTYPE] [ColType],AD.[COLSIZE] ColSize, A.TABLENAME  TableName ,A.[USERID] UserId, A.[LOGDATETIME] LogDateTime\r\n                            FROM [ATTRIBVALUE] A\r\n                            INNER JOIN [ATTRIBDEFINITION] AD ON AD.[ATTRIBUTE] = A.ATTRIBUTE AND AD.[TABLENAME] = A.[TABLENAME]\r\n                            WHERE A.[TABLENAME] = @TableName AND COLKEY = @AttributeKey";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<AttributeValue>(table);
	}

	[Route("api/MasterData/GetAttributesAll")]
	[HttpGet]
	public Attributes GetAttributesAll([Required] AttributeTableName? attributeTableName, string? LastEdited, long SkipRows = 0L)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		object[] parms = new object[6]
		{
			"@TableName",
			attributeTableName.ToString(),
			"@LastEdited",
			LastEdited,
			"@SkipRows",
			SkipRows
		};
		string text = "SELECT COUNT(*) TotalCount FROM [ATTRIBVALUE] A\r\n                            INNER JOIN [ATTRIBDEFINITION] AD ON AD.[ATTRIBUTE] = A.ATTRIBUTE AND AD.[TABLENAME] = A.[TABLENAME]\r\n                            WHERE A.[TABLENAME] = @TableName AND (@LastEdited IS NULL OR (A.LogDateTime IS NOT NULL AND A.LogDateTime >= CONVERT(datetime, @LastEdited, 103)))";
		string text2 = "SELECT A.[COLKEY] [ColKey],A.[ATTRIBUTE] [Name],A.[VALUE] [Value],AD.[COLTYPE] [ColType],AD.[COLSIZE] ColSize, A.TABLENAME  TableName ,A.[USERID] UserId, A.[LOGDATETIME] LogDateTime\r\n                            FROM [ATTRIBVALUE] A\r\n                            INNER JOIN [ATTRIBDEFINITION] AD ON AD.[ATTRIBUTE] = A.ATTRIBUTE AND AD.[TABLENAME] = A.[TABLENAME]\r\n                            WHERE A.[TABLENAME] = @TableName AND (@LastEdited IS NULL OR (A.LogDateTime IS NOT NULL AND A.LogDateTime >= CONVERT(datetime, @LastEdited, 103)))";
		text2 = text + " " + text2;
		text2 += "ORDER BY A.[ATTRIBUTE] OFFSET @SkipRows ROWS\r\n                            FETCH NEXT 1000 ROWS ONLY";
		DataSet dataSet = DatabaseAdapter.GetDataSet(text2, parms, shortNameFromClaim);
		long totalCount = long.Parse(dataSet.Tables[0].Rows[0]["TotalCount"].ToString());
		List<AttributeWithColKey> attributeValue = Infrastructure.DataTableToList<AttributeWithColKey>(dataSet.Tables[1]);
		Attributes attributes = new Attributes();
		attributes.TotalCount = totalCount;
		attributes.SkipRows = SkipRows;
		attributes.attributeValue = attributeValue;
		return attributes;
	}

	[Route("api/MasterData/GetStores")]
	[HttpGet]
	public List<Store> GetStores()
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "MasterData", "Stock");
		object[] parms = new object[4] { "@OrgId", orgIdFromClaim, "@UserId", valueFromClaim };
		string sql = "SELECT RTRIM([StoreCode]) [StoreCode],RTRIM([StoreName]) [StoreName],RTRIM(ISNULL([StoreDefContGL],'')) [StoreDefContractLC],[STKCTL] [StockControlLC],[ISYARDSTORE] [IsYardStore],[STORESTATUS] [StoreStatus]\r\n                              FROM [INVSTORES]\r\n                              WHERE [StoreCode] IN (SELECT StkStore FROM INVENTORY \r\n                              LEFT OUTER JOIN USERS ON INVENTORY.BorgID = USERS.HOMEORGID\r\n                              WHERE BORGID = @OrgId AND USERS.USERID = @UserId)\r\n                              ORDER BY StoreCode";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<Store>(table);
	}

	[Route("api/MasterData/GetStockItems")]
	[HttpGet]
	public List<StockItem> GetStockItems([Required] string StoreCode)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "MasterData", "Stock");
		object[] parms = new object[4] { "@StoreCode", StoreCode, "@OrgId", orgIdFromClaim };
		string sql = "SELECT RTRIM([StkStore]) [StoreCode],RTRIM([StkCode]) [StockCode],RTRIM([StkDesc]) [Description],RTRIM([StkUnit]) [Unit],\r\n                            [StkQuantity] [Quantity], [StkCostRate] [CostRate],\r\n                            CASE [MUMethod] \r\n                            WHEN 0 THEN 'Cost + Percentage' \r\n                            WHEN 1 THEN 'Cost + Amount' \r\n                            WHEN 2 THEN 'Cost - Percentage' \r\n                            WHEN 3 THEN 'Cost - Amount'\r\n                            WHEN 4 THEN 'Set Rate' \r\n                            END \r\n                            [MarkupMethod],[MUValue] [MarkupValue],[StkSellRate] [SellRate],[StkHireRate] [HireRate],RTRIM([StkBin]) [StockBin],[StkMinBal] [MinimumBalance],[StkMaxBal] [MaximumBalance],\r\n                            [STKWEIGHT] [Weight],RTRIM([STKWEIGHTUNIT]) [WeightUnit],RTRIM([STKSELLUNIT]) [SellingUnit],[STKSELLCONV] [SellingConversion],RTRIM([STKBUYUNIT]) [BuyingUnit],[STKBUYCONV] [BuyingConversion],\r\n                            [STKBUYCOST] [BuyingCost],RTRIM([StkSuppProdCode]) [SupplierProductCode],RTRIM([StkGLCode]) [DefaultContractLedgerCode],RTRIM([Stkdefact]) [DefaultActivity],\r\n                            RTRIM([STKDEFGL]) [DefaultStockHireLedgerCode],[StkStatus] [Status]\r\n                            FROM [INVENTORY] \r\n                            WHERE StkStore = @StoreCode AND [INVENTORY].BorgID = @OrgId \r\n                            ORDER BY [StoreCode],[StockCode]";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<StockItem>(table);
	}

	[Route("api/MasterData/GetPlantCategories")]
	[HttpGet]
	public List<PlantCategory> GetPlantCategories(string CategoryCode = "", string CategoryName = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "MasterData", "Plant");
		object[] parms = new object[4] { "@CategoryCode", CategoryCode, "@CategoryName", CategoryName };
		string sql = "SELECT \r\n                                RTRIM([CatNumber]) [CategoryCode],RTRIM([CatName]) [CategoryName]\r\n                                ,RTRIM([CatDesc1]) [Rate1Desc],[CatRate1] [Rate1],RTRIM([CatUnit1]) [Rate1Unit],[CatActWorkHr1] [Rate1IsHoursWorked],[CatIsBreakdown1] [Rate1IsBreakDown]\r\n                                ,[CatIsFixed1] [Rate1IsFixed],[CatIsPenC1] [Rate1IsPenaltyCharge],[CATESCALATION1] [Rate1IsEscalation]\r\n\r\n                                ,RTRIM([CatDesc2]) [Rate2Desc],[CatRate2] [Rate2],RTRIM([CatUnit2]) [Rate2Unit],[CatActWorkHr2] [Rate2IsHoursWorked],[CatIsBreakdown2] [Rate2IsBreakDown]\r\n                                ,[CatIsFixed2] [Rate2IsFixed],[CatIsPenC2] [Rate2IsPenaltyCharge],[CATESCALATION2] [Rate2IsEscalation]\r\n\r\n                                ,RTRIM([CatDesc3]) [Rate3Desc],[CatRate3] [Rate3],RTRIM([CatUnit3]) [Rate3Unit],[CatActWorkHr3] [Rate3IsHoursWorked],[CatIsBreakdown3] [Rate3IsBreakDown]\r\n                                ,[CatIsFixed3] [Rate3IsFixed],[CatIsPenC3] [Rate3IsPenaltyCharge],[CATESCALATION3] [Rate3IsEscalation]\r\n\r\n                                ,RTRIM([CatDesc4]) [Rate4Desc],[CatRate4] [Rate4],RTRIM([CatUnit4]) [Rate4Unit],[CatActWorkHr4] [Rate4IsHoursWorked],[CatIsBreakdown4] [Rate4IsBreakDown]\r\n                                ,[CatIsFixed4] [Rate4IsFixed],[CatIsPenC4] [Rate4IsPenaltyCharge],[CATESCALATION4] [Rate4IsEscalation]\r\n\r\n                                ,RTRIM([CatDesc5]) [Rate5Desc],[CatRate5] [Rate5],RTRIM([CatUnit5]) [Rate5Unit],[CatActWorkHr5] [Rate5IsHoursWorked],[CatIsBreakdown5] [Rate5IsBreakDown]\r\n                                ,[CatIsFixed5] [Rate5IsFixed],[CatIsPenC5] [Rate5IsPenaltyCharge],[CATESCALATION5] [Rate5IsEscalation]\r\n                                ,[SMRUnit] [SMRUnit],[CatExpectedHrPerDay] [ExpectedDailyHours],[HireRDayMin] [MinHoursPerDay],RTRIM([CatPenAct]) [DefaultPenaltyActivity]    \r\n                                ,[CatPenToWeekend] [PenaltyOnWeekends],[CatPenToHolidays] [PenaltyOnHolidays]\r\n                                ,[CatHaveService] [HasService],[CatServWarning] [SMRWarning],[CatServWarningDays] [WarningDays],[CatServUpdatePerc] [WarningPercentage]\r\n                                ,RTRIM([CatServCalcType]) [ServiceCalcType],\r\n                                [CATPRODUSE1] [UseProductivity1],[CATPRODUSE2] [UseProductivity2],[CATPRODUSE3] [UseProductivity3],\r\n                                [CATPRODNAME1] [Productivity1Name],[CATPRODNAME2] [Productivity2Name],[CATPRODNAME3] [Productivity3Name],\r\n                                [CATPRODUNIT1] [Productivity1Unit],[CATPRODUNIT2] [Productivity1Unit],[CATPRODUNIT3] [Productivity1Unit]\r\n                                  FROM [PLANTCATEGORIES] \r\n                                  WHERE CatNumber  LIKE '%' + ISNULL(NULLIF(@CategoryCode,''),CatNumber) + '%' AND\r\n\t\t\t\t\t                                CatName LIKE '%' + ISNULL(NULLIF(@CategoryName,''),CatName) + '%' \r\n                                  ORDER BY CatNumber  ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<PlantCategory>(table);
	}

	[Route("api/MasterData/GetPlantItems")]
	[HttpGet]
	public List<PlantItem> GetPlantItems([Required] string CategoryCode = "", string PlantCode = "", string PlantName = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "MasterData", "Plant");
		object[] parms = new object[10] { "@CategoryCode", CategoryCode, "@PlantCode", PlantCode, "@PlantName", PlantName, "@OrgId", orgIdFromClaim, "@UserId", valueFromClaim };
		string sql = "SELECT  RTRIM(PL.PeNumber) [PlantCode], RTRIM(PL.PeName) [PlantName],PL.[PeStatus] PlantStatus,\r\n                                RTRIM(PC.CatNumber) [CategoryCode],RTRIM(PC.CatName) [CategoryName],\r\n                                RTRIM(PL.PeRegNo) [PlantRegNumber],RTRIM(PL.[PeChassis]) [ChassisNumber],RTRIM(PL.[PeEngine]) [EngineNumber],\r\n                                PL.[PePurchased] [DatePurchased],RTRIM(PL.[PePPrice]) [PurchasePrice],RTRIM(PL.[PeOPerator]) [OperatorName],RTRIM(PL.[PeLocation]) [Location]\r\n                                ,PL.[PeTransferDate] [TransferDate],[FUELCONSUMPTIONMIN] [MinFuelConsumption],[FUELCONSUMPTIONMAX] [MaxFuelConsumption],[FUELCAPASITY] [FuelCapacity]\r\n                                ,RTRIM([stockRequirementStore]) [StockStore]\r\n                                ,RTRIM([PeRateDesc1]) [Rate1Desc],RTRIM([PeRate1]) [Rate1],RTRIM([PeUnit1]) [Rate1Unit]\r\n                                ,RTRIM([PeRateDesc2]) [Rate2Desc],RTRIM([PeRate2]) [Rate2],RTRIM([PeUnit2]) [Rate2Unit]\r\n                                ,RTRIM([PeRateDesc3]) [Rate3Desc],RTRIM([PeRate3]) [Rate3],RTRIM([PeUnit3]) [Rate3Unit]\r\n                                ,RTRIM([PeRateDesc4]) [Rate4Desc],RTRIM([PeRate4]) [Rate4],RTRIM([PeUnit4]) [Rate4Unit]\r\n                                ,RTRIM([PeRateDesc5]) [Rate5Desc],RTRIM([PeRate5]) [Rate5],RTRIM([PeUnit5]) [Rate5Unit]\r\n                                 FROM PLANTANDEQ PL\r\n                                INNER JOIN PLANTCATEGORIES PC ON PC.CatID = PL.CatID\r\n                                LEFT OUTER JOIN USERS ON PL.BorgID = USERS.HOMEORGID\r\n                                WHERE PL.BorgID = @OrgId \r\n                                AND PL.PeNumber  LIKE '%' + ISNULL(NULLIF(@PlantCode,''),PL.PeNumber) + '%' AND\r\n\t\t\t\t\t            PL.PeName LIKE '%' + ISNULL(NULLIF(@PlantName,''),PL.PeName) + '%' AND\r\n                                PC.CatNumber = @CategoryCode AND USERS.USERID = @UserId\r\n\t\t\t\t\t            ORDER BY  PL.PeNumber ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<PlantItem>(table);
	}

	[Route("api/MasterData/SaveContract")]
	[HttpPost]
	public PostResult SaveContract(ContractMD contractDTO)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		ContractMD contractMD = Infrastructure.HtmlEncodeClass(contractDTO);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "MasterData", "SaveContract");
		PostResult postResult = new PostResult();
		postResult.Reference = "";
		postResult.creationErrors = new List<InsertErrors>();
		object[] parms = new object[52]
		{
			"@OrgId", orgIdFromClaim, "@ProjectId", contractMD.ProjectId, "@ContractCode", contractMD.ContractCode, "@ContractName", contractMD.ContractName, "@ContractDescription", contractMD.ContractDescription,
			"@ContractType", contractMD.ContractType, "@StartDate", contractMD.StartDate, "@EndDate", contractMD.EndDate, "@ActualEndDate", contractMD.ActualEndDate, "@ContactId", contractMD.ContactId,
			"@ClientContactId", contractMD.ClientContactId, "@Budget", contractMD.Budget, "@EstimateFinalCost", contractMD.EstimateFinalCost, "@EstimateFinalRevenue", contractMD.EstimateFinalRevenue, "@ApprovedVariations", contractMD.ApprovedVariations,
			"@UnapprovedVariations", contractMD.UnapprovedVariations, "@Retention", contractMD.Retention, "@CutOff", contractMD.CutOff, "@StockHireRatePercentage", contractMD.StockHireRatePercentage, "@EscalationMethod", contractMD.EscalationMethod,
			"@EscalationBaseIndex", contractMD.EscalationBaseIndex, "@EscalationCurrentIndex", contractMD.EscalationCurrentIndex, "@EscalationPercentage", contractMD.EscalationPercentage, "@ContractStatus", contractMD.ContractStatus, "@CandyForexRate", contractMD.CandyForexRate,
			"@PlantHireDaysinWeek", contractMD.PlantHireDaysinWeek
		};
		string sql = "DECLARE @ContrId INT ,@UseGlobalEsc BIT = 0,@UseEscPerc BIT = 0,@CurrencyCode NVARCHAR(3)\r\n                        DECLARE @ErrTbl TABLE (RowNumber INT, RowError NVARCHAR(100))\r\n\r\n                        IF NOT EXISTS (SELECT PROJID FROM PROJECTS WHERE PROJID = @ProjectId AND BORGID = @OrgId) \r\n\t                        BEGIN\r\n\t\t                        INSERT INTO @ErrTbl (RowNumber,RowError)\r\n\t\t                        VALUES \r\n\t\t                        (-1,'Invalid ProjectId')\r\n\t                        END\r\n\r\n                        IF @ContractType NOT IN ('Cost Plus','Fixed Price','Labour Only','Lump sum','Measurable','Negotiated','Sub Contract','Tendered')\r\n\t                        BEGIN\r\n\t\t                        INSERT INTO @ErrTbl (RowNumber,RowError)\r\n\t\t                        VALUES \r\n\t\t                        (-1,'Invalid Contract Type')\r\n\t                        END\r\n\r\n                        IF NOT EXISTS (SELECT CONTACTID FROM CONTACTS WHERE CONTACTID = @ContactId AND [HomeBorgID] IN (@OrgId,-1,0) )\r\n\t                        BEGIN\r\n\t\t                        INSERT INTO @ErrTbl (RowNumber,RowError)\r\n\t\t                        VALUES \r\n\t\t                        (-1,'Invalid ContactId')\r\n\t                        END\r\n\r\n                        IF NOT EXISTS (SELECT CONTACTID FROM CONTACTS WHERE CONTACTID = @ClientContactId AND [HomeBorgID] IN (@OrgId,-1,0) )\r\n\t                        BEGIN\r\n\t\t                        INSERT INTO @ErrTbl (RowNumber,RowError)\r\n\t\t                        VALUES \r\n\t\t                        (-1,'Invalid ClientContactId')\r\n\t                        END\r\n\r\n                        IF @EscalationMethod NOT IN (1,2,3,4)\r\n\t                        BEGIN\r\n\t\t                        INSERT INTO @ErrTbl (RowNumber,RowError)\r\n\t\t                        VALUES \r\n\t\t                        (-1,'Invalid EscalationMethod')\r\n\t                        END\r\n                        ELSE \r\n\t                        BEGIN\r\n\t\t                        IF @EscalationMethod = 1\r\n\t\t\t                    BEGIN\r\n\t\t\t\t                    SET @UseGlobalEsc = 0\r\n\t\t\t\t                    SET @UseEscPerc = 1\r\n\t\t\t                    END\r\n\t                            IF @EscalationMethod = 2 \r\n\t\t\t                        BEGIN\r\n\t\t \t\t                        SET @UseGlobalEsc = 0\r\n\t\t\t\t                        SET @UseEscPerc = 0\r\n\t\t\t                        END\r\n\t\t                        IF @EscalationMethod = 3\r\n\t\t\t                        BEGIN\r\n\t\t\t\t                        SET @UseGlobalEsc = 1\r\n\t\t\t\t                        SET @UseEscPerc = 1  \r\n\t\t\t                        END\r\n                                IF @EscalationMethod = 4 \r\n\t\t\t                        BEGIN\r\n\t\t\t\t                        SET @UseGlobalEsc = 1\r\n\t\t\t\t                        SET @UseEscPerc = 0 \r\n\t\t\t                        END      \r\n  \t                        END\t\r\n\r\n                        IF @ContractStatus NOT IN (0,1) \r\n\t                        BEGIN\r\n\t\t                        INSERT INTO @ErrTbl (RowNumber,RowError)\r\n\t\t                        VALUES \r\n\t\t                        (-1,'Invalid ContractStatus')\r\n\t                        END\r\n\t\r\n\t                        IF (SELECT COUNT(*) FROM @ErrTbl WHERE RowError <> '') = 0\r\n\t\t                        BEGIN\r\n\t\t\t\r\n\t\t\t                        SELECT @ContrId = CONTRID FROM CONTRACTS WHERE PROJID = @ProjectId AND [CONTRNUMBER] = @ContractCode\r\n\t\t\t                        SELECT @CurrencyCode=CURRENCY FROM BORGS WHERE BORGID = @OrgId\r\n\r\n\t\t\t                        IF (@ContrId IS NOT NULL)\r\n\t\t\t\t                        BEGIN\r\n\t\t\t\t                        SET NOCOUNT ON \r\n\t\t\t\t                        UPDATE [CONTRACTS] SET \r\n\t\t\t\t\t                        [CONTRNUMBER] = @ContractCode, \r\n\t\t\t\t\t                        [CONTRNAME]=@ContractName, \r\n\t\t\t\t\t                        [CONDESC]=@ContractDescription,\r\n\t\t\t\t\t                        [CONTRTYPE]=@ContractType, \r\n\t\t\t\t\t                        [STARTDATE]=@StartDate,\r\n\t\t\t\t\t                        [ENDDATE]=@EndDate,\r\n\t\t\t\t\t                        [ENDDATEACTUAL]=@ActualEndDate,\r\n\t\t\t\t\t                        [CONTACTID]= @ContactId, \r\n\t\t\t\t\t                        [CLIENTID]= @ClientContactId,\r\n\t\t\t\t\t                        [BUDGET]= @Budget,\r\n\t\t\t\t\t                        [ESTCOST]=@EstimateFinalCost,\r\n\t\t\t\t\t                        [ESTREV]=@EstimateFinalRevenue,\r\n\t\t\t\t\t                        [APPROVEDVO]= @ApprovedVariations,\r\n\t\t\t\t\t                        [UNAPPROVEDVO]= @UnapprovedVariations, \r\n\t\t\t\t\t                        [RETENTION]= @Retention, \r\n\t\t\t\t\t                        [CUTOFF]= @CutOff, \r\n\t\t\t\t\t                        [STKHIREPRC] = @StockHireRatePercentage,\r\n\t\t\t\t\t                        [USEGLOBALESC] = @UseGlobalEsc,\r\n\t\t\t\t\t                        [USEESCPERC] = @UseEscPerc,\r\n\t\t\t\t\t                        [BASEINDEX] = @EscalationBaseIndex,\r\n\t\t\t\t\t                        [CURRENTINDEX] = @EscalationCurrentIndex ,\r\n\t\t\t\t\t                        [ESCPERC] = @EscalationPercentage,\r\n\t\t\t\t\t                        [CONSTATUS] = @ContractStatus,\r\n\t\t\t\t\t                        [CANDYFOREXCODE1] = @CurrencyCode,\r\n\t\t\t\t\t                        [CANDYFOREXVAL1] = @CandyForexRate,\r\n\t\t\t\t\t                        [PHDAYSINWEEK] = @PlantHireDaysinWeek\r\n\t\t\t\t                        WHERE [CONTRID]= @ContrId\r\n\t\t\t\t                        SET NOCOUNT OFF\r\n\r\n\t\t\t\t                        END\r\n\t\t\t                        ELSE\r\n\t\t\t\t                        BEGIN\r\n\t\t\t\t\t                        SET NOCOUNT ON \r\n\t\t\t\t\t                        INSERT [CONTRACTS] ([PROJID],[CONTRNUMBER],[CONTRNAME],[CONDESC],[CONTRTYPE],[STARTDATE],[ENDDATE],[ENDDATEACTUAL],\r\n\t\t\t\t\t\t                        [BUDGET],[CONTACTID],[CLIENTID],[RETENTION],[CUTOFF], [ESTCOST], [ESTREV],[STKHIREPRC], \r\n\t\t\t\t\t\t                        JDECODE, BASEINDEX,CURRENTINDEX,ESCPERC,USEGLOBALESC,USEESCPERC, [CANDYFOREXCODE1], [CANDYFOREXVAL1], [PHDAYSINWEEK]) \r\n\t\t\t\t\t\t                        VALUES \r\n\t\t\t\t\t\t                        (@ProjectId,@ContractCode,@ContractName,@ContractDescription,@ContractType,@StartDate,@EndDate,@ActualEndDate,\r\n\t\t\t\t\t\t                        @Budget,@ContactId,@ClientContactId,@Retention,@CutOff,@EstimateFinalCost,@EstimateFinalRevenue,@StockHireRatePercentage,\r\n\t\t\t\t\t\t                        '',@EscalationBaseIndex,@EscalationCurrentIndex,@EscalationPercentage,@UseGlobalEsc,@UseEscPerc,@CurrencyCode,@CandyForexRate,@PlantHireDaysinWeek)\r\n\t\t\t\t\t                        SET NOCOUNT OFF\r\n\t\t\t\t\t                        SELECT @ContrId =  SCOPE_IDENTITY() \r\n\t\t\t\t                        END \r\n\t\t\t\t                        SELECT @ContrId AS Reference\r\n\t\t                        END\r\n\t                        ELSE \r\n\t\t\r\n\t                        BEGIN\r\n\t\t                        SELECT NULL AS Reference\r\n\t\t                        SELECT * FROM @ErrTbl WHERE RowError <> ''\r\n\t                        END ";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql, parms, shortNameFromClaim);
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		postResult.Reference = dataRow["Reference"].ToString();
		if (dataSet.Tables.Count == 2)
		{
			postResult.creationErrors = Infrastructure.DataTableToList<InsertErrors>(dataSet.Tables[1]);
		}
		else
		{
			Infrastructure.CreateLogEntry(User.Identity, "Inserted/Updated Contract " + contractMD.ContractCode);
		}
		return postResult;
	}

	[Route("api/MasterData/GetContracts")]
	[HttpGet]
	public GetContract GetContracts(long SkipRows = 0L)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "MasterData", "Contracts");
		object[] parms = new object[4] { "@OrgId", orgIdFromClaim, "@SkipRows", SkipRows };
		string text = "SELECT COUNT(*) TotalCount \r\n                            FROM [CONTRACTS] C\r\n                            INNER JOIN PROJECTS P on P.PROJID=C.PROJID\r\n                             WHERE P.BORGID = @OrgId  ";
		string text2 = "SELECT C.CONTRID [ContractId], C.CONTRNUMBER [ContractCode],RTRIM(C.CONTRNAME) [ContractName],\r\n                            C.CONTRTYPE ContractType, CONVERT(VARCHAR(10), C.STARTDATE, 120) [ContractStartDate], CONVERT(VARCHAR(10), C.ENDDATE, 120) [ContractEndDate], C.BUDGET [ContractBudget], RTRIM(C.CONTACTID) [ContactId],\r\n                            C.PROJID [ProjectId], C.RETENTION [Retention], C.CUTOFF [Cutoff], C.CONSTATUS [ContractStatus], C.ESTCOST [Estcost], C.ESTREV [Estrev],\r\n                            C.CONDESC [ContractDesc], C.APPROVEDVO [ApprovedVO], C.UNAPPROVEDVO [UnapprovedVO]\r\n                            FROM [CONTRACTS] C\r\n                            INNER JOIN PROJECTS P on P.PROJID=C.PROJID\r\n                            WHERE P.BORGID = @OrgId  ";
		text2 = text + " " + text2;
		text2 += " ORDER BY [CONTRID] OFFSET @SkipRows ROWS\r\n                            FETCH NEXT 500 ROWS ONLY";
		DataSet dataSet = DatabaseAdapter.GetDataSet(text2, parms, shortNameFromClaim);
		long totalCount = long.Parse(dataSet.Tables[0].Rows[0]["TotalCount"].ToString());
		List<ContractDetail> contractDetails = Infrastructure.DataTableToList<ContractDetail>(dataSet.Tables[1]);
		GetContract getContract = new GetContract();
		getContract.TotalCount = totalCount;
		getContract.contractDetails = contractDetails;
		getContract.SkipRows = SkipRows;
		return getContract;
	}

	[Route("api/MasterData/GetAllContracts")]
	[HttpGet]
	public GetAllContract GetAllContracts(long SkipRows = 0L)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "MasterData", "Contracts");
		object[] parms = new object[2] { "@SkipRows", SkipRows };
		string text = "SELECT COUNT(*) TotalCount \r\n                            FROM [CONTRACTS] C\r\n                            INNER JOIN PROJECTS P on P.PROJID=C.PROJID";
		string text2 = "SELECT C.CONTRID [ContractId], C.CONTRNUMBER [ContractCode],RTRIM(C.CONTRNAME) [ContractName],\r\n                            C.CONTRTYPE ContractType, CONVERT(VARCHAR(10), C.STARTDATE, 120) [ContractStartDate], CONVERT(VARCHAR(10), C.ENDDATE, 120) [ContractEndDate], C.BUDGET [ContractBudget], RTRIM(C.CONTACTID) [ContactId],\r\n                            C.PROJID [ProjectId], C.RETENTION [Retention], C.CUTOFF [Cutoff], C.CONSTATUS [ContractStatus], C.ESTCOST [Estcost], C.ESTREV [Estrev],\r\n                            C.CONDESC [ContractDesc], C.APPROVEDVO [ApprovedVO], C.UNAPPROVEDVO [UnapprovedVO],P.BORGID [OrgId]\r\n                            FROM [CONTRACTS] C\r\n                            INNER JOIN PROJECTS P on P.PROJID=C.PROJID";
		text2 = text + " " + text2;
		text2 += " ORDER BY [CONTRID] OFFSET @SkipRows ROWS\r\n                            FETCH NEXT 500 ROWS ONLY";
		DataSet dataSet = DatabaseAdapter.GetDataSet(text2, parms, shortNameFromClaim);
		long totalCount = long.Parse(dataSet.Tables[0].Rows[0]["TotalCount"].ToString());
		List<ContractDetails> contractDetails = Infrastructure.DataTableToList<ContractDetails>(dataSet.Tables[1]);
		GetAllContract getAllContract = new GetAllContract();
		getAllContract.TotalCount = totalCount;
		getAllContract.contractDetails = contractDetails;
		getAllContract.SkipRows = SkipRows;
		return getAllContract;
	}

	[Route("api/MasterData/GetAssets")]
	[HttpGet]
	public List<Assets> GetAssets(DateTime? LastModified)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "MasterData", "GetAssets");
		object[] parms = new object[4] { "@OrgId", orgIdFromClaim, "@LastModified", LastModified };
		string text = "Select AssetID, BorgID, AssetNumber, AssetName, AssetPDate, AssetPPrice, AssetInitAllow, AssetDepMethod, \r\n            AssetPeriod, AssetBookValue, AssetAccumDep, AssetMarketValue, AssetLastPostDate,AssetLifeHours, AssetHrsToDate, AssetDepCode,\r\n            AssetAlloc, AssetOppCode, AssetOppAlloc, AssetDepProg, AssetSalvage, AssetDepTM, AssetAdd, AssetSale, AssetRevalu, ToJoinAsset,\r\n            AssetLocation, AssetContact, AssetCategory, AssetAllocDiv, Usage, AssetStatus, AssetSellDate, AssetSellAmount, ASSETTAXDEPPERCS,\r\n            ASSETTAXDEPTYPE, ASSETTAXYEARS, ASSETTAXPPRICE, ASSETISIFRS, LASTDEPTM, ASSETSPLIT, INSURANCEVALUE, ASSETHRSTODATEPREV,\r\n            BOOKVALUELESSSALVAGE, LOGUSERID, LOGDATETIME\r\n            From ASSETS\r\n            Where BORGID=@OrgId\r\n            ";
		if (LastModified.HasValue)
		{
			text += " AND  ISNULL(LogDateTime,GETDATE()) >= @LastModified ";
		}
		DataTable table = DatabaseAdapter.GetTable(text, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<Assets>(table);
	}

	[Route("api/MasterData/CreatePlant")]
	[HttpPost]
	public PostResult CreatePlant(Plant plantRequest)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Plant plant = Infrastructure.HtmlEncodeClass(plantRequest);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "MasterData", "CreatePlant");
		PostResult postResult = new PostResult();
		postResult.Reference = "";
		postResult.creationErrors = new List<InsertErrors>();
		object[] parms = new object[74]
		{
			"@OrgId", orgIdFromClaim, "@UserId", valueFromClaim, "@plantNo", plant.plantNo, "@plantName", plant.plantName, "@plantRegNo", plant.plantRegNo,
			"@plantChassisNo", plant.plantChassisNo, "@plantEngineNo", plant.plantEngineNo, "@purchaseDate", plant.purchaseDate, "@purchasePrice", plant.purchasePrice, "@operatorName", plant.operatorName,
			"@plantLocation", plant.plantLocation, "@divisionId", plant.divisionId, "@plantCategoryCode", plant.plantCategoryCode, "@userField1", plant.userField1, "@userField2", plant.userField2,
			"@userField3", plant.userField3, "@userField4", plant.userField4, "@userField5", plant.userField5, "@userField6", plant.userField6, "@userField7", plant.userField7,
			"@userField8", plant.userField8, "@userField9", plant.userField9, "@userField10", plant.userField10, "@userField11", plant.userField11, "@userField12", plant.userField12,
			"@userField13", plant.userField13, "@userField14", plant.userField14, "@userField15", plant.userField15, "@userField16", plant.userField16, "@userField17", plant.userField17,
			"@userField18", plant.userField18, "@userField19", plant.userField19, "@userField20", plant.userField20, "@userField21", plant.userField21, "@minConsumption", plant.minConsumption,
			"@maxConsumption", plant.maxConsumption, "@fuelCapacity", plant.fuelCapacity
		};
		string sql = "\r\n                DECLARE @ErrTbl TABLE (RowNumber INT, RowError NVARCHAR(100))\r\n                DECLARE @CatID INT\r\n                DECLARE @PlantID INT\r\n\r\n                IF @plantNo IS NULL OR RTRIM(@plantNo) = ''\r\n                BEGIN\r\n                    INSERT INTO @ErrTbl (RowNumber, RowError)\r\n                    VALUES (-1, 'plantNo is mandatory')\r\n                END\r\n\r\n                IF @plantName IS NULL OR RTRIM(@plantName) = ''\r\n                BEGIN\r\n                    INSERT INTO @ErrTbl (RowNumber, RowError)\r\n                    VALUES (-1, 'plantName is mandatory')\r\n                END\r\n\r\n                IF @divisionId IS NULL\r\n                BEGIN\r\n                    INSERT INTO @ErrTbl (RowNumber, RowError)\r\n                    VALUES (-1, 'divisionId is mandatory')\r\n                END\r\n\r\n                IF @plantCategoryCode IS NULL OR RTRIM(@plantCategoryCode) = ''\r\n                BEGIN\r\n                    INSERT INTO @ErrTbl (RowNumber, RowError)\r\n                    VALUES (-1, 'plantCategoryCode is mandatory')\r\n                END\r\n\r\n                IF EXISTS (SELECT PeNumber FROM PLANTANDEQ WHERE RTRIM(PeNumber) = RTRIM(@plantNo) AND BORGID = @OrgId)\r\n                BEGIN\r\n                    INSERT INTO @ErrTbl (RowNumber, RowError)\r\n                    VALUES (-1, 'Supplied plant number already exists.')\r\n                END\r\n\r\n                IF NOT EXISTS (SELECT DivID FROM DIVISIONS WHERE DivID = @divisionId AND BorgID = @OrgId AND DivStatus = 0)\r\n                BEGIN\r\n                    INSERT INTO @ErrTbl (RowNumber, RowError)\r\n                    VALUES (-1, 'Invalid division ID.')\r\n                END\r\n\r\n                SELECT @CatID = CatID \r\n                FROM PLANTCATEGORIES \r\n                WHERE RTRIM(CatNumber) = RTRIM(@plantCategoryCode)\r\n\r\n                IF @CatID IS NULL\r\n                BEGIN\r\n                    INSERT INTO @ErrTbl (RowNumber, RowError)\r\n                    VALUES (-1, 'Invalid plant category code.')\r\n                END\r\n\r\n                IF (SELECT COUNT(*) FROM @ErrTbl WHERE RowError <> '') = 0\r\n                BEGIN\r\n                    SET NOCOUNT ON\r\n\r\n                    INSERT INTO PLANTANDEQ (\r\n                        BorgID, PeNumber, PeName, PeRegNo, PeChassis, PeEngine, \r\n                        PePurchased, PePPrice, PeOPerator, PeLocation, \r\n                        TOJOINP, DivID, CatID,\r\n                        PeUser1, PeUser2, PeUser3, PeUser4, PeUser5,\r\n                        PeUser6, PeUser7, PeUser8, PeUser9, PeUser10,\r\n                        PeUser11, PeUser12, PeUser13, PeUser14, PeUser15,\r\n                        PeUser16, PeUser17, PeUser18, PeUser19, PeUser20,\r\n                        PeUser21,\r\n                        FUELCONSUMPTIONMIN, FUELCONSUMPTIONMAX, FUELCAPASITY,\r\n                        LOGUSERID, LOGDATETIME\r\n                    )\r\n                    VALUES (\r\n                        @OrgId, @plantNo, @plantName, @plantRegNo, @plantChassisNo, @plantEngineNo,\r\n                        @purchaseDate, @purchasePrice, @operatorName, @plantLocation,\r\n                        10, @divisionId, @CatID,\r\n                        @userField1, @userField2, @userField3, @userField4, @userField5,\r\n                        @userField6, @userField7, @userField8, @userField9, @userField10,\r\n                        @userField11, @userField12, @userField13, @userField14, @userField15,\r\n                        @userField16, @userField17, @userField18, @userField19, @userField20,\r\n                        @userField21,\r\n                        @minConsumption, @maxConsumption, @fuelCapacity,\r\n                        @UserId, GETDATE()\r\n                    )\r\n\r\n                    SET NOCOUNT OFF\r\n                    SELECT @plantNo AS Reference\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    SELECT NULL AS Reference\r\n                    SELECT * FROM @ErrTbl WHERE RowError <> ''\r\n                END";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql, parms, shortNameFromClaim);
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		postResult.Reference = dataRow["Reference"].ToString();
		if (dataSet.Tables.Count == 2)
		{
			postResult.creationErrors = Infrastructure.DataTableToList<InsertErrors>(dataSet.Tables[1]);
		}
		else
		{
			Infrastructure.CreateLogEntry(User.Identity, "Created Plant " + plant.plantNo);
		}
		return postResult;
	}
}
