using System.Collections.Generic;
using System.Data;
using DelvinsmartWebAPI.Data;
using DelvinsmartWebAPI.Models.Generic;
using DelvinsmartWebAPI.Models.PayrollLookup;
using DelvinsmartWebAPI.Models.Plant;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DelvinsmartWebAPI.Controllers;

[Authorize]
[ApiController]
[Produces("application/json", new string[] { })]
public class PlantController : Controller
{
	[Route("api/Plant/CreatePlantSMRreadings")]
	[HttpPost]
	public PlantReadingResult CreatePlantSMRreadings(PlantSMR plantSMRDTO)
	{
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		PlantSMR plantSMR = Infrastructure.HtmlEncodeClass(plantSMRDTO);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Plant", "CreatePlantSMRreadings");
		PlantReadingResult plantReadingResult = new PlantReadingResult();
		plantReadingResult.plantReadingErrors = new List<InsertErrors>();
		object[] parms = new object[10] { "@BorgID", orgIdFromClaim, "@PeNumber", plantSMR.Plant, "@Pltrdateofreading", plantSMR.Dated, "@Pltrsmr", plantSMR.SMR, "@UserId", valueFromClaim };
		string sql = "DECLARE @PLTRID INT\r\n                             DECLARE @ErrTbl TABLE (RowNumber INT, RowError NVARCHAR(100))\r\n\r\n                           IF (SELECT COUNT(*) FROM @ErrTbl WHERE RowError <> '') = 0\r\n                             BEGIN\r\n                                    SELECT @PltRID = PLTRID FROM PLANTREADINGS WHERE PLTRID = @PltRID\r\n\r\n                                    IF (@PLTRID IS NOT NULL)\r\n                                        BEGIN\r\n                                            SET NOCOUNT ON\r\n                                            UPDATE PLANTREADINGS SET\r\n                                                   [PeNumber] = @PeNumber,\r\n                                                   [Pltrdateofreading] = @Pltrdateofreading,\r\n                                                   [Pltrsmr] = @Pltrsmr,\r\n                                                   [UserID] =  @Userid\r\n                                            WHERE [PLTRID]= @PLTRID\r\n\t\t\t\t                        SET NOCOUNT OFF\r\n                                      END\r\n                                   ELSE\r\n                                       BEGIN\r\n\t\t\t\t\t                     SET NOCOUNT ON \r\n                                        INSERT [PLANTREADINGS]([PeNumber],[Pltrdateofreading],[Pltrsmr],[Pltrunit],[UserID])\r\n                                                   \r\n                                           VALUES        \r\n                                               (@PeNumber,@Pltrdateofreading,@Pltrsmr,'',@Userid)\r\n                                            SET NOCOUNT OFF\r\n                                            SELECT @PLTRID =  SCOPE_IDENTITY() \r\n                                        END \r\n\t\t\t\t                        SELECT @PLTRID AS PLTRID            \r\n                                     END\r\n                               ELSE \r\n\t                        BEGIN\r\n\t\t                        SELECT NULL AS PLTRID\r\n\t\t                        SELECT * FROM @ErrTbl WHERE RowError <> ''\r\n\t                        END \r\n            ";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql, parms, shortNameFromClaim);
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		int result = -1;
		int.TryParse(dataRow["PltRID"].ToString(), out result);
		plantReadingResult.PltRID = result;
		if (dataSet.Tables.Count == 2)
		{
			plantReadingResult.plantReadingErrors = Infrastructure.DataTableToList<InsertErrors>(dataSet.Tables[1]);
		}
		else
		{
			Infrastructure.CreateLogEntry(User.Identity, "Inserted/Updated " + plantSMR.Plant);
		}
		return plantReadingResult;
	}

	[Route("api/Plant/CreatePlantHireReturns")]
	[HttpPost]
	public PlantHireReturnResult CreatePlantHireReturns(PlantHireReturns plantHireReturnsDTO)
	{
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		PlantHireReturns plantHireReturns = Infrastructure.HtmlEncodeClass(plantHireReturnsDTO);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Plant", "CreatePlantHireReturns");
		PlantHireReturnResult plantHireReturnResult = new PlantHireReturnResult();
		plantHireReturnResult.PlantHireReturnErrors = new List<InsertErrors>();
		object[] parms = new object[48]
		{
			"@Hirehnumber", plantHireReturns.PlantHireNumber, "@Penumber", plantHireReturns.PlantNumber, "@Hireryear", plantHireReturns.Year, "@Hirerperiod", plantHireReturns.Period, "@Hirernumber", plantHireReturns.ReferenceNumber,
			"@Materialcode", plantHireReturns.Material, "@Catprod1", plantHireReturns.Productivity1, "@Catprod2", plantHireReturns.Productivity2, "@Catprod3", plantHireReturns.Productivity3, "@Hirerfromdate", plantHireReturns.FromDate,
			"@Hirertodate", plantHireReturns.ToDate, "@Hirerq1", plantHireReturns.Quantity1, "@Hirerq2", plantHireReturns.Quantity2, "@Hirerq3", plantHireReturns.Quantity3, "@Hirerq4", plantHireReturns.Quantity4,
			"@Hirerq5", plantHireReturns.Quantity5, "@Actnumber", plantHireReturns.ActivityNumber, "@Vattype", plantHireReturns.VatType, "@Hirersmrdate", plantHireReturns.SmrDate, "@Hirersmrreading", plantHireReturns.SmrReading,
			"@Supersedepenhours", plantHireReturns.OverridePenaltyHours, "@Hirerpenaltyhours", plantHireReturns.PenaltyHours, "@Additionalnotes", plantHireReturns.AdditionalNotes, "@OrgId", orgIdFromClaim
		};
		string sql = "DECLARE @DID INT\r\n                            DECLARE @ErrTbl TABLE (RowNumber INT, RowError NVARCHAR(100))\r\n\r\n                            IF NOT EXISTS (SELECT ACTNUMBER FROM ACTIVITIES WHERE ACTNUMBER = @Actnumber ) \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Activity Code does not exist')\r\n\t                            END \r\n                            IF NOT EXISTS (SELECT VATID FROM VATTYPES WHERE VATID = @Vattype) \r\n\t                            BEGIN\r\n\t\t                            INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Vat ID does not exist')\r\n\t                            END \r\n                             \r\n                            IF NOT EXISTS (SELECT 1 FROM PlantHireHeader WHERE HireHNumber = @Hirehnumber AND BorgID = @OrgId)\r\n                                BEGIN   \r\n                                    INSERT INTO @ErrTbl(RowNumber, RowError) VALUES(0,'Plant Hire Number not found')\r\n                                END\r\n                            \r\n                            IF NOT EXISTS (SELECT 1 FROM PLANTANDEQ WHERE PeNumber = @Penumber AND PeStatus = 0 AND BorgID = @OrgId)\r\n                                BEGIN\r\n                                    INSERT INTO @ErrTbl(RowNumber, RowError) VALUES(0,'Plant not found or inactive')\r\n                                END\r\n\r\n                            IF (@Materialcode IS NOT NULL AND @Materialcode <> '' AND NOT EXISTS (SELECT 1 FROM PLANTMATERIALS WHERE CODE = @Materialcode))\r\n                                BEGIN\r\n                                    INSERT INTO @ErrTbl(RowNumber, RowError) VALUES(0,'Material not found')\r\n                                END\r\n\r\n                            IF (@Hirertodate < @Hirerfromdate)\r\n                                BEGIN\r\n                                    INSERT INTO @ErrTbl(RowNumber, RowError) VALUES(0,'From Date must be before To Date')\r\n                                END\r\n                            \r\n                            IF EXISTS(SELECT 1 FROM PlantHireDetail WHERE HireHNumber = @Hirehnumber AND PeNumber = @Penumber AND HIRERREMOVE = 1)\r\n                                BEGIN\r\n                                    INSERT INTO @ErrTbl(RowNumber, RowError) VALUES(0,'Plant Number has been removed from this Hire Requisition, can not import new returns.')\r\n                                END\r\n\r\n                            IF EXISTS(SELECT 1 FROM PlantHireHeader PHH WHERE PHH.HireHNumber = @Hirehnumber AND PHH.HireHAllocation = 'IPH' AND @Vattype <> 'Z')\r\n                               BEGIN\r\n                                    INSERT INTO @ErrTbl(RowNumber, RowError) VALUES(0,'Z type VAT must be used for Internal Plant Hire')\r\n                               END\r\n                            \r\n    \r\n                             IF (SELECT COUNT(*) FROM @ErrTbl WHERE RowError <> '') = 0\r\n                             BEGIN\r\n                                 BEGIN TRY\r\n                                       BEGIN TRANSACTION\r\n\r\n                                    SELECT @DID = DID FROM UDITEMP_REQPLANTHIRERETURNSHEAD WHERE DID = @DID\r\n                            \r\n                                    IF (@DID IS NOT NULL)\r\n                                      BEGIN\r\n                                        SET NOCOUNT ON\r\n                                        UPDATE [UDITEMP_REQPLANTHIRERETURNSHEAD] SET\r\n                                           [Hirehnumber] = @Hirehnumber,\r\n                                           [Penumber] = @Penumber,\r\n                                           [Hireryear] = @Hireryear,\r\n                                           [Hirerperiod] = @Hirerperiod,\r\n                                           [Hirernumber] = @Hirernumber,\r\n                                           [Materialcode] = @Materialcode,\r\n                                           [Catprod1] = @Catprod1,\r\n                                           [Catprod2] = @Catprod2,\r\n                                           [Catprod3] = @Catprod3,\r\n                                           [Hirerfromdate] = @Hirerfromdate,\r\n                                           [Hirertodate] = @Hirertodate,\r\n                                           [Hirerq1] = @Hirerq1,\r\n                                           [Hirerq2] = @Hirerq2,\r\n                                           [Hirerq3] = @Hirerq3,\r\n                                           [Hirerq4] = @Hirerq4,\r\n                                           [Hirerq5] = @Hirerq5,\r\n                                           [ActNumber] = @Actnumber,\r\n                                           [Vattype] = @Vattype,\r\n                                           [Hirersmrdate] = @Hirersmrdate,\r\n                                           [Hirersmrreading] = @Hirersmrreading,\r\n                                           [Supersedepenhours] = @Supersedepenhours,\r\n                                           [Hirerpenaltyhours] = @Hirerpenaltyhours,\r\n                                           [Additionalnotes] = @Additionalnotes\r\n                                            WHERE [DID]= @DID\r\n\t\t\t\t                        SET NOCOUNT OFF\r\n                                       END\r\n                                    ELSE\r\n                                    BEGIN\r\n\t\t\t\t\t                    SET NOCOUNT ON \r\n                                        INSERT [UDITEMP_REQPLANTHIRERETURNSHEAD]([Hirehnumber],[Penumber],[Hireryear],[Hirerperiod],[Hirernumber],[Materialcode],[Catprod1],[Catprod2],[Catprod3],\r\n                                                                                 [Hirerfromdate],[Hirertodate],[Hirerq1],[Hirerq2],[Hirerq3],[Hirerq4],[Hirerq5],[ActNumber],[Vattype],[Hirersmrdate],[Hirersmrreading],\r\n                                                                                 [Supersedepenhours],[Hirerpenaltyhours],[Additionalnotes])\r\n                                                                  VALUES        \r\n                                                                        (@Hirehnumber,@Penumber,@Hireryear,@Hirerperiod,@Hirernumber,@Materialcode,@Catprod1,@Catprod2,@Catprod3,@Hirerfromdate,\r\n                                                                         @Hirertodate,@Hirerq1,@Hirerq2,@Hirerq3,@Hirerq4,@Hirerq5,@Actnumber,@Vattype,@Hirersmrdate,@Hirersmrreading,@Supersedepenhours,\r\n                                                                        @Hirerpenaltyhours,@Additionalnotes)\r\n                                                        SET NOCOUNT OFF\r\n                                            SELECT @DID =  SCOPE_IDENTITY() \r\n\t\t\t\t                        SELECT @DID AS DID              \r\n                                    END\r\n                                    BEGIN\r\n                                         INSERT INTO REQPLANTHIRERETURNSHEAD (HireRNumber, HireHNumber, PeNumber, HireRFromDate, HireRToDate,\r\n                                                                                HireRQ1, HireRQ2, HireRQ3, HireRQ4, HireRQ5, HireRPenaltyHours,\r\n                                                                                ActNumber, HireRSMRReading, HireRSMRDate, VATTYPE, HireRPeriod,\r\n                                                                                HireRYear, SupersedePenHours, MATERIALCODE, CATPROD1, CATPROD2, CATPROD3,\r\n                                                                                ADDITIONALNOTES)\r\n                                            SELECT Hirernumber, Hirehnumber, Penumber, Hirerfromdate, Hirertodate,\r\n                                                    Hirerq1, Hirerq2, Hirerq3, Hirerq4, Hirerq5, Hirerpenaltyhours,\r\n                                                    ActNumber, Hirersmrreading, Hirersmrdate, Vattype, Hirerperiod,\r\n                                                    Hireryear, Supersedepenhours, ISNULL(Materialcode, ''), Catprod1, Catprod2, Catprod3,\r\n                                                    Additionalnotes\r\n                                            FROM UDITEMP_REQPLANTHIRERETURNSHEAD\r\n                                            WHERE DID = @DID\r\n                                    END\r\n                                    \r\n                                    UPDATE REQPLANTHIRERETURNSHEAD\r\n                                        SET VATTYPE = RTRIM(VATID) + '|' + CAST(CAST(VATPERC AS INT) AS NVARCHAR(10))\r\n                                        FROM UDITEMP_REQPLANTHIRERETURNSHEAD T\r\n                                        INNER JOIN VATTYPES  ON T.VATTYPE = VATTYPES.VATID AND VATTYPES.BORGID = @OrgId\r\n                                        WHERE REQPLANTHIRERETURNSHEAD.ID = @DID\r\n\r\n                                        \r\n                                   DECLARE @UseMaterials BIT = ISNULL((SELECT TOP 1 USEMATERIALS FROM PlantHireVariables WHERE BORGID IN (-1,@OrgId) ORDER BY BORGID DESC), 0)\r\n\r\n                                   IF @UseMaterials = 0\r\n                                      BEGIN\r\n                                            UPDATE REQPLANTHIRERETURNSHEAD\r\n                                            SET [MATERIALCODE] = '', [CATPROD1] = 0, [CATPROD2] = 0, [CATPROD3] = 0\r\n                                            FROM UDITEMP_REQPLANTHIRERETURNSHEAD \r\n                                            WHERE REQPLANTHIRERETURNSHEAD.ID = @DID\r\n                                      END\r\n                                      ELSE\r\n                                      BEGIN\r\n                                           UPDATE REQPLANTHIRERETURNSHEAD\r\n                                            SET [MATERIALCODE]= PHD.[MATERIALCODE],\r\n                                                [CATPROD1] = CASE WHEN PC.CATPRODUSE1=0 THEN 0 ELSE T.[CATPROD1] END,\r\n                                                [CATPROD2] = CASE WHEN PC.CATPRODUSE2=0 THEN 0 ELSE T.[CATPROD2] END,\r\n                                                [CATPROD3] = CASE WHEN PC.CATPRODUSE3=0 THEN 0 ELSE T.[CATPROD3] END\r\n                                            FROM UDITEMP_REQPLANTHIRERETURNSHEAD T\r\n                                            INNER JOIN PLANTHIREDETAIL PHD ON PHD.HireHNumber = T.HireHNumber AND PHD.PeNumber = LTRIM(T.PeNumber)\r\n                                            LEFT JOIN PLANTCATEGORIES PC ON PHD.CatID=PC.CatID\r\n                                            WHERE REQPLANTHIRERETURNSHEAD.ID = @DID AND ISNULL(T.MATERIALCODE,'') = ''\r\n                                        END\r\n\r\n                                        INSERT INTO PlantHireDetail(HireHNumber, PeNumber, HireDDateOnSite, HireDDateOfSite, CatID,\r\n                                            PeRate1, PeRate2, PeRate3, PeRate4, PeRate5,HireRDayMin, HireRWeekMin, HireRMonthMin, HireFlag, HireRRemove)\r\n                                        SELECT\r\n                                            H.HireHNumber,\r\n                                            LTRIM(PAQ.PeNumber),\r\n                                            H.HireHStartDate,\r\n                                            H.HireHEndDate,\r\n                                            PAQ.CatID,\r\n                                            ISNULL(NULLIF(PHR.HireRate1,0), ISNULL(NULLIF(PHRP.HireRate1,0), PCAT.CatRate1)),\r\n                                            ISNULL(NULLIF(PHR.HireRate2,0), ISNULL(NULLIF(PHRP.HireRate2,0), PCAT.CatRate2)),\r\n                                            ISNULL(PHR.HireRate3, ISNULL(PHRP.HireRate3, PCAT.CatRate3)),\r\n                                            ISNULL(PHR.HireRate4, ISNULL(PHRP.HireRate4, PCAT.CatRate4)),\r\n                                            ISNULL(PHR.HireRate5, ISNULL(PHRP.HireRate5, PCAT.CatRate5)),\r\n                                            ISNULL(ISNULL(PHR.HireRMonthMin, ISNULL(PHRP.HireRDayMin, PCAT.HireRDayMin)), 0),\r\n                                            ISNULL(ISNULL(PHR.HireRWeekMin, ISNULL(PHRP.HireRWeekMin, PCAT.HireRWeekMin)), 0),\r\n                                            ISNULL(ISNULL(PHR.HireRDayMin, ISNULL(PHRP.HireRMonthMin, PCAT.HireRMonthMin)), 0),\r\n                                            ISNULL(ISNULL(PHR.HireFlag, ISNULL(PHRP.HireFlag,1)),1),\r\n                                            0\r\n                                        FROM PlantHireHeader H\r\n                                        INNER JOIN UDITEMP_REQPLANTHIRERETURNSHEAD T ON H.HireHNumber = T.HireHNumber\r\n                                        INNER JOIN PLANTANDEQ PAQ ON PAQ.PeNumber = T.PeNumber\r\n                                        INNER JOIN REQPLANTHIRERETURNSHEAD D ON H.HireHNumber = D.HireHNumber \r\n                                        LEFT JOIN PlantHireRates PHRP ON 2 = PHRP.HireFlag AND PHRP.PeNumber = PAQ.PeNumber\r\n                                        LEFT JOIN PlantHireRates PHR ON PAQ.PeNumber = PHR.PeNumber\r\n                                            AND (\r\n                                                (H.HIREHALLOCATION = 'EPH' AND PHR.HireFlag = 3 AND PHR.DebtNumber = H.DebtNumber)\r\n                                                OR (H.HIREHALLOCATION = 'PHO' AND PHR.HireFlag = 4 AND PHR.DivID = H.DivIDTo)\r\n                                                OR (H.HIREHALLOCATION = 'IPH' AND PHR.HireFlag = 5 AND PHR.ContractNum = H.ContrNumber)\r\n                                            )\r\n                                        LEFT JOIN PLANTHireFlag PHRP_F ON ISNULL(ISNULL(PHR.HireFlag, ISNULL(PHRP.HireFlag,1)), 1) = PHRP_F.HireFID\r\n                                        LEFT JOIN PlantHireFlag PHR_F ON PHR_F.HireFID = ISNULL(ISNULL(PHR.HireFlag, ISNULL(PHRP.HireFlag,1)), 1)\r\n                                        LEFT JOIN PLANTCATEGORIES PCAT ON PCAT.CatID = PAQ.CatID\r\n                                        LEFT JOIN PLANTHIREDETAIL PHD ON PHD.HireHNumber = H.HireHNumber AND PHD.PeNumber = LTRIM(PAQ.PeNumber)\r\n                                        WHERE\r\n                                            T.DID = @DID\r\n                                            AND PAQ.BorgID = @OrgId\r\n                                            AND PAQ.PeStatus = 0\r\n                                            AND PHRP_F.HireFID <> 0\r\n                                            AND ISNULL(PHD.HireHNumber, '') = ''\r\n\r\n                               COMMIT TRANSACTION\r\n                               END TRY\r\n                               BEGIN CATCH\r\n                                    ROLLBACK TRANSACTION;\r\n                                    THROW\r\n                                END CATCH\r\n                            END\r\n                            ELSE \r\n\t                        BEGIN\r\n\t\t                        SELECT NULL AS DID\r\n\t\t                        SELECT * FROM @ErrTbl WHERE RowError <> ''\r\n\t                        END \r\n            ";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql, parms, shortNameFromClaim);
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		int result = -1;
		int.TryParse(dataRow["Did"].ToString(), out result);
		plantHireReturnResult.Did = result;
		if (dataSet.Tables.Count == 2)
		{
			plantHireReturnResult.PlantHireReturnErrors = Infrastructure.DataTableToList<InsertErrors>(dataSet.Tables[1]);
		}
		else
		{
			Infrastructure.CreateLogEntry(User.Identity, "Inserted/Updated " + plantHireReturns.PlantNumber);
		}
		return plantHireReturnResult;
	}

	[Route("api/Plant/CreateWorkshopLabour")]
	[HttpPost]
	public WorkshopLabourResult CreateWorkshopLabour(WorkshopLabour workshopLabourDTO)
	{
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		WorkshopLabour workshopLabour = Infrastructure.HtmlEncodeClass(workshopLabourDTO);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Plant", "CreateWorkshopLabour");
		WorkshopLabourResult workshopLabourResult = new WorkshopLabourResult();
		workshopLabourResult.workshopLabourErrors = new List<InsertErrors>();
		if (workshopLabour.Allocation != null)
		{
			CostAllocationTypes costAllocationTypes = new CostAllocationTypes();
			ScreenLookup screenLookup = costAllocationTypes.CheckExists(workshopLabour.Allocation);
			if (screenLookup == null)
			{
				workshopLabourResult.workshopLabourErrors.Add(new InsertErrors
				{
					RowNumber = 0,
					RowError = "Invalid Allocation"
				});
			}
			else
			{
				workshopLabour.Allocation = screenLookup.Code;
				LedgerCodes ledgerCodes = new LedgerCodes(shortNameFromClaim, workshopLabour.Allocation);
				switch (workshopLabour.Allocation)
				{
				case "Contracts":
					if (workshopLabour.ContractNumber == null || workshopLabour.ContractNumber == "" || workshopLabour.LedgerCode == null || workshopLabour.LedgerCode == "" || workshopLabour.ActivityNumber == null || workshopLabour.ActivityNumber == "")
					{
						workshopLabourResult.workshopLabourErrors.Add(new InsertErrors
						{
							RowNumber = 0,
							RowError = "Allocation = 'Contracts' - ContractNumber + LedgerCode + ActivityNumber required"
						});
					}
					break;
				case "Plant":
					if (workshopLabour.PlantNumber == null || workshopLabour.PlantNumber == "")
					{
						workshopLabourResult.workshopLabourErrors.Add(new InsertErrors
						{
							RowNumber = 0,
							RowError = "Allocation =  'Plant' - LedgerCode + PlantNumber required"
						});
					}
					break;
				case "Overheads":
					if (workshopLabour.PlantNumber == null || workshopLabour.PlantNumber == "" || !workshopLabour.DivisionCode.HasValue)
					{
						workshopLabourResult.workshopLabourErrors.Add(new InsertErrors
						{
							RowNumber = 0,
							RowError = "Allocation =   'Overheads' - LedgerCode + DivisionCode required"
						});
					}
					break;
				case "Balance Sheet":
					if (workshopLabour.LedgerCode == null || workshopLabour.LedgerCode == "")
					{
						workshopLabourResult.workshopLabourErrors.Add(new InsertErrors
						{
							RowNumber = 0,
							RowError = "Allocation = 'Balance Sheet' - LedgerCode required"
						});
					}
					break;
				case "JobCard":
					if (workshopLabour.JobCardCode == null || workshopLabour.JobCardCode == "")
					{
						workshopLabourResult.workshopLabourErrors.Add(new InsertErrors
						{
							RowNumber = 0,
							RowError = "Allocation = 'JobCard' - JobCardCode + LedgerCode required"
						});
					}
					break;
				}
			}
		}
		object[] parms = new object[46]
		{
			"@Borgidhome", orgIdFromClaim, "@Borgidto", workshopLabour.ReceivingCompany, "@Dividworkshop", workshopLabour.Workshop, "@Lcdate", workshopLabour.Date, "@Lcallocation", workshopLabour.Allocation,
			"@Penumber", workshopLabour.PlantNumber, "@Contractid", workshopLabour.ContractNumber, "@Dividto", workshopLabour.DivisionCode, "@Debtnumber", workshopLabour.Debtnumber, "@Jobcardid", workshopLabour.JobCardCode,
			"@Actnumber", workshopLabour.ActivityNumber, "@Lcledgercode", workshopLabour.LedgerCode, "@Lcdescription", workshopLabour.Description, "@Userid", valueFromClaim, "@Lcsmrunit", workshopLabour.SmrUnit,
			"@Lcsmr", workshopLabour.Smr, "@Lcunit", workshopLabour.Unit, "@Lcquantity", workshopLabour.Quantity, "@Lcrate", workshopLabour.Rate, "@Lcdiscount", workshopLabour.Discount,
			"@Lccurrency", workshopLabour.Currency, "@Lcvattype", workshopLabour.VatType, "@Lctechnician", workshopLabour.Name
		};
		string sql = "DECLARE @LCID INT, @VATPERC DECIMAL(10, 2)\r\n                             DECLARE @ErrTbl TABLE (RowNumber INT, RowError NVARCHAR(100))\r\n\r\n                            SELECT @VATPERC = VATPERC from VATTYPES WHERE BORGID = @Borgidhome\r\n\r\n                            IF @Lcallocation IS NULL\r\n                            BEGIN\r\n                                INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Please enter a Allocation')\r\n                            END\r\n                            IF @Dividworkshop IS NULL\r\n                            BEGIN\r\n                                INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Please enter a Workshop')\r\n                            END\r\n                            IF @Lcledgercode IS NULL\r\n                            BEGIN\r\n                                INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Please enter a Ledger Code')\r\n                            END\r\n                            IF @Lcdescription IS NULL\r\n                            BEGIN\r\n                                INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Please enter a Description')\r\n                            END\r\n                            IF (@Lcquantity = 0) \r\n\t                        BEGIN\r\n\t\t                        INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Please enter a valid number for the Quantity')\r\n\t                        END \r\n                            IF (@Lcrate = 0) \r\n\t                        BEGIN\r\n\t\t                        INSERT INTO @ErrTbl (RowNumber,RowError) VALUES (0,'Please enter a valid number for the Rate')\r\n\t                        END \r\n                            IF NOT EXISTS (SELECT DIVID FROM DIVISIONS WHERE DIVISIONS.DIVID = @Dividto ) \r\n\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\tINSERT INTO @ErrTbl (RowNumber,RowError) VALUES (-1,'Invalid Division Code')\r\n\t\t\t\t\t\t\tEND\r\n                            IF NOT EXISTS (SELECT LEDGERCODE FROM LEDGERCODES WHERE LEDGERCODES.LEDGERCODE = @Lcledgercode ) \r\n\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\tINSERT INTO @ErrTbl (RowNumber,RowError) VALUES (-1,'Invalid Ledger Code')\r\n\t\t\t\t\t\t\tEND\r\n\r\n                             IF (SELECT COUNT(*) FROM @ErrTbl WHERE RowError <> '') = 0\r\n                             BEGIN\r\n                                    SELECT @LCID = LCID FROM JOBCARDLABCOST WHERE LCID = @LCID\r\n\r\n                                    IF (@LCID IS NOT NULL)\r\n                                      BEGIN\r\n                                        SET NOCOUNT ON\r\n                                        UPDATE [JOBCARDLABCOST] SET\r\n                                                [BorgIDHome] =  @Borgidhome, \r\n                                                [BorgIDTo] =  @Borgidto,\r\n                                                [DivIDWorkshop] =  @Dividworkshop,\r\n                                                [LCDate] =  @Lcdate, \r\n                                                [LCAllocation] =  @Lcallocation, \r\n                                                [PeNumber] =  @Penumber, \r\n                                                [ContractID] =  @Contractid, \r\n                                                [DivIDTo] =  @Dividto,\r\n                                                [DebtNumber] =  @Debtnumber, \r\n                                                [JobCardID] =  @Jobcardid, \r\n                                                [ActNumber] =  @Actnumber,\r\n                                                [LCLedgerCode] =  @Lcledgercode, \r\n                                                [LCDescription] =  @Lcdescription,\r\n                                                [UserID] =  @Userid, \r\n                                                [LCSMRUnit] =  @Lcsmrunit, \r\n                                                [LCSMR] =  @Lcsmr, \r\n                                                [LCUnit] =  @Lcunit, \r\n                                                [LCQuantity] =  @Lcquantity,\r\n                                                [LCRate] =  @Lcrate, \r\n                                                [LCDiscount] =  @Lcdiscount, \r\n                                                [LCCurrency] =  @Lccurrency, \r\n                                                [LCVattype] =  @Lcvattype,\r\n                                                [LCTechnician] =  @Lctechnician\r\n                                                WHERE [LCID] = @LCID\r\n\t\t\t\t                        SET NOCOUNT OFF\r\n                                        END\r\n                                    ELSE\r\n                                     BEGIN\r\n\t\t\t\t\t                    SET NOCOUNT ON \r\n                                        INSERT [JOBCARDLABCOST]([BorgIDHome],[BorgIDTo],[DivIDWorkshop],[LCDate],[LCAllocation],[PeNumber],[ContractID],[DivIDTo],[DebtNumber],[JobCardID],[ActNumber],[LCLedgerCode],[LCDescription],[UserID],\r\n                                                                [LCSMRUnit],[LCSMR],[LCUnit],[LCQuantity],[LCRate],[LCDiscount],[LCCurrency ],[LCVattype],[LCTechnician],[LCVATAMOUNT],[LCAMOUNT],LCTOTAMOUNT)\r\n                                                      VALUES\r\n                                                             (@BorgIDHome,@BorgIDTo,@DivIDWorkshop,@LCDate,@LCAllocation,@PeNumber,@ContractID,@DivIDTo,@DebtNumber,@JobCardID,@ActNumber,@LCLedgerCode,@LCDescription,@UserID,\r\n                                                              @LCSMRUnit,@LCSMR,@LCUnit,@LCQuantity,@LCRate,@LCDiscount,@LCCurrency,@LCVattype,@LCTechnician,round((@VATPERC) / 100 * @Lcquantity * @LCRate, 2),round(@Lcquantity * @LCRate, 2),(round(@Lcquantity * @LCRate, 2) + round( @VATPERC / 100 * @Lcquantity * @LCRate, 2)))\r\n                                              SET NOCOUNT OFF\r\n                                            SELECT @LCID =  SCOPE_IDENTITY() \r\n                                        END \r\n\t\t\t\t                        SELECT @LCID AS LCID              \r\n                                     END\r\n                               ELSE \r\n\t                        BEGIN\r\n\t\t                        SELECT NULL AS LCID\r\n\t\t                        SELECT * FROM @ErrTbl WHERE RowError <> ''\r\n\t                      END \r\n            ";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql, parms, shortNameFromClaim);
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		int result = -1;
		int.TryParse(dataRow["LcID"].ToString(), out result);
		workshopLabourResult.LcID = result;
		if (dataSet.Tables.Count == 2)
		{
			workshopLabourResult.workshopLabourErrors = Infrastructure.DataTableToList<InsertErrors>(dataSet.Tables[1]);
		}
		else
		{
			Infrastructure.CreateLogEntry(User.Identity, "Inserted/Updated " + workshopLabour.PlantNumber);
		}
		return workshopLabourResult;
	}

	[Route("api/Plant/SaveExternalFuel")]
	[HttpPost]
	public PlantReadingResult SaveExternalFuel(PlantReadings plantReadingsDTO)
	{
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		PlantReadings plantReadings = Infrastructure.HtmlEncodeClass(plantReadingsDTO);
		Infrastructure.CheckUserAccess(User.Identity, shortNameFromClaim, "Plant", "SaveExternalFuel");
		PlantReadingResult plantReadingResult = new PlantReadingResult();
		plantReadingResult.plantReadingErrors = new List<InsertErrors>();
		object[] parms = new object[22]
		{
			"@OrgId", orgIdFromClaim, "@PeNumber", plantReadings.PlantNumber, "@PltRUnit", plantReadings.Unit, "@PltRSMR", plantReadings.PltRSMR, "@PltRDateOfReading", plantReadings.DateOfReading,
			"@PltRContrNum", plantReadings.ContractNumber, "@PltRActNum", plantReadings.ActivityNumber, "@PltRLitres", plantReadings.Litres, "@PltFalgID", plantReadings.TransType, "@PltRAmount", plantReadings.Amount,
			"@UserId", valueFromClaim
		};
		string sql = "DECLARE @PltRID INT\r\n                             DECLARE @ErrTbl TABLE (RowNumber INT, RowError NVARCHAR(100))\r\n                             \r\n                            IF NOT EXISTS (SELECT PENUMBER FROM PLANTANDEQ WHERE PENUMBER = @PeNumber AND BORGID = @OrgId) \r\n\t                        BEGIN\r\n\t\t                        INSERT INTO @ErrTbl (RowNumber,RowError)\r\n\t\t                        VALUES \r\n\t\t                        (-1,'Invalid PeNumber')\r\n\t                        END\r\n\r\n                            IF NOT EXISTS ( SELECT ACTNUMBER FROM ACTIVITIES WHERE ACTNUMBER = @PltRActNum) \r\n\t                        BEGIN\r\n\t\t                        INSERT INTO @ErrTbl (RowNumber,RowError)\r\n\t\t                        VALUES \r\n\t\t                        (-1,'Invalid Activity Number')\r\n\t                        END\r\n\r\n                            IF NOT EXISTS ( SELECT PLTFID FROM PLANTREADINGSFLAGS  WHERE PLTFID = @PltFalgID) \r\n\t                        BEGIN\r\n\t\t                        INSERT INTO @ErrTbl (RowNumber,RowError)\r\n\t\t                        VALUES \r\n\t\t                        (-1,'Invalid PltFDisplay')\r\n\t                        END\r\n\r\n\r\n                             IF (SELECT COUNT(*) FROM @ErrTbl WHERE RowError <> '') = 0\r\n\t\t                        BEGIN\r\n                                      SELECT @PltRID = PltRID FROM PlantReadings WHERE PltRID = @PltRID\r\n\r\n                                     IF (@PltRID IS NOT NULL)\r\n                                        BEGIN\r\n\t\t\t\t                        SET NOCOUNT ON\r\n                                        UPDATE [PlantReadings] SET \r\n                                                [PeNumber] = @PeNumber,\r\n                                                [PltRUnit] = @PltRUnit,\r\n                                                [PltRSMR] = @PltRSMR,\r\n                                                [PltRDateOfReading] = @PltRDateOfReading,\r\n                                                [PltRContrNum] = @PltRContrNum,\r\n\t                                            [PltRActNum] = @PltRActNum,\r\n\t                                            [PltRLitres] = @PltRLitres,\r\n\t                                            [PltFalgID] = @PltFalgID,\r\n\t                                            [PltRAmount] = @PltRAmount,\r\n                                                [UserID] = @UserId\r\n                                        WHERE [PltRID]= @PltRID\r\n\t\t\t\t                        SET NOCOUNT OFF\r\n\t\t\t\t                        END\r\n                                    ELSE\r\n\t\t\t\t                        BEGIN\r\n\t\t\t\t\t                        SET NOCOUNT ON \r\n\t\t\t\t\t                        INSERT [PlantReadings] ([PeNumber],[PltRUnit],[PltRSMR],[PltRDateOfReading],[PltRContrNum],[PltRActNum],[PltRLitres],[PltFalgID],[PltRAmount],[UserID]) \r\n                                               VALUES\r\n                                               (@PeNumber,@PltRUnit,@PltRSMR,@PltRDateOfReading,@PltRContrNum,@PltRActNum,@PltRLitres,@PltFalgID,@PltRAmount,@UserId) \r\n                                            SET NOCOUNT OFF\r\n                                            SELECT @PltRID =  SCOPE_IDENTITY() \r\n\t\t\t\t                        END \r\n\t\t\t\t                        SELECT @PltRID AS PltRID\r\n                                  \t\t                        END\r\n\t                        ELSE \r\n\t\t\r\n\t                        BEGIN\r\n\t\t                        SELECT NULL AS PltRID\r\n\t\t                        SELECT * FROM @ErrTbl WHERE RowError <> ''\r\n\t                        END ";
		DataSet dataSet = DatabaseAdapter.GetDataSet(sql, parms, shortNameFromClaim);
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		int result = -1;
		int.TryParse(dataRow["PltRID"].ToString(), out result);
		plantReadingResult.PltRID = result;
		if (dataSet.Tables.Count == 2)
		{
			plantReadingResult.plantReadingErrors = Infrastructure.DataTableToList<InsertErrors>(dataSet.Tables[1]);
		}
		else
		{
			Infrastructure.CreateLogEntry(User.Identity, "Inserted/Updated " + plantReadings.PlantNumber);
		}
		return plantReadingResult;
	}
}
