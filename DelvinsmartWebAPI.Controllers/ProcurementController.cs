using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DelvinsmartWebAPI.Data;
using DelvinsmartWebAPI.Extensions;
using DelvinsmartWebAPI.Models.Generic;
using DelvinsmartWebAPI.Models.Procurement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DelvinsmartWebAPI.Controllers;

[Authorize]
[ApiController]
[Produces("application/json", new string[] { })]
public class ProcurementController : Controller
{
	[Route("api/Procurement/GetOrderList")]
	[HttpGet]
	public Orders GetOrderList(DateTime? LastChanged, long SkipRows = 0L, string SuppCode = "")
	{
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Procurement", "GetProcurementData");
		object[] parms = new object[10] { "@OrgId", orgIdFromClaim, "@SkipRows", SkipRows, "@LastChanged", LastChanged, "@SuppCode", SuppCode, "@UserId", valueFromClaim };
		string text = "SELECT COUNT(*) TotalCount FROM ORD O\r\n                            INNER JOIN SUPPLIERS S ON S.SUPPID = O.SUPPID \r\n                            WHERE BORGID = @OrgId AND O.ORDSTATUSID = 274 ";
		string text2 = "SELECT O.[ORDID] [OrdId] ,O.[ORDNUMBER] [OrdNumber],O.[LASTCHANGE] [LastChange],O.[RECTYPE] [RecType],O.[SHORTDESCR] [ShortDesc],\r\n                            S.[SUPPCODE] [SuppCode],S.[SUPPNAME] [SuppName],ISNULL(O.[QuoteNo],'') QuoteNo\r\n                            FROM ORD O\r\n                            INNER JOIN SUPPLIERS S ON S.SUPPID = O.SUPPID \r\n                            WHERE BORGID = @OrgId AND O.ORDSTATUSID = 274 ";
		if (LastChanged.HasValue)
		{
			text2 += " AND O.[LASTCHANGE] > @LastChanged ";
			text += " AND O.[LASTCHANGE] > @LastChanged ";
		}
		if (SuppCode != "")
		{
			text2 += " AND  S.[SUPPCODE] = @SuppCode ";
			text += " AND  S.[SUPPCODE] = @SuppCode ";
		}
		text2 = text + " " + text2;
		text2 += " ORDER BY O.[ORDID] OFFSET @SkipRows ROWS\r\n                            FETCH NEXT 100 ROWS ONLY";
		DataSet dataSet = DatabaseAdapter.GetDataSet(text2, parms, shortNameFromClaim);
		long totalCount = long.Parse(dataSet.Tables[0].Rows[0]["TotalCount"].ToString());
		List<OrderList> orderList = Infrastructure.DataTableToList<OrderList>(dataSet.Tables[1]);
		Orders orders = new Orders();
		orders.TotalCount = totalCount;
		orders.orderList = orderList;
		orders.SkipRows = SkipRows;
		return orders;
	}

