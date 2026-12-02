using System;
using System.Data;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Repositories;

public class TransactionsRepository : ITransactionsRepository
{
	public DataSet GetLedgerTransactions(int year, int period, long skipRows, string ledgerCode, string orgId, string shortName)
	{
		object[] parms = new object[10] { "@Year", year, "@Period", period, "@OrgId", orgId, "@SkipRows", skipRows, "@LedgerCode", ledgerCode };
		string text = " WHERE T.LEDGERCODE NOT IN (SELECT CONTROLFROMGL FROM CONTROLCODES WHERE CONTROLNAME IN ('Retained Income','Work In Progress') ) \r\n                                AND T.[Year] = @Year AND T.[Period] = @Period AND T.[OrgId] = @OrgId  ";
		string text2 = "SELECT COUNT(*) TotalCount FROM TRANSACTIONS AS T " + text;
		string text3 = "SELECT  T.TransID [TransactionID],CAST(T.[Year] AS INT) [Year], T.[Period],T.PDate [TransactionDate], RTRIM(T.BatchRef) [BatchReference], RTRIM(T.TransRef) [TransactionReference], RTRIM(T.MatchRef) MatchReference, \r\n                            RTRIM(T.[TransType]) [TransactionType],RTRIM(T.[Description]) [TransactionDescription], RTRIM(T.Allocation) Allocation,RTRIM(T.LedgerCode) LedgerCode, \r\n                            T.[Contract] [ContractCode], RTRIM(T.Activity) [ActivityCode],T.DivID [DivisionID], RTRIM(T.Credno) [CDSCode], RTRIM(T.Store) [StoreCode],RTRIM(T.Stockno) [StockCode], RTRIM(T.Plantno) [PlantNumber],\r\n                            B.Currency [HomeCurrency], T.Currency [TransactionCurrency], \r\n                            CASE WHEN T.Currency = B.CURRENCY THEN \r\n\t\t                            T.[Debit] - T.[Credit] \r\n\t                            ELSE\r\n\t\t                            CASE WHEN T.[Debit] >= T.[Credit]  THEN 1 ELSE -1 END *\r\n\t\t\t                            T.HomeCurrAmount \r\n\t\t                            END \r\n\t                            [TransactionValue] \r\n                            FROM TRANSACTIONS AS T \r\n                            INNER JOIN BORGS AS B ON T.OrgID = B.BORGID\r\n                            INNER JOIN LEDGERCODES ON T.LEDGERCODE = LEDGERCODES.LEDGERCODE \r\n                            " + text;
		if (!string.IsNullOrEmpty(ledgerCode))
		{
			text3 += " AND  T.[LedgerCode] = @LedgerCode ";
			text2 += " AND  T.[LedgerCode] = @LedgerCode ";
		}
		text3 = text2 + " " + text3;
		text3 += " ORDER BY T.[TransID] OFFSET @SkipRows ROWS\r\n                            FETCH NEXT 100 ROWS ONLY";
		return DatabaseAdapter.GetDataSet(text3, parms, shortName);
	}

	public DataSet GetTranscations(int year, int period, long skipRows, int transactionId, string orgId, string shortName)
	{
		object[] parms = new object[10] { "@Year", year, "@Period", period, "@OrgId", orgId, "@SkipRows", skipRows, "@TransactionID", transactionId };
		string text = " WHERE T.LEDGERCODE NOT IN (SELECT CONTROLFROMGL FROM CONTROLCODES WHERE CONTROLNAME IN ('Retained Income','Work In Progress') ) \r\n                                AND T.[Year] = @Year AND T.[Period] = @Period AND T.[OrgId] = @OrgId  ";
		string text2 = "SELECT COUNT(*) TotalCount FROM TRANSACTIONS AS T " + text;
		string text3 = "SELECT T.TransID [TransactionID], T.TranGrp [TransactionGroup], T.OrgID [OrgID], CAST(T.[Year] AS INT) [Year], T.[Period], T.PDate [TransactionDate], RTRIM(T.BatchRef) [BatchReference],\r\n                                CASE WHEN RTRIM(T.TransRefExt) IS NULL THEN RTRIM(T.TransRef) ELSE CASE WHEN RTRIM(T.TransRefExt) ='' THEN RTRIM(T.Transref) ELSE RTRIM(T.TRansRefExt) END END TransactionReference, RTRIM(T.[TransType]) [TransactionType],\r\n\t\t\t\t                RTRIM(T.Allocation) [Allocation], RTRIM(T.LedgerCode) LedgerCode, T.[Contract] [ContractCode], RTRIM(T.Activity) [ActivityCode], Replace (Replace(Replace (Replace (Replace (Replace (T.Description,\r\n                                char(9),' '), char(160),' '),';',' '), char(13),' '), char(10),' '),'','') [TransactionDescription], T.Currency [TransactionCurrency], T.Debit [Debit], T.Credit [Credit],\r\n                                CASE WHEN T.Currency = B.CURRENCY THEN T.[Debit] - T.[Credit] ELSE CASE WHEN T.Currency <> B.CURRENCY AND T.[Debit] > 0 THEN ABS(T.HomeCurrAmount) ELSE -ABS(T.HomeCurrAmount) END END [TransactionValue],\r\n\t\t\t\t\t\t\t\tRTRIM(T.Credno) [CDSCode], RTRIM(T.Store) [StoreCode], RTRIM(T.Stockno) [StockCode], RTRIM(T.Plantno) [PlantNumber], CASE WHEN T.DivID = -1 THEN '' ELSE T.DivID END [DivisionID], T.Quantity [Quantity],\r\n\t\t\t\t\t\t\t\tT.Age [Age], Isnull(T.RECEIVEDDATE,'') [ReceivedDate], T.SYSDATE [SysDate]\r\n                            FROM TRANSACTIONS AS T \r\n                            INNER JOIN BORGS AS B ON T.OrgID = B.BORGID\r\n                            INNER JOIN LEDGERCODES ON T.LEDGERCODE = LEDGERCODES.LEDGERCODE\r\n                            " + text;
		if (transactionId != -1)
		{
			text3 += " AND  T.[TransID] = @TransactionID ";
			text2 += " AND  T.[TransID] = @TransactionID ";
		}
		text3 = text2 + " " + text3;
		text3 += " ORDER BY T.[TransID] OFFSET @SkipRows ROWS\r\n                            FETCH NEXT 500 ROWS ONLY";
		return DatabaseAdapter.GetDataSet(text3, parms, shortName);
	}

	public DataSet GetSubCRecons(DateTime? lastEdited, bool unpostedOnly, string contractNumber, bool activeOnly, long skipRows, string orgId, string shortName)
	{
		object[] parms = new object[12]
		{
			"@OrgId", orgId, "@SkipRows", skipRows, "@LastEdited", lastEdited, "@ActiveOnly", activeOnly, "@UnpostedOnly", unpostedOnly,
			"@ContractNumber", contractNumber
		};
		string text = "SELECT COUNT(*) TotalCount FROM SUBCRECONS SR Where OrgID = @OrgID ";
		string text2 = "Select ReconID, OrgID, C.ContrNumber, SC.SubNumber, SC.SubName, A.ActNumber, A.ActName, OrderNo, Package, ValNo, Certno, ContValue, \r\n            RevBudget, WorkDoneTot, WorkDonePrev, WorkDoneThisMonth, EscalationTot, EscalationPrev, EscalationThisMonth, MOSTot, MOSPRev, MOSThisMonth, AdditionalTot, \r\n            AdditionalPrev, AdditionalThisMonth, BFWDTot, BFWDPrev, BFWDThisMonth, VATTot, VATPrev, VATThisMonth, DiscountTot, DiscountPrev, DiscountThisMonth, \r\n            AdvanceTot, AdvancePrev, AdvanceThisMonth, RetentionTot, RetentionPrev, RetentionThisMonth, RetReleaseDate, ContraTot, ContraPrev, ContraThisMonth, \r\n            WithholdTot, WithholdPrev, WithholdThisMonth, OhrTot, OhrPrev, OhrThisMonth, AmountDue, PrevPaid, TotDue, WCATot, WCAPrev, WCAThisMonth, UIFTot, UIFPrev, \r\n            UIFThisMonth, SDLTot, SDLPrev, SDLThisMonth, CONVERT(nvarchar(10), SR.ExPaymentDate, 103) AS ExpectedPaymentDate, CONVERT(nvarchar(10), SR.PostDate, 103) AS ValuationDate,\r\n            CONVERT(nvarchar(10), SR.ReceivedDate, 103) AS ReceivedDate, CONVERT(nvarchar(10), SR.ResponseDate, 103) AS ResponseDate, SR.Submitted AS SubmittedForApproval,\r\n            SR.WfValueApproved AS WorkflowValueApproved, SR.Approved AS FullyApproved, SR.Rejected AS Rejected\r\n            From SUBCRECONS SR\r\n            Inner join CONTRACTS C on C.ContrID=SR.Contract\r\n            Inner join SUBCONTRACTORS SC on SC.SubID=SR.SubConNumber\r\n            Left outer join ACTIVITIES A on A.ActID=SR.Activity\r\n            Where OrgID = @OrgID ";
		if (lastEdited.HasValue)
		{
			text2 += " AND  ISNULL(SR.LogDateTime,GETDATE()) >= @LastEdited ";
			text += " AND  ISNULL(SR.LogDateTime,GETDATE()) >= @LastEdited ";
		}
		text2 += "AND ((@ActiveOnly = 1 AND SR.LPosted = 0) OR (@ActiveOnly = 0 AND SR.LPosted IN (0, 1)))";
		text += "AND ((@ActiveOnly = 1 AND SR.LPosted = 0) OR (@ActiveOnly = 0 AND SR.LPosted IN (0, 1)))";
		text2 += "AND (@UnpostedOnly = 0 OR (@UnpostedOnly = 1 AND SR.Posted = 0))";
		text += "AND (@UnpostedOnly = 0 OR (@UnpostedOnly = 1 AND SR.Posted = 0))";
		text2 += "AND (@ContractNumber IS NULL OR SR.Contract = (SELECT ContrID FROM CONTRACTS WHERE ContrNumber = @ContractNumber))";
		text += "AND (@ContractNumber IS NULL OR SR.Contract = (SELECT ContrID FROM CONTRACTS WHERE ContrNumber = @ContractNumber))";
		text2 = text + " " + text2;
		text2 += " ORDER BY SR.[ReconID] OFFSET @SkipRows ROWS\r\n                            FETCH NEXT 500 ROWS ONLY";
		return DatabaseAdapter.GetDataSet(text2, parms, shortName);
	}