	[Route("api/Procurement/GetOrderDetails/{OrdId}")]
	[HttpGet]
	public OrderDetail GetOrderDetails(long OrdId)
	{
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Procurement", "GetProcurementData");
		object[] parms = new object[6] { "@OrgId", orgIdFromClaim, "@OrdId", OrdId, "@UserId", valueFromClaim };
		string sql = "SELECT O.ORDNUMBER [OrdNumber], O.CREATEDATE [CreateDate], O.ORDSTATUSDATE [OrdStatusDate],RTRIM(U.USERNAME) [UserName],O.LASTCHANGE [LastChange],RTRIM(ISNULL(LU.USERNAME,''))  [LastChangeUserName],\r\n                            CASE O.ORDSTATUSID WHEN 274 THEN 'PO Ready' WHEN 500 THEN 'Change Order Process' ELSE 'Unknown' END [Status],O.SHORTDESCR ShortDesc,\r\n                            (SELECT TOP 1 TERMNAME FROM TERMS T WHERE T.TERM = O.TERM)  Terms, \r\n                            (SELECT COUNT(*) FROM ORDHISTORY OH WHERE OH.ORDID LIKE '' + CAST(O.ORDID AS NVARCHAR(10)) + '-%' AND OH.BORGID = O.BORGID) AmendmentCount,\r\n                            RTRIM(S.SUPPCODE) [SuppCode], S.SUPPNAME [SuppName], \r\n                            O.CURRENCY [CurrencyCode],C.CURRNAME [CurrencyName], C.DECIMALS [CurrencyDecimals], C.MAJORDENOM [CurrencyMajor], C.MINORDENOM [CurrencyMinor], \r\n                            O.RECTYPE [RecType],  R.REQNUMBER [ReqNumber], R.REQSUBJECT [ReqSubject], R.REQUIREDBY [RequiredByDate],RTRIM(RU.USERNAME) [ReqOrigUser], R.INFO ReqNotes,\r\n                            ISNULL(O.[QuoteNo],'') QuoteNo\r\n                            FROM ORD O\r\n                            LEFT JOIN SUPPLIERS S ON S.SUPPID = O.SUPPID\r\n                            LEFT JOIN REQ R ON O.REQID = R.REQID \r\n                            LEFT JOIN CURRENCIES C ON O.CURRENCY = C.CURRCODE\r\n                            LEFT JOIN USERS U ON U.USERID = O.USERID\r\n                            LEFT JOIN USERS LU ON LU.USERID = O.LASTCHANGEBY\r\n                            LEFT JOIN USERS RU ON RU.USERID = R.ORIGUSERID\r\n                            WHERE O.ORDSTATUSID = 274 AND O.ORDID = @OrdId AND O.BORGID = @OrgId \r\n\r\n                            SELECT OI.LINENUMBER [LineNumber], OI.ITEMDESCRIPTION [ItemDesc],  OI.UOM [Uom], OI.QTY [Qty] ,OI.PRICE [Rate],OI.VATPERC [VatPerc] ,OI.DISCOUNT [Discount],\r\n\t                        OI.VATAMOUNT [VatAmount],OI.TERMS [Terms],WHT.CODE [WHTCode],WHT.RATE1 [WHTRate],OI.[WHTAMOUNT] [WHTAmount], \r\n\t                        RTRIM(OI.ALLOCATION) [Allocation],\r\n\t                        CONTR.CONTRNUMBER [ContractNumber], CONTR.CONTRNAME [ContractName],\r\n\t                        DIV.DIVCODE [DivisionCode],RTRIM(DIV.DivName) [DivisionName], DIV.IsWorkshop [DivIsWorkshop],\r\n\t                        NULLIF(OI.PENUMBER,'-1') [PlantNumber],RTRIM(PE.PeName) [PlantName],\r\n\t                        STK.StkStore [StockStore], STK.StkCode [StockCode], STK.StkBin [StockBin],\r\n\t                        CASE CATORTENDITEM WHEN 1 THEN CAT.STKCODE WHEN 0 THEN CAT0.STKCODE ELSE '' END [CatalogCode], \r\n\t\t\t\t\t\t\tCASE CATORTENDITEM WHEN 1 THEN CAT.PARTNO WHEN 0 THEN CAT0.PARTNO ELSE '' END [CatalogPartNo],\t\r\n\t                        RTRIM(OI.BUYERPARTNUMBER) [BuyerPartNumber],RTRIM(OI.PARTNUMBER) [PartNumber],RTRIM(OI.PARTNUMBEREXT) [PartNumberExt],\r\n\t                        RTRIM(ACT.ActNumber) [ActNumber],RTRIM(ACT.ActName) [ActName],RTRIM(LC.LedgerCode) [LedgerCode],RTRIM(LC.LedgerName) [LedgerName],\r\n\t                        OI.RESOURCECODE [ResourceCode],OI.INSTRUCTIONS [Instructions]\r\n                            FROM ORDITEMS OI\r\n                            INNER JOIN ORD O ON OI.ORDID = O.ORDID\r\n\t                        LEFT JOIN ACTIVITIES ACT ON OI.ACTID = ACT.ActID\r\n\t                        LEFT JOIN DIVISIONS DIV ON OI.DIVISIONID = DIV.DIVID\r\n\t                        LEFT JOIN CONTRACTS CONTR ON OI.CONTRACTID = CONTR.CONTRID\r\n\t                        LEFT JOIN INVENTORY STK ON OI.STOCKID = STK.STKID\r\n\t                        LEFT JOIN LEDGERCODES LC ON OI.GLCODEID = LC.LedgerID \r\n\t                        LEFT JOIN PLANTANDEQ PE ON OI.PENUMBER = PE.PENUMBER \r\n\t                        LEFT JOIN CATALOGS CAT ON OI.ITEMID = CAT.CATITEMID AND OI.CATORTENDITEM = 1\r\n\t\t\t\t\t\t\tLEFT JOIN CATALOGS CAT0 ON OI.CATID = CAT0.CATITEMID AND OI.CATORTENDITEM = 0\r\n\t                        LEFT JOIN TAXWHT WHT ON WHT.WHTID = OI.WHTID\r\n                            WHERE OI.ITEMSTATUSID = 274 AND OI.ORDID = @OrdId AND O.BORGID = @OrgId  ";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql, parms, shortNameFromClaim);
		OrderDetail orderDetail = new OrderDetail();
		if (dataSet.Tables[0].Rows.Count != 0)
		{
			orderDetail = Infrastructure.DataRowToObject<OrderDetail>(dataSet.Tables[0].Rows[0]);
		}
		List<OrderLines> orderLines = Infrastructure.DataTableToList<OrderLines>(dataSet.Tables[1]);
		orderDetail.orderLines = orderLines;
		return orderDetail;
	}

	[Route("api/Procurement/GetCatalogItems")]
	[HttpGet]
	public List<CatalogItem> GetCatalogItems(string LastEdited, string CatalogCode = "", string CatalogName = "", string MaterialGroup = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Procurement", "GetProcurementData");
		object[] parms = new object[12]
		{
			"@CatalogCode", CatalogCode, "@CatalogName", CatalogName, "@MaterialGroup", MaterialGroup, "@LastEdited", LastEdited, "@OrgId", orgIdFromClaim,
			"@UserId", valueFromClaim
		};
		string text = " SELECT CATALOGS.[CATITEMID] [CatalogItemId],RTRIM(CATALOGS.[STKCODE]) [CatalogCode],RTRIM(CATALOGS.[DESCR]) [CatalogName],CATALOGS.[DEFAULTPRICE] [DefaultPrice],RTRIM(CATALOGS.[DEFAULTPRICECURR]) [DefaultPriceCurrency]\r\n\t\t\t\t\t\t   ,RTRIM(CATALOGS.[SUPPCODE]) [SupplierCode],CATALOGS.[MINORDER] [MinimumOrder],CATALOGS.[MAXORDER] [MaximumOrder],CATALOGS.[LOTSIZE] [LotSize] ,CATALOGS.[LEADTIME] [LeadTime],CATALOGS.[MATGROUP] [MaterialGroup]\r\n\t\t\t\t\t\t   ,CATALOGS.[RESOURCECODE] [ResourceCode] ,CATALOGS.[OBSOLETE] [Obsolete],RTRIM(CATALOGS.[UOM]) [Unit],RTRIM(CATALOGS.[LEDGERCODE]) [LedgerCode],CATALOGS.[DISCOUNT] [Discount],RTRIM(CATALOGS.[PARTNO]) [PartNumber]\r\n\t\t\t\t\t\t   ,RTRIM(CATALOGS.[STOCKCODE]) [StockCode]\r\n\t\t\t\t\t\t   FROM [CATALOGS]\r\n\t\t\t\t\t\t   WHERE [STKCODE] LIKE '%' + ISNULL(NULLIF(@CatalogCode,''),[STKCODE]) + '%' AND\r\n\t\t\t\t\t\t   [DESCR] LIKE '%' + ISNULL(NULLIF(@CatalogName,''),[DESCR]) + '%' AND \r\n\t\t\t\t\t\t   isnull(Logdatetime,convert(datetime,'01/01/2000',103)) >= case when @LastEdited is null then convert(datetime,'01/01/2000',103) else convert(datetime,@LastEdited,103) end ";
		if (MaterialGroup != "")
		{
			text += "AND CATALOGS.[MATGROUP] = @MaterialGroup ";
		}
		text += "ORDER BY [STKCODE] ";
		DataTable table = DatabaseAdapter.GetTable(text, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<CatalogItem>(table);
	}

	[Route("api/Procurement/GetDeliveryAddresses")]
	[HttpGet]
	public List<DeliveryAddress> GetDeliveryAddresses(string DeliveryName = "")
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Procurement", "GetProcurementData");
		object[] parms = new object[6] { "@DeliveryName", DeliveryName, "@OrgId", orgIdFromClaim, "@UserId", valueFromClaim };
		string sql = " SELECT SA.SHIPTOID [DeliveryId],CA.[CONAME1] DeliveryName,CA.[ADDR1] [Addr1],CA.[ADDR2] [Addr2],CA.[ADDR3] [Addr3],CA.[ADDR4] [Addr3],\r\n\t                            CA.ADDR5 [Addr5],CA.[CITY] [City],CA.[PROVINCE] [Province],CA.[PCODE] [PostalCode] \r\n\t                            FROM [SHIPTOADDRESSES] SA\r\n\t                            INNER JOIN [COMPADDRESSES] CA ON CA.ADDRID = SA.ADDRID\r\n                                LEFT OUTER JOIN BORGDELADDR ON SA.[SHIPTOID] = BORGDELADDR.[SHIPTOID]\r\n                                LEFT OUTER JOIN USERS ON BORGDELADDR.BORGID = USERS.HOMEORGID\r\n                                WHERE CA.[ISSUPPLIER] = 0 AND CA.[CONAME1] LIKE '%' + ISNULL(NULLIF(@DeliveryName,''),CA.[CONAME1]) + '%' AND\r\n                                BORGDELADDR.BORGID = @OrgId AND USERS.UserID = @UserId\r\n\t                            ORDER BY CA.[CONAME1] ";
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		return Infrastructure.DataTableToList<DeliveryAddress>(table);
	}

	[Route("api/Procurement/CreateRequisition")]
	[HttpPost]
	public RequisitionResult CreateRequisition([FromBody] RequisitionDetail requisitionDetailDTO)
	{
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		string valueFromClaim2 = Infrastructure.GetValueFromClaim(User.Identity, "EID");
		RequisitionDetail requisitionDetail = Infrastructure.HtmlEncodeClass(requisitionDetailDTO);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Procurement", "CreateRequisition");
		string tableName = "WAREQ";
		string createScript = "CREATE TABLE ### ( \r\n                        [RowNumber] [int] IDENTITY(1,1),\r\n\t                    [LedgerCode] CHAR(10),\r\n\t                    [ContractCode] CHAR(10),\r\n\t                    [ActivityCode] CHAR(10),\r\n\t                    [DivisionCode] CHAR(10),\r\n\t                    [PlantCode] CHAR(10),\r\n\t                    [StockStore] CHAR(10),\r\n\t\t\t\t\t\t[StockCode] CHAR(20),\r\n\t\t\t\t\t\t[Quantity] DECIMAL(18,4),\r\n\t\t\t\t\t\t[Rate] DECIMAL(18,4),\r\n                        [DiscountPercentage] DECIMAL(18,4),\r\n\t\t\t\t\t\t[ItemDescription] CHAR(255),\r\n\t\t\t\t\t\t[Unit] NVARCHAR(25),\r\n\t\t\t\t\t\t[VatType] NVARCHAR(100),\r\n                        [Terms] NVARCHAR(250),\r\n                        [Instructions] NVARCHAR(250),\r\n\t\t\t\t\t\t[CATORTENDITEM] INT,\r\n\t                    [CatalogItemId] INT,\r\n                        [DeliveryId] INT,\r\n                        [ResourceCode] NVARCHAR(20),\r\n\t\t\t\t\t\t[TENDERPRICE] Money,\r\n\t\t\t\t\t\t[SupplierCode] NVARCHAR(10)\r\n                    )";
		tableName = Infrastructure.CreateTempTable(tableName, shortNameFromClaim, valueFromClaim, createScript);
		List<RequisitionLine> requisitionLines = requisitionDetail.requisitionLines;
		string sql = "INSERT INTO " + tableName + " \r\n                            (\r\n\t\t\t\t\t\t\t\t[LedgerCode], [ContractCode], [ActivityCode], [DivisionCode], [PlantCode], \r\n\t\t\t\t\t\t\t\t[StockStore], [StockCode], [Quantity], [Rate], [DiscountPercentage], \r\n\t\t\t\t\t\t\t\t[ItemDescription], [Unit], [VatType], [Terms], [Instructions], \r\n\t\t\t\t\t\t\t\t[CATORTENDITEM], [CatalogItemId], [DeliveryId], [ResourceCode], [TENDERPRICE], [SupplierCode]\r\n\t\t\t\t\t\t\t) \r\n                            VALUES  \r\n                            (\r\n\t\t\t\t\t\t\t\t@LedgerCode, @ContractCode, @ActivityCode, @DivisionCode, @PlantCode, \r\n\t\t\t\t\t\t\t\t@StockStore, @StockCode, @Quantity, @Rate, @DiscountPercentage, \r\n\t\t\t\t\t\t\t\t@ItemDescription, @Unit, @VatType, @Terms, @Instructions, \r\n\t\t\t\t\t\t\t\tcase when isnull(@CatalogItemId, -1) = -1 then -1 else 0 end, @CatalogItemId, @DeliveryId, @ResourceCode, null, ISNULL(@SupplierCode, '')\r\n\t\t\t\t\t\t\t) ";
		foreach (RequisitionLine item in requisitionLines)
		{
			object[] parms = new object[38]
			{
				"@LedgerCode", item.LedgerCode, "@ContractCode", item.ContractCode, "@ActivityCode", item.ActivityCode, "@DivisionCode", item.DivisionCode, "@PlantCode", item.PlantCode,
				"@StockStore", item.StockStore, "@StockCode", item.StockCode, "@Quantity", item.Quantity, "@Rate", item.Rate, "@DiscountPercentage", item.DiscountPercentage,
				"@ItemDescription", item.ItemDescription, "@Unit", item.Unit, "@VatType", item.VatType, "@Terms", item.Terms, "@Instructions", item.Instructions,
				"@CatalogItemId", item.CatalogItemId, "@DeliveryId", item.DeliveryId, "@ResourceCode", item.ResourceCode, "@SupplierCode", item.SupplierCode
			};
			DatabaseAdapter.ExecuteNonQuery(sql, parms, "TEMP");
		}
		object[] parms2 = new object[26]
		{
			"@BOrgId",
			orgIdFromClaim,
			"@UserID",
			valueFromClaim,
			"@EID",
			valueFromClaim2,
			"@Currency",
			requisitionDetail.Currency,
			"@ExchangeRate",
			requisitionDetail.ExchangeRate,
			"@RequiredBy",
			requisitionDetail.Requiredby,
			"@QuoteNo",
			requisitionDetail.QuoteNo,
			"@TermsCode",
			requisitionDetail.TermsCode,
			"@ReqSubject",
			requisitionDetail.RequisitionSubject,
			"@ReqShortDesc",
			requisitionDetail.ShortDescription,
			"@ReqInfo",
			requisitionDetail.Info,
			"@RequisitionType",
			string.IsNullOrWhiteSpace(requisitionDetail.RequisitionType) ? "STD" : requisitionDetail.RequisitionType,
			"@ReconcilationOrder",
			requisitionDetail.ReconcilationOrder
		};
		string sql2 = " DECLARE @ErrTbl TABLE (RowNumber INT, RowError NVARCHAR(100))\r\n\r\n\t\t\t\t\t\t\t\tdeclare @hasResoureCode bit \r\n\t\t\t\t\t\t\t\tset @hasResoureCode = 0\r\n\t\t\t\t\t\t\t\tIF EXISTS (\r\n\t\t\t\t\t\t\t\t\tSELECT top 1 WR.RESOURCECODE\r\n\t\t\t\t\t\t\t\t\tFROM [BSBS_TEMP].[dbo].[" + tableName + "] WR\r\n\t\t\t\t\t\t\t\t\tWHERE isnull(WR.RESOURCECODE, '') <> ''\r\n\t\t\t\t\t\t\t\t)\r\n\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\tset @hasResoureCode = 1\r\n\t\t\t\t\t\t\t\tEND\r\n\r\n\t\t\t\t\t\t\t\tIF NOT EXISTS (SELECT CURRCODE FROM CURRENCIES WHERE CURRCODE = @Currency) \r\n\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\tINSERT INTO @ErrTbl (RowNumber, RowError) VALUES (-1, 'Invalid Currency')\r\n\t\t\t\t\t\t\t\tEND\r\n\r\n\t\t\t\t\t\t\t\tIF NOT EXISTS (SELECT TERM FROM TERMS WHERE TERMS.TERM = @TermsCode) \r\n\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\tINSERT INTO @ErrTbl (RowNumber, RowError) VALUES (-1, 'Invalid Terms Code')\r\n\t\t\t\t\t\t\t\tEND\r\n\t\t\t\t\t\t\t\t\r\n\t\t\t\t\t\t\t\tIF @RequisitionType NOT IN ('STD','SC','CO')\r\n\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\tINSERT INTO @ErrTbl (RowNumber, RowError) VALUES (-1, 'An invalid requisition type has been used, supported values are STD, SC or CO.')\r\n\t\t\t\t\t\t\t\tEND\r\n\r\n\t\t\t\t\t\t\t\tIF @RequisitionType = 'CO'\r\n\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\tIF NOT EXISTS(SELECT OrderNo FROM SUBCRECONS WHERE OrgID = @BOrgId AND RTRIM(OrderNo) = @ReconcilationOrder AND LPosted = 0)\r\n\t\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\t\tINSERT INTO @ErrTbl (RowNumber, RowError) VALUES (-1, 'The supplied reconciliation order number is not linked to an active Subcontractor reconciliation.')\r\n\t\t\t\t\t\t\t\t\tEND\r\n\t\t\t\t\t\t\t\tEND\r\n\r\n\r\n\t\t\t\t\t\t\t\tINSERT INTO @ErrTbl (RowNumber, RowError)\r\n\t\t\t\t\t\t\t\tSELECT WR.[RowNumber],'The supplied supplier code is not an active creditor.' \r\n\t\t\t\t\t\t\t\tFROM [BSBS_TEMP].[dbo].[" + tableName + "] WR\r\n\t\t\t\t\t\t\t\tWHERE @RequisitionType IN ('STD', '')\r\n\t\t\t\t\t\t\t\tAND NOT EXISTS \r\n\t\t\t\t\t\t\t\t\t(SELECT CredNumber FROM CREDITORS WHERE CredNumber = WR.SupplierCode AND CredStatus = 0)\r\n\t\t\t\t\r\n\r\n\t\t\t\t\t\t\t\tINSERT INTO @ErrTbl (RowNumber, RowError)\r\n\t\t\t\t\t\t\t\tSELECT WR.[RowNumber],'The supplied supplier code is not an active subcontractor.'\r\n\t\t\t\t\t\t\t\tFROM [BSBS_TEMP].[dbo].[" + tableName + "] WR\r\n\t\t\t\t\t\t\t\tWHERE @RequisitionType = 'SC'\r\n\t\t\t\t\t\t\t\tAND NOT EXISTS \r\n\t\t\t\t\t\t\t\t\t(SELECT SubNumber FROM SUBCONTRACTORS WHERE SubNumber = WR.SupplierCode AND SubStatus = 0)\r\n\t\t\t\t\t\t\r\n\r\n\t\t\t\t\t\t\t\tINSERT INTO @ErrTbl (RowNumber, RowError)\r\n\t\t\t\t\t\t\t\tSELECT WR.[RowNumber],'The supplied supplier code does not match the linked Subcontractor Reconciliation'\r\n\t\t\t\t\t\t\t\tFROM [BSBS_TEMP].[dbo].[" + tableName + "] WR\r\n\t\t\t\t\t\t\t\tWHERE @RequisitionType = 'CO'\r\n\t\t\t\t\t\t\t\tAND NOT EXISTS\r\n\t\t\t\t\t\t\t\t\t(SELECT SubNumber FROM SUBCONTRACTORS WHERE SubNumber = WR.SupplierCode AND SubID IN (SELECT SubConNumber FROM SUBCRECONS WHERE RTRIM(OrderNo) = @ReconcilationOrder))\r\n\r\n\r\n\t\t\t\t\t\t\t\tINSERT INTO @ErrTbl (RowNumber, RowError)\r\n\t\t\t\t\t\t\t\tSELECT WR.[RowNumber], 'Both Catalog and Candy Item on row' [ErrorText]\r\n\t\t\t\t\t\t\t\tFROM [BSBS_TEMP].[dbo].[" + tableName + "] WR\r\n\t\t\t\t\t\t\t\tWHERE isnull(WR.CATALOGITEMID, -1) <> -1\r\n\t\t\t\t\t\t\t\t\tand isnull(WR.RESOURCECODE, '') <> ''\r\n\r\n\t\t\t\t\t\t\t\tIF @hasResoureCode = 1\r\n\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\tIF EXISTS (\r\n\t\t\t\t\t\t\t\t\t\tSELECT count(TENDERITEMS.ITEMID) IDMATCHES\r\n\t\t\t\t\t\t\t\t\t\tFROM [BSBS_TEMP].[dbo].[" + tableName + "] REQITEMS\r\n\t\t\t\t\t\t\t\t\t\tLEFT OUTER JOIN ACTIVITIES on REQITEMS.ACTIVITYCODE = ACTIVITIES.ACTNUMBER\r\n\t\t\t\t\t\t\t\t\t\tLEFT JOIN CONTRACTS ON REQITEMS.[ContractCode] = CONTRACTS.[CONTRNUMBER]\r\n\t\t\t\t\t\t\t\t\t\tLEFT OUTER JOIN TENDERITEMS \r\n\t\t\t\t\t\t\t\t\t\t\tON TENDERITEMS.RESCODE = REQITEMS.RESOURCECODE \r\n\t\t\t\t\t\t\t\t\t\t\tAND TENDERITEMS.CONTRACT = CONTRACTS.CONTRID \r\n\t\t\t\t\t\t\t\t\t\t\tAND rtrim(isnull(TENDERITEMS.ACTNUMBER, '')) = rtrim(ACTIVITIES.ACTNUMBER)\r\n\t\t\t\t\t\t\t\t\t\twhere isnull(REQITEMS.RESOURCECODE, '') <> ''\r\n\t\t\t\t\t\t\t\t\t\tGROUP BY TENDERITEMS.RESCODE\r\n\t\t\t\t\t\t\t\t\t\tHAVING COUNT(TENDERITEMS.ITEMID) = 0\r\n\t\t\t\t\t\t\t\t\t)\r\n\t\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\t\tINSERT INTO @ErrTbl (RowNumber, RowError) VALUES (-1, 'Resource Code not found, or links to multiple records')\r\n\t\t\t\t\t\t\t\t\tEND\r\n\t\t\t\t\t\t\t\t\tELSE\r\n\t\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\t\t/*UPDATE REQITEMS.RESOURCECODE, REQITEMS.CATALOGITEMID, REQITEMS.CATORTENDITEM, REQITEMS.TENDERPRICE*/\r\n\t\t\t\t\t\t\t\t\t\tUPDATE [BSBS_TEMP].[dbo].[" + tableName + "] \r\n\t\t\t\t\t\t\t\t\t\t\tSET RESOURCECODE = isnull(TENDERITEMS.RESCODE, ''),\r\n\t\t\t\t\t\t\t\t\t\t\tCATORTENDITEM = 1,\r\n\t\t\t\t\t\t\t\t\t\t\tCATALOGITEMID = TENDERITEMS.ITEMID,\r\n\t\t\t\t\t\t\t\t\t\t\tTENDERPRICE = case when @Currency = rtrim(TENDERITEMS.CURRENCY) then null else TENDERITEMS.RATE end\r\n\t\t\t\t\t\t\t\t\t\tFROM [BSBS_TEMP].[dbo].[" + tableName + "] REQITEMS\r\n\t\t\t\t\t\t\t\t\t\tLEFT OUTER JOIN ACTIVITIES on REQITEMS.ACTIVITYCODE = ACTIVITIES.ACTNUMBER\r\n\t\t\t\t\t\t\t\t\t\tLEFT JOIN CONTRACTS ON REQITEMS.[ContractCode] = CONTRACTS.[CONTRNUMBER]\r\n\t\t\t\t\t\t\t\t\t\tLEFT OUTER JOIN TENDERITEMS \r\n\t\t\t\t\t\t\t\t\t\t\tON TENDERITEMS.RESCODE = REQITEMS.RESOURCECODE \r\n\t\t\t\t\t\t\t\t\t\t\tAND TENDERITEMS.CONTRACT = CONTRACTS.CONTRID \r\n\t\t\t\t\t\t\t\t\t\t\tAND rtrim(isnull(TENDERITEMS.ACTNUMBER, '')) = rtrim(ACTIVITIES.ACTNUMBER)\r\n\t\t\t\t\t\t\t\t\t\twhere isnull(REQITEMS.RESOURCECODE, '') <> ''\r\n\r\n\t\t\t\t\t\t\t\t\t\t/*UPDATE REQITEMS LEDGERCODE WHEN BORGS.LOCKGLONCANDYITEM = 1*/\r\n\t\t\t\t\t\t\t\t\t\tUPDATE [BSBS_TEMP].[dbo].[" + tableName + "] \r\n\t\t\t\t\t\t\t\t\t\t\tSET LedgerCode = isnull(LEDGERCODES.LEDGERCODE, '')\r\n\t\t\t\t\t\t\t\t\t\tFROM [BSBS_TEMP].[dbo].[" + tableName + "] REQITEMS\r\n\t\t\t\t\t\t\t\t\t\tINNER JOIN BORGS on BORGS.BORGID = @BOrgId AND BORGS.LOCKGLONCANDYITEM = 1\r\n\t\t\t\t\t\t\t\t\t\tINNER JOIN TENDERITEMS on TENDERITEMS.ITEMID = REQITEMS.CATALOGITEMID AND REQITEMS.CATORTENDITEM = 1 \r\n\t\t\t\t\t\t\t\t\t\tLEFT OUTER JOIN LEDGERCODES on TENDERITEMS.LEDGERCODE = LEDGERCODES.LEDGERCODE\r\n\t\t\t\t\t\t\t\t\t\tWHERE \r\n\t\t\t\t\t\t\t\t\t\tNOT (\r\n\t\t\t\t\t\t\t\t\t\t\tISNULL(REQITEMS.[ContractCode], '') <> '' \r\n\t\t\t\t\t\t\t\t\t\t\tand ISNULL(REQITEMS.[ResourceCode], '') <> '' \r\n\t\t\t\t\t\t\t\t\t\t\tand ISNULL(REQITEMS.[StockStore], '') <> '' \r\n\t\t\t\t\t\t\t\t\t\t\tand ISNULL(REQITEMS.[StockCode], '') <> ''\r\n\t\t\t\t\t\t\t\t\t\t)\r\n\r\n\t\t\t\t\t\t\t\t\t\t/*UPDATE REQITEMS UOM WHEN BORGS.LOCKCANDYUOM = 1*/\r\n\t\t\t\t\t\t\t\t\t\tUPDATE [BSBS_TEMP].[dbo].[" + tableName + "] \r\n\t\t\t\t\t\t\t\t\t\t\tSET UNIT = isnull(TENDERITEMS.UNIT, '') \r\n\t\t\t\t\t\t\t\t\t\tFROM [BSBS_TEMP].[dbo].[" + tableName + "] REQITEMS\r\n\t\t\t\t\t\t\t\t\t\tINNER JOIN BORGS on BORGS.BORGID = @BOrgId AND BORGS.LOCKCANDYUOM = 1\r\n\t\t\t\t\t\t\t\t\t\tINNER JOIN TENDERITEMS on TENDERITEMS.ITEMID = REQITEMS.CATALOGITEMID AND REQITEMS.CATORTENDITEM = 1  \r\n\t\t\t\t\t\t\t\t\tEND\r\n\t\t\t\t\t\t\t\tEND\r\n\r\n\t\t\t\t\t\t\t\t/* Additional error checking for candy items where Contract, ResCode, StoreCode and StkCode not blank*/\r\n\t\t\t\t\t\t\t\tINSERT INTO @ErrTbl (RowNumber, RowError)\r\n\t\t\t\t\t\t\t\tSELECT distinct WR.[RowNumber],  \r\n\t\t\t\t\t\t\t\tCASE \r\n\t\t\t\t\t\t\t\t\tWHEN ISNULL(TENDERITEMS.ITEMID, '') = '' THEN 'Tender Item not found' \r\n\t\t\t\t\t\t\t\t\tWHEN ISNULL(ST.StkCode, '') = '' THEN 'Stock and/or Store Code not found in Org' \r\n\t\t\t\t\t\t\t\t\tWHEN ISNULL(STR.QTYONLY, 0) = 0 and rtrim(isnull(WR.LedgerCode, '')) <> rtrim(INVSTORES.STKCTL) THEN 'Ledger Code must match stock control on store' \r\n\t\t\t\t\t\t\t\t\tWHEN ISNULL(STR.QTYONLY, 0) = 1 and ISNULL(BORGS.LockGLOnCandyItem, 0) = 1 and isnull(LC.LedgerCode, '') = '' THEN 'Active Contract Ledger Code is required' \r\n\t\t\t\t\t\t\t\t\tWHEN ISNULL(STR.QTYONLY, 0) = 1 and TENDERITEMS.ISACTDETAIL = 0 and isnull(A.ACTSTATUS, -1) <> 0 THEN 'Activity Code must be active'  \t\t\t\t\r\n\t\t\t\t\t\t\t\tELSE ''\r\n\t\t\t\t\t\t\t\tEND [ErrorText]\r\n\t\t\t\t\t\t\t\tFROM [BSBS_TEMP].[dbo].[" + tableName + "] WR\r\n\t\t\t\t\t\t\t\t\tLEFT OUTER JOIN BORGS on BORGS.BORGID = @BorgId\r\n\t\t\t\t\t\t\t\t\tLEFT JOIN CONTRACTS C ON WR.[ContractCode] = C.[CONTRNUMBER]\r\n\t\t\t\t\t\t\t\t\tLEFT JOIN PROJECTS P ON P.PROJID = C.PROJID AND P.BORGID = @BOrgId\r\n\t\t\t\t\t\t\t\t\tLEFT JOIN ACTIVITIES A ON A.ActNumber = WR.[ActivityCode]\r\n\t\t\t\t\t\t\t\t\tLEFT OUTER JOIN TENDERITEMS \r\n\t\t\t\t\t\t\t\t\t\t\tON TENDERITEMS.RESCODE = WR.RESOURCECODE \r\n\t\t\t\t\t\t\t\t\t\t\tAND TENDERITEMS.CONTRACT = C.CONTRID \r\n\t\t\t\t\t\t\t\t\t\t\tAND (\r\n\t\t\t\t\t\t\t\t\t\t\t\tTENDERITEMS.ISACTDETAIL = 0\r\n\t\t\t\t\t\t\t\t\t\t\t\tOR \r\n\t\t\t\t\t\t\t\t\t\t\t\t( \r\n\t\t\t\t\t\t\t\t\t\t\t\t\tTENDERITEMS.ISACTDETAIL = 1\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tAND rtrim(isnull(TENDERITEMS.ACTNUMBER, '')) = isnull(WR.[ActivityCode], '')\r\n\t\t\t\t\t\t\t\t\t\t\t\t) \r\n\t\t\t\t\t\t\t\t\t\t\t) \r\n\t\t\t\t\t\t\t\t\tLEFT JOIN [INVENTORY] ST ON ST.StkCode = WR.StockCode AND ST.StkStore = WR.StockStore AND ST.BorgID = @BorgId \r\n\t\t\t\t\t\t\t\t\tLEFT OUTER JOIN INVSTORES INVSTORES on rtrim(INVSTORES.STORECODE) = rtrim(WR.StockStore)\r\n\t\t\t\t\t\t\t\t\tLEFT OUTER JOIN INVSTORESCOSDIV STR on STR.STORECODE = WR.StockStore and STR.BORGID = @BorgId\r\n\t\t\t\t\t\t\t\t\tLEFT JOIN LEDGERCODES LC ON WR.LedgerCode = LC.LedgerCode AND LC.LedgerSummary = 0 AND LC.LedgerControl = 0 AND LC.LedgerStatus = 0\r\n\t\t\t\t\t\t\t\tWHERE ISNULL(WR.[ContractCode], '') <> '' \r\n\t\t\t\t\t\t\t\t\tand ISNULL(WR.[ResourceCode], '') <> '' \r\n\t\t\t\t\t\t\t\t\tand ISNULL(WR.[StockStore], '') <> '' \r\n\t\t\t\t\t\t\t\t\tand ISNULL(WR.[StockCode], '') <> ''\r\n\r\n\r\n\r\n\t\t\t\t\t\t\t\tINSERT INTO @ErrTbl (RowNumber, RowError)\r\n\t\t\t\t\t\t\t\tSELECT WR.[RowNumber],  \r\n\t\t\t\t\t\t\t\tCASE \r\n\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[ItemDescription], '') = '' THEN 'Description is blank' \r\n\t\t\t\t\t\t\t\t\tWHEN ISNULL(UOM.[UOMCODE], '') = '' THEN 'Unit is invalid' \r\n\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[Rate], 0) < 0 THEN 'Rate must be positive'\r\n\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[Quantity], 0) < 0 THEN 'Quantity must be positive'\r\n\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[DiscountPercentage], 0) < 0 or ISNULL(WR.[DiscountPercentage], 0) > 100 THEN 'DiscountPercentage must be between 0 and 100'\r\n\t\t\t\t\t\t\t\t\tWHEN ISNULL(VT.VATID, '') = '' THEN 'Invalid VatType'\r\n\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[CatalogItemId], '') <> '' AND ISNULL(WR.[CATORTENDITEM], -1) = 0 AND CA.CATITEMID IS NULL THEN 'Invalid CatalogCode'\r\n\t\t\t\t\t\t\t\t\tWHEN COA.ISSUPPLIER <> 0 OR COA.ADDRID IS NULL THEN 'Invalid DeliveryId'\r\n\t\t\t\t\t\t\t\tELSE\t\t\r\n\t\t\t\t\t\t\t\tCASE RTRIM(ISNULL(LC.LedgerAlloc, '')) \r\n\t\t\t\t\t\t\t\t\tWHEN 'Contracts' THEN \r\n\t\t\t\t\t\t\t\t\t\tCASE \r\n\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(C.ContrNumber, '') = '' THEN 'Invalid Contract'  \r\n\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(A.ActNumber, '') = '' THEN 'Invalid Activity'\r\n\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.DivisionCode, '') <> '' THEN 'Division should be blank'\r\n\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.PlantCode, '') <> '' THEN 'PlantNumber should be blank'\r\n\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[StockStore], '') <> '' THEN 'StockStore should be blank'\r\n\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[StockCode], '') <> '' THEN 'StockCode should be blank'\r\n\t\t\t\t\t\t\t\t\t\t\tELSE '' \r\n\t\t\t\t\t\t\t\t\t\tEND \r\n\t\t\t\t\t\t\t\t\tWHEN 'Balance Sheet' THEN \r\n\t\t\t\t\t\t\t\t\t\tCASE  \r\n\t\t\t\t\t\t\t\t\t\t\tWHEN CC.[ControlName] = 'Stock' THEN \r\n\t\t\t\t\t\t\t\t\t\t\t\tCASE \r\n\t\t\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[ContractCode], '') <> '' and ISNULL(WR.[ResourceCode], '') <> '' and ISNULL(WR.[StockStore], '') <> '' and ISNULL(WR.[StockCode], '') <> '' THEN ''\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tWHEN ST.StkCode IS NULL THEN 'Invalid Store Code or Stock Item' \r\n\t\t\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[ContractCode], '') <> '' THEN 'ContractCode should be blank'  \r\n\t\t\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[ActivityCode], '') <> '' THEN 'ActivityCode should be blank'\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[DivisionCode], '') <> '' THEN 'DivisionCode should be blank'\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[PlantCode], '') <> '' THEN 'PlantCode should be blank'\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tELSE '' END \r\n\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(CC.[ControlName], '') IN ('Creditors', 'Debtors', 'Sub Contractors') THEN 'CDS Control - Invalid Ledgercode'\r\n\t\t\t\t\t\t\t\t\t\tELSE \r\n\t\t\t\t\t\t\t\t\t\t\t\tCASE \t\t\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[ContractCode], '') <> '' THEN 'ContractCode should be blank'  \r\n\t\t\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[ActivityCode], '') <> '' THEN 'ActivityCode should be blank'\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[DivisionCode], '') <> '' THEN 'DivisionCode should be blank'\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[PlantCode], '') <> '' THEN 'PlantCode should be blank'\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[StockStore], '') <> '' THEN 'StockStore should be blank'\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[StockCode], '') <> '' THEN 'StockCode should be blank'\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tELSE '' \r\n\t\t\t\t\t\t\t\t\t\t\t\tEND\r\n\t\t\t\t\t\t\t\t\t\tEND\r\n\t\t\t\t\t\t\t\t\tWHEN 'Overheads' THEN \r\n\t\t\t\t\t\t\t\t\t\tCASE \r\n\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(D.DIVCODE, '') = '' THEN 'Invalid Division' \r\n\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[ContractCode], '') <> '' THEN 'Contract should be blank'  \r\n\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[ActivityCode], '') <> '' THEN 'Activity should be blank'\r\n\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[PlantCode], '') <> '' THEN 'PlantNumber should be blank'\r\n\t\t\t\t\t\t\t\t\t\t\tELSE '' \r\n\t\t\t\t\t\t\t\t\t\tEND\r\n\t\t\t\t\t\t\t\t\tWHEN 'Plant' THEN \r\n\t\t\t\t\t\t\t\t\t\tCASE \r\n\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(PL.PeNumber, '') = '' THEN 'Invalid PlantNumber' \r\n\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[ContractCode], '') <> '' THEN 'Contract should be blank'  \r\n\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[ActivityCode], '') <> '' THEN 'Activity should be blank'\r\n\t\t\t\t\t\t\t\t\t\t\tWHEN ISNULL(WR.[DivisionCode], '') <> '' THEN 'DivisionCode should be blank'\r\n\t\t\t\t\t\t\t\t\t\t\tELSE '' \r\n\t\t\t\t\t\t\t\t\t\tEND\r\n\t\t\t\t\t\t\t\t\tWHEN '' THEN \r\n\t\t\t\t\t\t\t\t\t\t'Invalid Ledgercode'\r\n\t\t\t\t\t\t\t\t\tELSE  \r\n\t\t\t\t\t\t\t\t\t\t''\r\n\t\t\t\t\t\t\t\t\tEND\r\n\t\t\t\t\t\t\t\tEND [ErrorText]\r\n\t\t\t\t\t\t\t\tFROM [BSBS_TEMP].[dbo].[" + tableName + "] WR\r\n\t\t\t\t\t\t\t\tLEFT JOIN LEDGERCODES LC ON WR.LedgerCode = LC.LedgerCode AND LC.LedgerSummary = 0 AND LC.LedgerControl = 0 AND LC.LedgerStatus = 0\r\n\t\t\t\t\t\t\t\tLEFT JOIN CONTRACTS C ON WR.[ContractCode] = C.[CONTRNUMBER]\r\n\t\t\t\t\t\t\t\tLEFT JOIN PROJECTS P ON P.PROJID = C.PROJID AND P.BORGID = @BOrgId\r\n\t\t\t\t\t\t\t\tLEFT JOIN ACTIVITIES A ON A.ActNumber = WR.[ActivityCode]\r\n\t\t\t\t\t\t\t\tLEFT JOIN DIVISIONS D ON D.DIVCODE = WR.[DivisionCode] AND D.BorgID = @BOrgId\r\n\t\t\t\t\t\t\t\tLEFT JOIN PLANTANDEQ PL ON PL.PeNumber = WR.PlantCode AND PL.BorgID = @BOrgId\r\n\t\t\t\t\t\t\t\tLEFT JOIN PLANTCATEGORIES PC ON PC.CATID = PL.CATID\r\n\t\t\t\t\t\t\t\tLEFT JOIN VATTYPES VT ON VT.VATID = WR.VatType AND VT.BORGID = @BOrgId\r\n\t\t\t\t\t\t\t\tLEFT JOIN [INVENTORY] ST ON ST.StkCode = WR.StockCode AND ST.StkStore = WR.StockStore AND ST.BorgID = @BorgId\r\n\t\t\t\t\t\t\t\tLEFT JOIN [UOM] UOM ON UOM.UOMCODE = WR.Unit\r\n\t\t\t\t\t\t\t\tLEFT JOIN [CATALOGS] CA ON CA.CATITEMID = WR.[CatalogItemId]\r\n\t\t\t\t\t\t\t\tLEFT JOIN [SHIPTOADDRESSES] SA ON SA.SHIPTOID = WR.[DeliveryId]\r\n\t\t\t\t\t\t\t\tLEFT JOIN [COMPADDRESSES] COA ON COA.ADDRID = SA.ADDRID \r\n\t\t\t\t\t\t\t\tOUTER APPLY (SELECT TOP 1 CONTROLCODES.CONTROLNAME FROM CONTROLCODES WHERE LC.LEDGERCODE BETWEEN CONTROLCODES.CONTROLFROMGL AND CONTROLCODES.CONTROLTOGL ORDER BY CONTROLCODES.CONTROLID) CC \r\n\r\n\t\t\t\t\t\t\t\tIF (SELECT COUNT(*) FROM @ErrTbl WHERE RowError <> '') = 0 \r\n\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\tDECLARE \r\n\t\t\t\t\t\t\t\t\t@ReqNum NVARCHAR(55),\r\n\t\t\t\t\t\t\t\t\t@ReqId BIGINT = 0,\r\n\t\t\t\t\t\t\t\t\t@ReqPref NVARCHAR(15), \r\n\t\t\t\t\t\t\t\t\t@ReqSprBy NVARCHAR(15), \r\n\t\t\t\t\t\t\t\t\t@ReqSuff NVARCHAR(15) , \r\n\t\t\t\t\t\t\t\t\t@ExpiryAddDays INT ,\r\n\t\t\t\t\t\t\t\t\t@LastReqNo INT,\r\n\t\t\t\t\t\t\t\t\t@InvtoID INT,\r\n\t\t\t\t\t\t\t\t\t@UseIndReqNumber BIT,\r\n\t\t\t\t\t\t\t\t\t@HomeCurrency NVARCHAR(3),\r\n\t\t\t\t\t\t\t\t\t@LockCatDesc BIT = 0,\r\n\t\t\t\t\t\t\t\t\t@LockCatPrice BIT = 0,\r\n\t\t\t\t\t\t\t\t\t@LockCatSupp BIT = 0,\r\n\t\t\t\t\t\t\t\t\t@statID int = 163,\r\n\t\t\t\t\t\t\t\t\t@APISupplierCode NVARCHAR(10)\r\n\t\t\t\t\t\t\t\t\t\r\n\t\t\t\t\t\t\t\t\tSELECT TOP 1  @APISupplierCode = WR.SupplierCode\r\n\t\t\t\t\t\t\t\t\tFROM [BSBS_TEMP].[dbo].[" + tableName + "] WR\r\n\t\t\t\t\t\t\t\t\tWHERE  ISNULL(WR.SupplierCode, '') <> ''\r\n\r\n\t\t\t\t\t\t\t\t\tBEGIN TRANSACTION [RI]\r\n\t\t\t\t\t\t\t\t\t\tBEGIN TRY \r\n\r\n\t\t\t\t\t\t\t\t\t\t\tSELECT @ReqPref = RTRIM(LTRIM(ISNULL(REQNUMPREFIX, ''))), @ReqSprBy = RTRIM(LTRIM(ISNULL(NULLIF(REQSEPARATEDBY, '~'), ''))),\r\n\t\t\t\t\t\t\t\t\t\t\t\t@ReqSuff = RTRIM(LTRIM(ISNULL(REQNUMSUFFIX, ''))), @InvtoID = BILLTO,\r\n\t\t\t\t\t\t\t\t\t\t\t\t@ExpiryAddDays = ExpiryAdd, @LastReqNo = ISNULL(LASTREQNUMBER, 0) + 1,\r\n\t\t\t\t\t\t\t\t\t\t\t\t@UseIndReqNumber = ISNULL(USEINDEPENDENTREQNO, 0), @HomeCurrency = CURRENCY,\r\n\t\t\t\t\t\t\t\t\t\t\t\t@LockCatDesc = LOCKCATALOGDESCRIPTIONUOM, @LockCatPrice = LOCKCATALOGUEPRICEDISCOUNT, @LockCatSupp = LOCKCATALOGUESUPPLIER\r\n\t\t\t\t\t\t\t\t\t\t\tFROM BORGS WHERE BORGID = @BOrgId\r\n\r\n\t\t\t\t\t\t\t\t\t\t\tIF @hasResoureCode = 1\r\n\t\t\t\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\t\t\t    set @statID = 809 /*Validation Required*/\r\n\t\t\t\t\t\t\t\t\t\t\tEND\r\n\t\t\t\t\t\t\t\t\t\t\tELSE\r\n\t\t\t\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\t\t\t    set @statID = 163 /*REQ open*/\r\n\t\t\t\t\t\t\t\t\t\t\tEND\r\n\r\n\t\t\t\t\t\t\t\t\t\t\tIF @RequisitionType = 'SC'\r\n\t\t\t\t\t\t\t\t\t\t\tAND NOT EXISTS (SELECT * FROM SUPPLIERS WHERE SUPPCODE = @APISupplierCode)\r\n\t\t\t\t\t\t\t\t\t\t\tAND EXISTS (SELECT * FROM SUBCONTRACTORS WHERE SUBNUMBER = @APISupplierCode AND SUBSTATUS = 0)\r\n\t\t\t\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\t\t\t\tDECLARE @addrID INT\r\n\t\t\t\t\t\t\t\t\t\t\t\tDECLARE @contID INT\r\n\t\t\t\t\t\t\t\t\t\t\t\tDECLARE @ContextInfo VARBINARY(128)\r\n\t\t\t\t\t\t\t\t\t\t\t\tDECLARE @scope_identity VARCHAR(128)\r\n\r\n\t\t\t\t\t\t\t\t\t\t\t\tINSERT INTO COMPADDRESSES\r\n\t\t\t\t\t\t\t\t\t\t\t\t(CONAME1, CONAME2, CONAME3, ADDR1, ADDR2, ADDR3, ADDR4, ADDR5, CITY, PROVINCE, PCODE, COUNTRYCODE, LOCALE, COMMENTS,HOMEBORG, EID, ISSUPPLIER)\r\n\t\t\t\t\t\t\t\t\t\t\t\tSELECT RTRIM(LTRIM(SUBNAME)),'','', ISNULL(SUBADDRESS1, ''),SUBADDRESS2,SUBADDRESS3, '','','','',ISNULL(SUBPCODE, ''), ISNULL(C.CODE,'00'),'7177', '',@BOrgId,@EID,1\r\n\t\t\t\t\t\t\t\t\t\t\t\tFROM SUBCONTRACTORS\r\n\t\t\t\t\t\t\t\t\t\t\t\tLEFT JOIN COUNTRIES C ON C.NAME = SUBCONTRACTORS.COUNTRY\t\t\t\t\t\t\t\t\t \r\n\t\t\t\t\t\t\t\t\t\t\t\tWHERE SUBNUMBER = @APISupplierCode\r\n\r\n\t\t\t\t\t\t\t\t\t\t\t\tSET @addrID = SCOPE_IDENTITY()\r\n\r\n\t\t\t\t\t\t\t\t\t\t\t\tINSERT INTO CONTACTS\r\n\t\t\t\t\t\t\t\t\t\t\t\t(NAME, LOCATION, TELEPHONE, FAX, EMAIL, CELL, HOMEBORGID, EID, ISSUPPLIER)\r\n\t\t\t\t\t\t\t\t\t\t\t\tSELECT  ISNULL(SUBCONTACT, ''),'', ISNULL(SUBTEL, ''), ISNULL(SUBFAX, ''), ISNULL(SUBEMAIL, ''), ISNULL(SUBCONTACTCELL, ''), @BOrgId, @EID, 1\r\n\t\t\t\t\t\t\t\t\t\t\t\tFROM SUBCONTRACTORS\r\n\t\t\t\t\t\t\t\t\t\t\t\tWHERE SUBNUMBER = @APISupplierCode\r\n\r\n\t\t\t\t\t\t\t\t\t\t\t\tSET @contID = SCOPE_IDENTITY()\r\n\t\t\t\t\t\t\t\t\t\t\t\t\r\n\t\t\t\t\t\t\t\t\t\t\t\tINSERT INTO LOGCONTEXT\r\n\t\t\t\t\t\t\t\t\t\t\t\t(USERID, BORGID, APPLICATION, PAGE, INFO, VERSION)\r\n\t\t\t\t\t\t\t\t\t\t\t\tVALUES (@UserId, @BOrgId, 'API', 'CreateRequisition', '', (SELECT LASTVER FROM VERSIONS WHERE APPLICATION = 'ACC'))\r\n\r\n\t\t\t\t\t\t\t\t\t\t\t\tSET  @scope_identity = SCOPE_IDENTITY()\r\n\t\t\t\t\t\t\t\t\t\t\t\t\r\n\t\t\t\t\t\t\t\t\t\t\t\tSET  @ContextInfo = CAST(@scope_identity AS VARBINARY(128)) \r\n\r\n\t\t\t\t\t\t\t\t\t\t\t\tSET CONTEXT_INFO @ContextInfo\r\n\t\t\t\t\t\t\t\t\t\t\t\t\r\n\t\t\t\t\t\t\t\t\t\t\t\tINSERT INTO SUPPLIERS\r\n\t\t\t\t\t\t\t\t\t\t\t\t(SUPPNAME, ADDRID, SUPPTYPE, DESCRIPTION, CONTACTID, SHIPMETHOD, MSID, SUPPCODE, PROVINCEID, SUPPDBID, EID)\r\n\t\t\t\t\t\t\t\t\t\t\t\tSELECT RTRIM(LTRIM(SUBNAME)), @addrID, -1, '', @contID, 0, '', SUBNUMBER, ISNULL(NULLIF(PROVINCEID,-1),0), -1, @EID\r\n\t\t\t\t\t\t\t\t\t\t\t\tFROM SUBCONTRACTORS\r\n\t\t\t\t\t\t\t\t\t\t\t\tWHERE SUBNUMBER = @APISupplierCode\r\n\t\t\t\t\t\t\t\t\t\t\tEND\r\n\t\t\t\t\t\t\t\t\t\r\n\t\t\t\t\t\t\t\t\t\t\tINSERT INTO REQ\r\n\t\t\t\t\t\t\t\t\t\t\t(BORGID, REQSTATUSID, USERID, INVTOID, EID, CURRENCY, RECTYPE, HOMECURRENCY, \r\n\t\t\t\t\t\t\t\t\t\t\tEXCHRATE, REQUIREDBY, ORIGUSERID, EXPIRYDATE, QuoteNo,\r\n\t\t\t\t\t\t\t\t\t\t\tTERM, REQSUBJECT, SHORTDESCR, INFO, SCORDNUMBER) \r\n\t\t\t\t\t\t\t\t\t\t\tVALUES\r\n\t\t\t\t\t\t\t\t\t\t\t(@BOrgId, @statID, @UserId, @InvtoID, ISNULL(@EID,''), @Currency, @RequisitionType , @HomeCurrency,\r\n\t\t\t\t\t\t\t\t\t\t\tISNULL(@ExchangeRate, 1), @RequiredBy, @UserId, GETDATE() + @ExpiryAddDays, ISNULL(@QuoteNo, ''),\r\n\t\t\t\t\t\t\t\t\t\t\t@TermsCode, ISNULL(@ReqSubject, ''), ISNULL(@ReqShortDesc, ''), ISNULL(@ReqInfo, ''), CASE WHEN @RequisitionType = 'CO' THEN @ReconcilationOrder ELSE '' END )\r\n\r\n\t\t\t\t\t\t\t\t\t\t\tSET @ReqId = SCOPE_IDENTITY()\r\n\r\n\t\t\t\t\t\t\t\t\t\t\tIF @UseIndReqNumber = 1\r\n\t\t\t\t\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tUPDATE BORGS SET LASTREQNUMBER = @LastReqNo WHERE BORGID = @BOrgId\r\n\t\t\t\t\t\t\t\t\t\t\t\tEND\r\n\t\t\t\t\t\t\t\t\t\t\tELSE\r\n\t\t\t\t\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tSET @LastReqNo = @ReqId\r\n\t\t\t\t\t\t\t\t\t\t\t\tEND \r\n\t\t\t\t\t\t\t\t\t\t\tSET @ReqNum = @ReqPref + @ReqSprBy + CAST(@LastReqNo AS NVARCHAR) + @ReqSprBy + @ReqSuff\r\n\r\n\t\t\t\t\t\t\t\t\t\t\tUPDATE REQ SET REQNUMBER = @ReqNum WHERE REQID = @ReqId\r\n\r\n\t\t\t\t\t\t\t\t\t\t\tINSERT INTO REQITEMS ([REQID], [LINENUMBER], [CATALOGITEMID], [ITEMDESCRIPTION], [BUYERPARTNUMBER], [SUPPID], [PARTNUMBER], [PARTNUMBEREXT],\r\n\t\t\t\t\t\t\t\t\t\t\t\t[UOM], [QTY], [PRICE], [PAYMENTID], [DLVRID], [INSTRUCTIONS], [VATPERC],\r\n\t\t\t\t\t\t\t\t\t\t\t\t[PROJECTID], [CONTRACTID], [MIMETYPE], [FILESIZEINKB], [ORIGINALFILEPATH], [SENDTOSUPP],\r\n\t\t\t\t\t\t\t\t\t\t\t\t[DIVISIONID], [RESOURCECODE], [FILEPATH], [DISCOUNT], [ITEMSTATUSID], [LASTCHANGE],\r\n\t\t\t\t\t\t\t\t\t\t\t\t[LASTCHANGEBY], [ITEMSTATUSDATE], [ISFREEITEM], [CATORTENDITEM], [GLCODEID], [ACTID], [ALLOCATION],\r\n\t\t\t\t\t\t\t\t\t\t\t\t[PENUMBER], [STOCKID], [ATTMESSAGE], [VATID], [JOBCARDID], [JOBCARDVATID], [JOBCARDLEDGERID], [JOBCARDACTID],\r\n\t\t\t\t\t\t\t\t\t\t\t\t[TBORGID], [TERMS], [EID], [VATAMOUNT],\r\n\t\t\t\t\t\t\t\t\t\t\t\t[STKCONVERTFLAG], [STKBUYCONV], [TENDERPRICE], [CATID], [WHTID],\r\n\t\t\t\t\t\t\t\t\t\t\t\t[WHTAMOUNT], [PreviousReqId]) \r\n\t\t\t\t\t\t\t\t\t\t\tSELECT @ReqId [REQID], WR.[RowNumber] [LINENUMBER], WR.[CATALOGITEMID],\r\n\t\t\t\t\t\t\t\t\t\t\t\tCASE WHEN CA.CATITEMID IS NOT NULL AND @LockCatDesc = 1 THEN CA.[DESCR] ELSE WR.[ItemDescription] END [ItemDescription],\r\n\t\t\t\t\t\t\t\t\t\t\t\t'' [BUYERPARTNUMBER],\r\n\t\t\t\t\t\t\t\t\t\t\t\tCASE WHEN CA.CATITEMID IS NOT NULL AND @LockCatSupp = 1 THEN ISNULL(SUP.SUPPID, 0) WHEN WR.SupplierCode IS NOT NULL THEN ISNULL(SUP2.SuppID, 0) ELSE 0 END [SUPPID], '' [PARTNUMBER],  '' [PARTNUMBEREXT], \r\n\t\t\t\t\t\t\t\t\t\t\t\tCASE WHEN CA.CATITEMID IS NOT NULL AND @LockCatDesc = 1 THEN CA.UOM ELSE WR.Unit END [UOM], WR.[Quantity] [QTY],\r\n\t\t\t\t\t\t\t\t\t\t\t\tCASE WHEN CA.CATITEMID IS NOT NULL AND @LockCatPrice = 1 THEN CA.DEFAULTPRICE ELSE WR.[Rate] END [PRICE], \r\n\t\t\t\t\t\t\t\t\t\t\t\t-1 [PAYMENTID],\tWR.[DeliveryId] [DLVRID], WR.[Instructions] [INSTRUCTIONS], ISNULL(VT.VATPERC, 0) [VATPERC],\r\n\t\t\t\t\t\t\t\t\t\t\t\tISNULL(P.PROJID, -1) [PROJECTID], ISNULL(C.CONTRID, -1) [CONTRACTID], '' [MIMETYPE], 0 [FILESIZEKB], '' [ORIGINALFILEPATH], 0 [SENDTOSUPP],\r\n\t\t\t\t\t\t\t\t\t\t\t\tISNULL(D.DIVID, -1) [DIVISIONID], isnull(WR.RESOURCECODE, ''), '' [FILEPATH], \r\n\t\t\t\t\t\t\t\t\t\t\t\tCASE WHEN CA.CATITEMID IS NOT NULL AND @LockCatPrice = 1 THEN  CA.DISCOUNT ELSE WR.DiscountPercentage END [DISCOUNT],\r\n\t\t\t\t\t\t\t\t\t\t\t\t@statID [ITEMSTATUSID], GETDATE() [LASTCHANGE],\r\n\t\t\t\t\t\t\t\t\t\t\t\t@UserId [LASTCHANGEBY], GETDATE() [ITEMSTATUSDATE], 1 [ISFREEITEM],  CASE WHEN CA.CATITEMID IS NOT NULL THEN 0 ELSE CATORTENDITEM END [CATORTENDITEM],\r\n\t\t\t\t\t\t\t\t\t\t\t\tLC.LedgerID [GLCODEID], ISNULL(A.ActID, -1) [ACTID], LC.LedgerAlloc [ALLOCATION],\r\n\t\t\t\t\t\t\t\t\t\t\t\tISNULL(PL.PeNumber, '-1') [PENUMBER], ISNULL(ST.[StkID], -1) [STOCKID], '' [ATTMESSAGE], VT.VATID, -1 [JOBCARDID], 0 [JOBCARDVATID], -1 [JOBCARDLEDGERID], '' [JOBCARDACTID],\r\n\t\t\t\t\t\t\t\t\t\t\t\t@BorgId [TBORGID], @TermsCode [TERMS], @EID [EID], (ISNULL(VT.VATPERC, 0) / 100) * ((WR.Quantity * WR.Rate) - (WR.Quantity * WR.Rate * WR.DiscountPercentage / 100)) [VATAMOUNT],\r\n\t\t\t\t\t\t\t\t\t\t\t\tISNULL(ST.StkConvertFlag, 0) [STKCONVERTFLAG], ST.STKBUYCONV [STKBUYCONV], WR.[TENDERPRICE], ISNULL(CA.CATITEMID, -1) [CATID], -1 [WHTID],\r\n\t\t\t\t\t\t\t\t\t\t\t\t0 [WHTAMOUNT], NULL [PreviousReqId]\r\n\t\t\t\t\t\t\t\t\t\t\tFROM [BSBS_TEMP].[dbo].[" + tableName + "] WR\r\n\t\t\t\t\t\t\t\t\t\t\tLEFT JOIN LEDGERCODES LC ON WR.LedgerCode = LC.LedgerCode AND LC.LedgerSummary = 0 AND LC.LedgerControl = 0 AND LC.LedgerStatus = 0\r\n\t\t\t\t\t\t\t\t\t\t\tLEFT JOIN CONTRACTS C ON WR.[ContractCode] = C.[CONTRNUMBER]\r\n\t\t\t\t\t\t\t\t\t\t\tLEFT JOIN PROJECTS P ON P.PROJID = C.PROJID AND P.BORGID = @BOrgId\r\n\t\t\t\t\t\t\t\t\t\t\tLEFT JOIN ACTIVITIES A ON A.ActNumber = WR.[ActivityCode]\r\n\t\t\t\t\t\t\t\t\t\t\tLEFT JOIN DIVISIONS D ON D.DIVCODE = WR.[DivisionCode] AND D.BorgID = @BOrgId\r\n\t\t\t\t\t\t\t\t\t\t\tLEFT JOIN PLANTANDEQ PL ON PL.PeNumber = WR.PlantCode AND PL.BorgID = @BOrgId\r\n\t\t\t\t\t\t\t\t\t\t\tLEFT JOIN PLANTCATEGORIES PC ON PC.CATID = PL.CATID\r\n\t\t\t\t\t\t\t\t\t\t\tLEFT JOIN VATTYPES VT ON VT.VATID = WR.VatType AND VT.BORGID = @BOrgId\r\n\t\t\t\t\t\t\t\t\t\t\tLEFT JOIN [INVENTORY] ST ON ST.StkCode = WR.StockCode AND ST.StkStore = WR.StockStore AND ST.BorgID = @BorgId\r\n\t\t\t\t\t\t\t\t\t\t\tLEFT JOIN [UOM] UOM ON UOM.UOMCODE = WR.Unit\r\n\t\t\t\t\t\t\t\t\t\t\tLEFT JOIN [CATALOGS] CA ON CA.CATITEMID = WR.[CatalogItemId]\r\n\t\t\t\t\t\t\t\t\t\t\tLEFT JOIN [SUPPLIERS] SUP ON SUP.SUPPCODE = CA.SUPPCODE\r\n\t\t\t\t\t\t\t\t\t\t\tLEFT JOIN [SUPPLIERS] SUP2 ON SUP2.SUPPCODE = WR.SupplierCode\r\n\t\t\t\t\t\t\t\t\t\t\tLEFT JOIN [SHIPTOADDRESSES] SA ON SA.SHIPTOID = WR.[DeliveryId]\r\n\t\t\t\t\t\t\t\t\t\t\tLEFT JOIN [COMPADDRESSES] COA ON COA.ADDRID = SA.ADDRID \r\n\t\t\t\t\t\t\t\t\t\t\tOUTER APPLY (SELECT TOP 1 CONTROLCODES.CONTROLNAME FROM CONTROLCODES WHERE LC.LEDGERCODE BETWEEN CONTROLCODES.CONTROLFROMGL AND CONTROLCODES.CONTROLTOGL ORDER BY CONTROLCODES.CONTROLID) CC \r\n\r\n\t\t\t\t\t\t\t\t\t\t\tIF @hasResoureCode = 1\r\n\t\t\t\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\t\t\t\t/*UPDATE TENDER ITEMS*/\r\n\t\t\t\t\t\t\t\t\t\t\t\tUPDATE TENDERITEMS\r\n\t\t\t\t\t\t\t\t\t\t\t\tSET ORDEREDQTY = TENDERITEMS.ORDEREDQTY + R.ORDEREDQTY,\r\n\t\t\t\t\t\t\t\t\t\t\t\tORDEREDAMOUNT = TENDERITEMS.ORDEREDAMOUNT + R.ORDEREDAMOUNT,\r\n\t\t\t\t\t\t\t\t\t\t\t\tORDEREDDISCOUNT = TENDERITEMS.ORDEREDDISCOUNT + R.ORDEREDDISCOUNT\r\n\t\t\t\t\t\t\t\t\t\t\t\tFROM TENDERITEMS \r\n\t\t\t\t\t\t\t\t\t\t\t\tINNER JOIN (\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tSELECT REQITEMS.CATALOGITEMID, \r\n\t\t\t\t\t\t\t\t\t\t\t\t\tSUM(REQITEMS.QTY) as ORDEREDQTY,\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tSUM(REQITEMS.QTY * case when rtrim(REQ.CURRENCY) = rtrim(T.CURRENCY) then REQITEMS.PRICE else T.RATE end) as ORDEREDAMOUNT,\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tSUM(REQITEMS.QTY * case when rtrim(REQ.CURRENCY) = rtrim(T.CURRENCY) then REQITEMS.PRICE else T.RATE end * REQITEMS.DISCOUNT / 100) as ORDEREDDISCOUNT \r\n\t\t\t\t\t\t\t\t\t\t\t\t\tFROM REQ\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tINNER JOIN REQITEMS on REQ.REQID = REQITEMS.REQID\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tINNER JOIN TENDERITEMS T on REQITEMS.CATALOGITEMID = T.ITEMID\r\n\t\t\t\t\t\t\t\t\t\t\t\t\twhere REQ.REQID = @ReqId\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tand REQITEMS.CATORTENDITEM = 1\r\n\t\t\t\t\t\t\t\t\t\t\t\t\tGROUP BY REQITEMS.CATALOGITEMID\r\n\t\t\t\t\t\t\t\t\t\t\t\t) R ON TENDERITEMS.ITEMID = R.CATALOGITEMID\r\n\t\t\t\t\t\t\t\t\t\t\tEND\r\n\r\n\t\t\t\t\t\t\t\t\t\t\tCOMMIT TRANSACTION [RI]\r\n\t\t\t\t\r\n\t\t\t\t\t\t\t\t\t\t\tSELECT @ReqNum [ReqNumber], @ReqId [ReqId]\r\n\r\n\t\t\t\t\t\t\t\t\t\tEND TRY\r\n\t\t\t\t\t\t\t\t\t\tBEGIN CATCH\r\n\t\t\t\t\t\t\t\t\t\t\tROLLBACK TRANSACTION [RI]\r\n\t\t\t\t\t\t\t\t\t\t\tSET NOCOUNT OFF\r\n\t\t\t\t\t\t\t\t\t\t\tDECLARE @Message varchar(MAX) = ERROR_MESSAGE(),\r\n\t\t\t\t\t\t\t\t\t\t\t\t\t\t@Severity int = ERROR_SEVERITY(),\r\n\t\t\t\t\t\t\t\t\t\t\t\t\t\t@State smallint = ERROR_STATE()\r\n\t\r\n\t\t\t\t\t\t\t\t\t\t\tRAISERROR(@Message, @Severity, @State)\r\n\t\t\t\t\t\t\t\t\t\tEND CATCH\r\n\t\t\t\t\t\t\t\tEND \r\n\t\t\t\t\t\t\t\tELSE \r\n\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\tSELECT NULL [ReqNumber], 0 [ReqId]\r\n\r\n\t\t\t\t\t\t\t\t\tSELECT * FROM @ErrTbl WHERE RowError <> ''\r\n\t\t\t\t\t\t\t\tEND   ";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql2, parms2, shortNameFromClaim);
		RequisitionResult requisitionResult = new RequisitionResult();
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		requisitionResult.RequistionNumber = dataRow["ReqNumber"].ToString();
		requisitionResult.RequisitionId = dataRow["ReqId"].ToString();
		if (dataSet.Tables.Count == 2)
		{
			requisitionResult.requisitionErrors = Infrastructure.DataTableToList<InsertErrors>(dataSet.Tables[1]);
		}
		return requisitionResult;
	}

	[Route("api/Procurement/GetDeliveries")]
	[HttpGet]
	public Deliveries GetDeliveries(DateTime? LastChanged, long SkipRows = 0L, long OrdId = -1L)
	{
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Procurement", "GetDeliveries");
		object[] parms = new object[10] { "@OrgId", orgIdFromClaim, "@SkipRows", SkipRows, "@LastChanged", LastChanged, "@OrdId", OrdId, "@UserId", valueFromClaim };
		string text = "SELECT COUNT(*) TotalCount \r\n\t\t\t\t\t\t\t\tFROM [DELIVERIES] \r\n\t\t\t\t\t\t\t\tWHERE [TBORGID] = @OrgId ";
		string text2 = "SELECT  [DLVRID] DelId,[ORDID] OrdId,[ORDITEMLINENO] OrderLineNumber,[LYEAR] FiscalYear,[PERIOD] FiscalPeriod,\r\n\t\t\t\t\t\t\t[DLVRNO] DeliveryNumber,[GRNNO] GRNNumber,[DLVRDATE] DeliveryDate,[DLVRQTY] DeliveryQty,[DLVRCAPTDATE] CaptureDate\r\n\t\t\t\t\t\t\tFROM [DELIVERIES] \r\n                            WHERE [TBORGID] = @OrgId ";
		if (LastChanged.HasValue)
		{
			text2 += " AND [DLVRCAPTDATE] > @LastChanged ";
			text += " AND [DLVRCAPTDATE] > @LastChanged ";
		}
		if (OrdId != -1)
		{
			text2 += " AND [ORDID] = @OrdId ";
			text += " AND  [OrdId] = @OrdId ";
		}
		text2 = text + " " + text2;
		text2 += " ORDER BY [DLVRID] OFFSET @SkipRows ROWS\r\n                            FETCH NEXT 100 ROWS ONLY";
		DataSet dataSet = DatabaseAdapter.GetDataSet(text2, parms, shortNameFromClaim);
		long totalCount = long.Parse(dataSet.Tables[0].Rows[0]["TotalCount"].ToString());
		List<DeliveryDetail> deliveryDetails = Infrastructure.DataTableToList<DeliveryDetail>(dataSet.Tables[1]);
		Deliveries deliveries = new Deliveries();
		deliveries.TotalCount = totalCount;
		deliveries.deliveryDetails = deliveryDetails;
		deliveries.SkipRows = SkipRows;
		return deliveries;
	}

	[Route("api/Procurement/CreateDelivery")]
	[HttpPost]
	public CreateDeliveryResult CreateDelivery([FromBody] CreateDelivery createDeliveryDTO)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		CreateDelivery createDelivery = Infrastructure.HtmlEncodeClass(createDeliveryDTO);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Procurement", "CreateDelivery");
		CreateDeliveryResult createDeliveryResult = new CreateDeliveryResult();
		createDeliveryResult.DeliveryId = -1;
		createDeliveryResult.createDeliveryErrors = new List<InsertErrors>();
		List<int?> values = createDelivery.deliveryLines.Select((DeliveryLines dl) => dl.OrderLineNumber).ToList();
		string text = string.Join(",", values);
		string sql = "\r\n\t\t\t\tSELECT o.LineNumber, o.StockID\r\n\t\t\t\tFROM ORDITEMS o\r\n\t\t\t\tWHERE o.ORDID = @OrdId\r\n\t\t\t\t  AND o.TBORGID = @OrgId\r\n\t\t\t\t  AND o.LineNumber IN (" + text + ")\r\n\t\t\t\t  AND ISNULL(o.StockID, 0) NOT IN (0, -1)\r\n\t\t\t";
		object[] parms = new object[4] { "@OrdId", createDelivery.OrdId, "@OrgId", orgIdFromClaim };
		DataTable table = DatabaseAdapter.GetTable(sql, parms, shortNameFromClaim);
		if (table.Rows.Count > 0)
		{
			createDeliveryResult.createDeliveryErrors.Add(new InsertErrors
			{
				RowNumber = -1,
				RowError = "The Create Delivery API can't currently be used for Stock deliveries."
			});
			return createDeliveryResult;
		}
		string tableName = "WADELIVERY";
		string createScript = "CREATE TABLE ### ( \r\n                        [RowNumber] [int] IDENTITY(1,1),\r\n\t                    [OrderLineNumber] INT,\r\n\t                    [DeliveryQty] DECIMAL(18,4)\r\n                    )";
		tableName = Infrastructure.CreateTempTable(tableName, shortNameFromClaim, valueFromClaim, createScript);
		List<DeliveryLines> deliveryLines = createDelivery.deliveryLines;
		string sql2 = "INSERT INTO " + tableName + " \r\n                            (\r\n\t\t\t\t\t\t\t\t[OrderLineNumber], [DeliveryQty]\r\n\t\t\t\t\t\t\t) \r\n                            VALUES  \r\n                            (\r\n\t\t\t\t\t\t\t\t@OrderLineNumber, @DeliveryQty\r\n\t\t\t\t\t\t\t) ";
		foreach (DeliveryLines item in deliveryLines)
		{
			object[] parms2 = new object[4] { "@OrderLineNumber", item.OrderLineNumber, "@DeliveryQty", item.DeliveryQty };
			DatabaseAdapter.ExecuteNonQuery(sql2, parms2, "TEMP");
		}
		object[] parms3 = new object[10]
		{
			"@OrgId",
			orgIdFromClaim,
			"@UserId",
			valueFromClaim,
			"@OrdId",
			createDelivery.OrdId,
			"@DeliveryNumber",
			createDelivery.DeliveryNumber.AsHtmlEncodedValue(null, allowSingleQuotes: false),
			"@DeliveryDate",
			createDelivery.DeliveryDate
		};
		string sql3 = "\r\n\t\t\tDECLARE @ErrTbl TABLE (RowNumber INT, RowError NVARCHAR(100));\r\n\t\t\tDECLARE @YEAR INT = (SELECT CurrentYear FROM BORGS WHERE BorgID = @OrgID);\r\n\t\t\tDECLARE @PERIOD INT = (SELECT CurrentPeriod FROM BORGS WHERE BorgID = @OrgID);\r\n\t\t\tDECLARE @GRNTable TABLE (GRN NVARCHAR(55));\r\n\t\t\tDECLARE @GRN NVARCHAR(55);\r\n\r\n\t\t\tINSERT INTO @ErrTbl (RowNumber, RowError)\r\n\t\t\tSELECT t.RowNumber, 'Invalid OrdId or OrderLineNumber'\r\n\t\t\tFROM [BSBS_TEMP].[dbo].[" + tableName + "] t\r\n\t\t\tLEFT JOIN ORDITEMS o ON o.ORDID = @OrdID AND o.LineNumber = t.OrderLineNumber AND o.TBORGID = @OrgID\r\n\t\t\tWHERE o.ORDID IS NULL;\r\n\r\n\t\r\n\t\t\tIF EXISTS (\r\n\t\t\t\tSELECT 1\r\n\t\t\t\tFROM DELIVERIES d\r\n\t\t\t\tWHERE d.DLVRNO = @DeliveryNumber\r\n\t\t\t\tAND d.ORDID IN (\r\n\t\t\t\t\tSELECT ORDID FROM ORD WHERE SUPPID = (SELECT SUPPID FROM ORD WHERE ORDID = @OrdID)\r\n\t\t\t\t)\r\n\t\t\t)\r\n\t\t\tBEGIN\r\n\t\t\t\tINSERT INTO @ErrTbl (RowNumber, RowError)\r\n\t\t\t\tVALUES (-1, 'Delivery number already exists for the linked supplier');\r\n\t\t\tEND\r\n\r\n\t\t\tIF NOT EXISTS \r\n\t\t\t\t(SELECT ORDID, LINENUMBER FROM ORDITEMS WHERE ORDID = @OrdId AND TBORGID = @OrgId and ITEMSTATUSID=274)\r\n \r\n\t\t\tBEGIN\r\n\t\t\t\tINSERT INTO @ErrTbl (RowNumber,RowError)\r\n\t\t\t\tVALUES \r\n\t\t\t\t(1,'The Order is not in an PO Ready status and no deliveries may be captured')\r\n\t\t\tEND\r\n\r\n\t\t\tIF EXISTS \r\n\t\t\t(\r\n\t\t\t\tSELECT 1 \r\n\t\t\t\tFROM ORD \r\n\t\t\t\tWHERE ORDID = @OrdId \r\n\t\t\t\t  AND BORGID = @OrgId \r\n\t\t\t\t  AND ORDSTATUSID = 41\r\n\t\t\t)\r\n\t\t\tBEGIN\r\n\t\t\t\tINSERT INTO @ErrTbl (RowNumber, RowError)\r\n\t\t\t\tVALUES (1, 'The Order is already delivered so no deliveries may be captured')\r\n\t\t\tEND\r\n\r\n\r\n\t\r\n\t\t\tIF NOT EXISTS (SELECT 1 FROM @ErrTbl)\r\n\t\t\tBEGIN\r\n\r\n\t\t\t\tUPDATE BORGS\r\n\t\t\t\tSET GRN = GRN + 1\r\n\t\t\t\tOUTPUT INSERTED.GRN INTO @GRNTable(GRN)\r\n\t\t\t\tWHERE BORGID = @OrgID;\r\n\r\n\t\t\t\tSELECT TOP 1 @GRN = GRN FROM @GRNTable;\r\n\r\n\r\n\t\t\t\tINSERT INTO DELIVERIES (\r\n\t\t\t\t\tLYEAR, PERIOD, DLVRNO, GRNNO, DLVRQTY, ALLOCATION, ALLOCATED, ORDID, DLVRDATE,\r\n\t\t\t\t\tORDITEMLINENO, USERID, RECONQTY, DLVRCAPTDATE, TBORGID, PRICE, RFDID, SOURCE\r\n\t\t\t\t)\r\n\t\t\t\tSELECT \r\n\t\t\t\t\t@YEAR,\r\n\t\t\t\t\t@PERIOD,\r\n\t\t\t\t\t@DeliveryNumber,\r\n\t\t\t\t\tRIGHT('0000000000' + CAST(@GRN AS VARCHAR(10)), 10),\r\n\t\t\t\t\tt.DeliveryQty,\r\n\t\t\t\t\to.Allocation,\r\n\t\t\t\t\t0,\r\n\t\t\t\t\t@OrdID,\r\n\t\t\t\t\tCONVERT(DATETIME, @DeliveryDate, 103),\r\n\t\t\t\t\tt.OrderLineNumber,\r\n\t\t\t\t\t@UserId,\r\n\t\t\t\t\t0,\r\n\t\t\t\t\tGETDATE(),\r\n\t\t\t\t\to.TBORGID,\r\n\t\t\t\t\to.Price,\r\n\t\t\t\t\t-1,\r\n\t\t\t\t\t'API'\r\n\t\t\t\tFROM [BSBS_TEMP].[dbo].[" + tableName + "] t\r\n\t\t\t\tJOIN ORDITEMS o ON o.ORDID = @OrdID AND o.LineNumber = t.OrderLineNumber AND o.TBORGID = @OrgID;\r\n\r\n\t\t\t\t\r\n\t\t\t\tSELECT SCOPE_IDENTITY() AS DeliveryId;\r\n\t\t\t\t\r\n\t\t\tEND\r\n\t\t\tELSE\r\n\t\t\tBEGIN\r\n\t\t\t\tSELECT NULL AS DeliveryId;\r\n\t\t\t\tSELECT * FROM @ErrTbl;\r\n\t\t\tEND\r\n\t\t\t";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql3, parms3, shortNameFromClaim);
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		createDeliveryResult.DeliveryId = dataRow["DeliveryId"].AsInt();
		if (dataSet.Tables.Count == 2)
		{
			createDeliveryResult.createDeliveryErrors = Infrastructure.DataTableToList<InsertErrors>(dataSet.Tables[1]);
		}
		else
		{
			UpdateOrderStatusIfFullyDelivered(createDelivery.OrdId.Value, orgIdFromClaim);
			Infrastructure.CreateLogEntry(User.Identity, "Inserted/Updated  Delivery " + createDelivery.DeliveryNumber);
		}
		return createDeliveryResult;
	}

	private void UpdateOrderStatusIfFullyDelivered(int ordId, string orgId)
	{
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string sql = "\r\n\t\t\tSELECT oi.LineNumber, SUM(d.DLVRQTY) AS TotalDelivered, oi.Qty AS OrderQty                                   \r\n\t\t\tFROM ORDITEMS oi\r\n\t\t\tLEFT JOIN DELIVERIES d ON oi.ORDID = d.ORDID AND oi.LineNumber = d.ORDITEMLINENO\r\n\t\t\tWHERE oi.ORDID = @OrdId AND oi.TBORGID = @OrgId\r\n\t\t\tGROUP BY oi.LineNumber, oi.Qty\r\n\t\t\tHAVING ISNULL(SUM(d.DLVRQTY), 0) < oi.Qty;";
		object[] parms = new object[4] { "@OrdId", ordId, "@OrgId", orgId };
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql, parms, shortNameFromClaim);
		if (dataSet.Tables[0].Rows.Count == 0)
		{
			string sql2 = "UPDATE ORD\r\n                               SET ORDSTATUSID = 41\r\n                               WHERE ORDID = @OrdId AND BORGID = @OrgId";
			DatabaseAdapter.ExecuteNonQuery(sql2, new object[4] { "@OrdId", ordId, "@OrgId", orgId }, shortNameFromClaim);
		}
	}

	[Route("api/Procurement/GetResources")]
	[HttpGet]
	public Resources GetResources(string ContractNumber, long SkipRows = 0L)
	{
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Procurement", "GetProcurementData");
		object[] parms = new object[6] { "@OrgId", orgIdFromClaim, "@ContractNo", ContractNumber, "@SkipRows", SkipRows };
		string text = "SELECT COUNT(*) TotalCount \r\n                            FROM TENDERITEMS TI\r\n                            INNER JOIN CONTRACTS C ON C.CONTRID=TI.CONTRACT\r\n                            INNER JOIN PROJECTS P ON P.PROJID=C.PROJID\r\n                            WHERE C.CONTRNUMBER=@ContractNo AND P.BORGID=@OrgId";
		string text2 = "SELECT \r\n\t\t\t\t\t\t\tC.CONTRNUMBER AS contractCode, TI.ItemID AS itemID, TI.RESCODE AS resCode, LEFT(CAST(TI.Descr AS NVARCHAR(MAX)),500) AS description, \r\n\t\t\t\t\t\t\tTI.LEDGERCODE AS ledgerCode, CASE WHEN TI.ISACTDETAIL=0 THEN 'No' ELSE 'Yes' END AS activityDetail, \r\n\t\t\t\t\t\t\tCASE WHEN TI.ISACTDETAIL=1 THEN TI.ACTNUMBER ELSE '' END AS activityCode, TI.SUPPCODE AS supplier, \r\n\t\t\t\t\t\t\tTI.CATEGORY AS resCategory, TI.REMARK AS Remark, TI.CURRENCY AS currency, TI.UNIT AS uom, TI.QTY AS finalQuantity, \r\n\t\t\t\t\t\t\tTI.FINALWASTE AS totalWaste, TI.PERIODQTY AS periodQuantity, TI.PERIODWASTE AS periodWaste, TI.RATE AS finalRate,\r\n\t\t\t\t\t\t\tTI.COSTRATE AS costRate, TI.BUYRATE AS buyRate, CASE WHEN TI.RATETYPE=1 THEN 'Final Rate' ELSE CASE WHEN TI.RATETYPE=2 THEN 'Cost Rate' ELSE 'Buy Rate' END END AS rateType, \r\n\t\t\t\t\t\t\tTI.AUTOUPDATE AS autoUpdateBuyRate, TI.ORDEREDQTY AS orderedQuantity, TI.ORDEREDAMOUNT AS orderedAmount\r\n\t\t\t\t\t\t\tFROM TENDERITEMS TI\r\n\t\t\t\t\t\t\tINNER JOIN CONTRACTS C ON C.CONTRID=TI.CONTRACT\r\n\t\t\t\t\t\t\tINNER JOIN PROJECTS P ON P.PROJID=C.PROJID\r\n\t\t\t\t\t\t\tWHERE C.CONTRNUMBER=@ContractNo AND P.BORGID=@OrgId";
		text2 = text + " " + text2;
		text2 += " ORDER BY TI.ItemID OFFSET @SkipRows ROWS\r\n                            FETCH NEXT 500 ROWS ONLY";
		DataSet dataSet = DatabaseAdapter.GetDataSet(text2, parms, shortNameFromClaim);
		long totalCount = long.Parse(dataSet.Tables[0].Rows[0]["TotalCount"].ToString());
		List<ResourceDetails> resourceDetails = Infrastructure.DataTableToList<ResourceDetails>(dataSet.Tables[1]);
		Resources resources = new Resources();
		resources.TotalCount = totalCount;
		resources.resourceDetails = resourceDetails;
		resources.SkipRows = SkipRows;
		return resources;
	}
}