	public DataTable GetAccruals(string accrualDate, string alloc, long skipRows, string orgId, string userId, string shortName)
	{
		object[] parms = new object[10]
		{
			"@AccrualDate",
			accrualDate ?? "",
			"@Alloc",
			alloc ?? "",
			"@SkipRows",
			skipRows,
			"@OrgId",
			orgId,
			"@UserId",
			userId
		};
		string sql = "\r\n            Declare @Date nvarchar(10)= @AccrualDate\r\n            Declare @allocation nvarchar(15) = @Alloc\r\n            Declare @showInactiveContracts bit = 0\r\n            Declare @ledgerFrom nvarchar(10) = null\r\n            Declare @ledgerTo nvarchar(10) = null\r\n            Declare @credNoFrom nvarchar(10) = null\r\n            Declare @credNoTo nvarchar(10) = null\r\n            Declare @contracts nvarchar(max) = null\r\n            Declare @includePendingInvoices bit = 0\r\n            Declare @apiOrgID int = @OrgId\r\n            Declare @apiUserId int = @UserId\r\n            DECLARE @Skip BIGINT = @SkipRows\r\n            DECLARE @Take INT = 1000\r\n\r\n            ;WITH AccrualsCTE AS (\r\n            SELECT \r\n            ROW_NUMBER() OVER (ORDER BY PDATE DESC, TRANSREF) AS RowNum,\r\n            TRANSID AS TransID,\r\n            BORGID AS OrgID,\r\n            ACCRUAL AS AccrualType,\r\n            PDATE AS Date,\r\n            BATCHREF AS BatchRef,\r\n            TRANSREF AS TransRef,\r\n            ALLOCATION AS Allocation,\r\n            LEDGERCODE AS LedgerCode,\r\n            DESCRIPTION AS Description,\r\n            CURRENCY AS Currency,\r\n            DEBIT AS Debit,\r\n            CREDIT AS Credit,\r\n            HOMEAMOUNT AS HomeCurrAmt,\r\n            CONTRACT AS ContractNo,\r\n            ACTNUMBER AS ActNo,\r\n            DIV AS DivId,\r\n            PLANTNO AS PlantNo,\r\n            PLANTANDEQDIVID AS PlantDivID,\r\n            CREDNO AS CredNo,\r\n            CREDREC AS CredName,\r\n            DEBTREC AS DebtName,\r\n            SUBBREC AS SubName,\r\n            STORE AS Store,\r\n            STOCKNO AS StockNo,\r\n            UNIT AS Uom,\r\n            QUANTITY AS Qty,\r\n            RATE AS Rate,\r\n            ORDERNO AS OrderNo,\r\n            GRNNO AS GrnNo,\r\n            DELNO AS DlvrNo,\r\n            VATID AS VatCode\r\n            FROM \r\n                getAccrualsTable(\r\n                    1,\r\n                    CASE \r\n                        WHEN @Date IS NULL OR LTRIM(RTRIM(@Date)) = '' THEN GETDATE()\r\n                        ELSE CONVERT(DATETIME, @Date, 103) \r\n                    END,\r\n                    @apiOrgID,\r\n                    @allocation,\r\n                    1,\r\n                    NULL, NULL, NULL, NULL, NULL,\r\n                    0,\r\n                    @apiOrgID,\r\n                    @apiUserId\r\n                )\r\n            )\r\n            SELECT *, (SELECT COUNT(*) FROM AccrualsCTE) AS TotalCount\r\n            FROM AccrualsCTE\r\n            WHERE RowNum > @Skip AND RowNum <= (@Skip + @Take)\r\n            ORDER BY RowNum\r\n            ";
		return DatabaseAdapter.GetTable(sql, parms, shortName);
	}
}
