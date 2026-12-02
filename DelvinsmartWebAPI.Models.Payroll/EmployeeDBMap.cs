using System.Collections.Generic;

namespace DelvinsmartWebAPI.Models.Payroll;

public class EmployeeDBMap
{
	public string DBFieldName { get; set; }

	public bool FieldNullable { get; set; }

	public bool StringField { get; set; }

	public long FieldLength { get; set; }

	public string FieldDefault { get; set; }

	public string SchemaField { get; set; }

	public string DataType { get; set; }

	public string Desc { get; set; }

	public List<EmployeeDBMap> GetDBFieldList()
	{
		return new List<EmployeeDBMap>
		{
			new EmployeeDBMap
			{
				DBFieldName = "EMPNAME",
				FieldNullable = false,
				StringField = true,
				FieldLength = 75L,
				FieldDefault = "",
				SchemaField = "EmpName",
				DataType = "NVARCHAR(75)",
				Desc = "Name\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "KNOWNAS",
				FieldNullable = false,
				StringField = true,
				FieldLength = 25L,
				FieldDefault = "",
				SchemaField = "KnownAs",
				DataType = "NVARCHAR(25)",
				Desc = "Known As"
			},
			new EmployeeDBMap
			{
				DBFieldName = "PAYPOINT",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "BS",
				SchemaField = "PayPoint",
				DataType = "NVARCHAR(15)",
				Desc = "Paypoint"
			},
			new EmployeeDBMap
			{
				DBFieldName = "TERMDATE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "TermDate",
				DataType = "DATETIME",
				Desc = "Due Date To Terminate Service"
			},
			new EmployeeDBMap
			{
				DBFieldName = "SEX",
				FieldNullable = false,
				StringField = true,
				FieldLength = 6L,
				FieldDefault = "",
				SchemaField = "Sex",
				DataType = "NVARCHAR(6)",
				Desc = "Gender\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "SPOUSENAME",
				FieldNullable = false,
				StringField = true,
				FieldLength = 75L,
				FieldDefault = "",
				SchemaField = "SpouseName",
				DataType = "NVARCHAR(75)",
				Desc = "Spouse Name"
			},
			new EmployeeDBMap
			{
				DBFieldName = "SPOUSEADDR",
				FieldNullable = false,
				StringField = true,
				FieldLength = 75L,
				FieldDefault = "",
				SchemaField = "SpouseAddr",
				DataType = "NVARCHAR(75)",
				Desc = "Spouse Address"
			},
			new EmployeeDBMap
			{
				DBFieldName = "SPOUSETEL",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "SpouseTel",
				DataType = "NVARCHAR(15)",
				Desc = "Spouse Telephone"
			},
			new EmployeeDBMap
			{
				DBFieldName = "SPOUSECELL",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "SpouseCell",
				DataType = "NVARCHAR(15)",
				Desc = "Spouse Cell"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEPDIV",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "-1",
				SchemaField = "DepDiv",
				DataType = "INT",
				Desc = "Department / Division"
			},
			new EmployeeDBMap
			{
				DBFieldName = "RACE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "Other",
				SchemaField = "Race",
				DataType = "NVARCHAR(10)",
				Desc = "Ethnic Group\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "MARITALSTATUS",
				FieldNullable = false,
				StringField = true,
				FieldLength = 30L,
				FieldDefault = "",
				SchemaField = "MaritalStatus",
				DataType = "NVARCHAR(30)",
				Desc = "Marital Status\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "BIRTHDAY",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "Birthday",
				DataType = "DATETIME",
				Desc = "Birthday\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "STARTDATE",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "StartDate",
				DataType = "DATETIME",
				Desc = "Company Service Start Date\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "TEL1",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "Tel1",
				DataType = "NVARCHAR(15)",
				Desc = "Telephone"
			},
			new EmployeeDBMap
			{
				DBFieldName = "TEL2",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "Tel2",
				DataType = "NVARCHAR(15)",
				Desc = "Business Tel *"
			},
			new EmployeeDBMap
			{
				DBFieldName = "CELL1",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "Cell1",
				DataType = "NVARCHAR(15)",
				Desc = "Cellphone"
			},
			new EmployeeDBMap
			{
				DBFieldName = "CELL2",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "Cell2",
				DataType = "NVARCHAR(15)",
				Desc = "Cellphone 2"
			},
			new EmployeeDBMap
			{
				DBFieldName = "EMAIL",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "Email",
				DataType = "NVARCHAR(50)",
				Desc = "Email"
			},
			new EmployeeDBMap
			{
				DBFieldName = "TAXNUMBER",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "TaxNumber",
				DataType = "NVARCHAR(20)",
				Desc = "Tax Number"
			},
			new EmployeeDBMap
			{
				DBFieldName = "BANKACCOUNT",
				FieldNullable = false,
				StringField = true,
				FieldLength = 30L,
				FieldDefault = "0",
				SchemaField = "BankAccount",
				DataType = "NVARCHAR(30)",
				Desc = "Bank Account Number\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "BANKACCTYPE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "Current Account",
				SchemaField = "BankAccType",
				DataType = "NVARCHAR(20)",
				Desc = "Bank Account Type\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "BANKBRANCHCODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "0",
				SchemaField = "BankBranchCode",
				DataType = "NVARCHAR(20)",
				Desc = "Bank Branch Code\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "BANKBRANCHNAME",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "BankBranchName",
				DataType = "NVARCHAR(50)",
				Desc = "Bank Name"
			},
			new EmployeeDBMap
			{
				DBFieldName = "IDNUM",
				FieldNullable = false,
				StringField = true,
				FieldLength = 30L,
				FieldDefault = "",
				SchemaField = "IdNum",
				DataType = "NVARCHAR(30)",
				Desc = "ID Number\u00a0* or"
			},
			new EmployeeDBMap
			{
				DBFieldName = "CHILDREN",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "Children",
				DataType = "SMALLINT",
				Desc = "Number of Children"
			},
			new EmployeeDBMap
			{
				DBFieldName = "PERIODPAYMENT",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "Monthly",
				SchemaField = "PeriodPayment",
				DataType = "NVARCHAR(15)",
				Desc = "Pay Period"
			},
			new EmployeeDBMap
			{
				DBFieldName = "TYPEPAYMENT",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "Hourly",
				SchemaField = "TypePayment",
				DataType = "NVARCHAR(15)",
				Desc = "Pay Type\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "OCCUPATION",
				FieldNullable = false,
				StringField = true,
				FieldLength = 120L,
				FieldDefault = "",
				SchemaField = "Occupation",
				DataType = "NVARCHAR(120)",
				Desc = "Occupation"
			},
			new EmployeeDBMap
			{
				DBFieldName = "RATE1",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "Rate1",
				DataType = "MONEY",
				Desc = "First Rate (Basic Rate)\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "RATE2",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "Rate2",
				DataType = "MONEY",
				Desc = "Second Rate"
			},
			new EmployeeDBMap
			{
				DBFieldName = "RATE3",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "Rate3",
				DataType = "MONEY",
				Desc = "Third Rate"
			},
			new EmployeeDBMap
			{
				DBFieldName = "PENDATE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "PenDate",
				DataType = "DATETIME",
				Desc = "Pension End Date"
			},
			new EmployeeDBMap
			{
				DBFieldName = "ADDR1",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "Address1",
				DataType = "NVARCHAR(50)",
				Desc = "Address Line 1"
			},
			new EmployeeDBMap
			{
				DBFieldName = "ADDR2",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "ADDR3",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PCODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "PCode",
				DataType = "NVARCHAR(10)",
				Desc = "Post Code\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "NOTES",
				FieldNullable = false,
				StringField = true,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "Notes",
				DataType = "NVARCHAR(4000)",
				Desc = "Notes"
			},
			new EmployeeDBMap
			{
				DBFieldName = "INITIALS",
				FieldNullable = false,
				StringField = true,
				FieldLength = 7L,
				FieldDefault = "",
				SchemaField = "Initials",
				DataType = "NVARCHAR(7)",
				Desc = "Initials\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "IRP5NO",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(10)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PASSPORTNO",
				FieldNullable = false,
				StringField = true,
				FieldLength = 25L,
				FieldDefault = "",
				SchemaField = "PassportNo",
				DataType = "NVARCHAR(25)",
				Desc = "Passport Number\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "NETT",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "COST",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TOBETERMDATE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "ToBeTermDate",
				DataType = "DATETIME",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "EDSHID",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "EdshId",
				DataType = "INT",
				Desc = "ED Set"
			},
			new EmployeeDBMap
			{
				DBFieldName = "TRAVELRATE",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "TravelRate",
				DataType = "MONEY",
				Desc = "Traveling Rate"
			},
			new EmployeeDBMap
			{
				DBFieldName = "ISFOREMAN",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "IsForeman",
				DataType = "BIT",
				Desc = "This Employee Is a Foreman"
			},
			new EmployeeDBMap
			{
				DBFieldName = "FOREMANNUM",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "ForemanNum",
				DataType = "NVARCHAR(15)",
				Desc = "This Employee`s Foreman"
			},
			new EmployeeDBMap
			{
				DBFieldName = "TAXALLOC",
				FieldNullable = false,
				StringField = true,
				FieldLength = 3L,
				FieldDefault = "UAE",
				SchemaField = "TaxAlloc",
				DataType = "NVARCHAR(3)",
				Desc = "Tax Allocation\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFNT",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "DefNt",
				DataType = "DECIMAL",
				Desc = "Default Normal Time Hours"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFOT1",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "DefOt1",
				DataType = "DECIMAL",
				Desc = "Default Over Time One Hours Per Pay Period"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFOT2",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "DefOt2",
				DataType = "DECIMAL",
				Desc = "Default Over Time Two Hours Per Pay Period"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFOT3",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "DefOt3",
				DataType = "DECIMAL",
				Desc = "Default Over Time Three Hours Per Pay Period"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFOT4",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "DefOt4",
				DataType = "DECIMAL",
				Desc = "Default Over Time Four Hours Per Pay Period"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFOT5",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "DefOt5",
				DataType = "DECIMAL",
				Desc = "Default Over Time Five Hours Per Pay Period"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFCOSTALLOC",
				FieldNullable = false,
				StringField = true,
				FieldLength = 25L,
				FieldDefault = "",
				SchemaField = "DefCostAlloc",
				DataType = "CHAR(25)",
				Desc = "Default Cost Allocation Per Pay Period"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFCONTRID",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "-1",
				SchemaField = "DefContrId",
				DataType = "INT",
				Desc = "Cost Allocation - Default Contract"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFCONTRNUM",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "DefContrNum",
				DataType = "NVARCHAR(10)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFACTID",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "-1",
				SchemaField = "DefActId",
				DataType = "INT",
				Desc = "Cost Allocation - Default Activity"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFACTNUM",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "DefActNum",
				DataType = "CHAR(10)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFLEDGERID",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "-1",
				SchemaField = "DefLedgerId",
				DataType = "INT",
				Desc = "Cost Allocation - Default Ledger Code"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFLEDGERCODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "DefLedgerCode",
				DataType = "CHAR(10)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFPLANT",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "DefPlant",
				DataType = "CHAR(10)",
				Desc = "Cost Allocation - Default Plant and Equipment"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFDIVISIONID",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "-1",
				SchemaField = "DefDivisionId",
				DataType = "CHAR(10)",
				Desc = "Cost Allocation - Default Division"
			},
			new EmployeeDBMap
			{
				DBFieldName = "CONTRACTEXPDATE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "ContractExpDate",
				DataType = "DATETIME",
				Desc = "Expected Contract Expiry Date for Information Purposes Only"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEBTNUMBER",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "DebtNumber",
				DataType = "CHAR(10)",
				Desc = "Assigned Debtor Number"
			},
			new EmployeeDBMap
			{
				DBFieldName = "PRLSTAMP",
				FieldNullable = false,
				StringField = true,
				FieldLength = 4L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(4)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "WCATYPE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "Delvining",
				SchemaField = "WcaType",
				DataType = "CHAR(15)",
				Desc = "WCA Type"
			},
			new EmployeeDBMap
			{
				DBFieldName = "ISREADY",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "BIT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PREVNUMBER",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "PrevNumber",
				DataType = "NVARCHAR(15)",
				Desc = "Previous Number"
			},
			new EmployeeDBMap
			{
				DBFieldName = "CHEQUENO",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "-1",
				SchemaField = "",
				DataType = "INT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "SURNAME",
				FieldNullable = false,
				StringField = true,
				FieldLength = 75L,
				FieldDefault = "",
				SchemaField = "SurName",
				DataType = "NVARCHAR(75)",
				Desc = "Surname"
			},
			new EmployeeDBMap
			{
				DBFieldName = "GRSTARTDATE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "GRStartDate",
				DataType = "DATETIME",
				Desc = "Group Service Start Date"
			},
			new EmployeeDBMap
			{
				DBFieldName = "PSLPTIMESPRINT",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "INT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "HFNUMBER",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "HFNumber",
				DataType = "NVARCHAR(20)",
				Desc = "Holiday Fund Number"
			},
			new EmployeeDBMap
			{
				DBFieldName = "LDTOTALYEAR",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "LdTotalYear",
				DataType = "DECIMAL",
				Desc = "Total Leave Days This Year"
			},
			new EmployeeDBMap
			{
				DBFieldName = "LDTOTALTAKEN",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "SDCURRENT",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "SdCurrent",
				DataType = "DECIMAL",
				Desc = "Sick Days Taken This Period"
			},
			new EmployeeDBMap
			{
				DBFieldName = "SDTOTAL",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "SdTotal",
				DataType = "DECIMAL",
				Desc = "Total Sick Days"
			},
			new EmployeeDBMap
			{
				DBFieldName = "SDTOTALTAKEN",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "SdTotalTaken",
				DataType = "DECIMAL",
				Desc = "Total Sick Days Taken"
			},
			new EmployeeDBMap
			{
				DBFieldName = "LDTAKENTHISPER",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "LdTakenThisPer",
				DataType = "DECIMAL",
				Desc = "Leave Days Taken This Period"
			},
			new EmployeeDBMap
			{
				DBFieldName = "LDCURRENT",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "LdCurrent",
				DataType = "DECIMAL",
				Desc = "Leave Days Due This Period"
			},
			new EmployeeDBMap
			{
				DBFieldName = "LDACCUMULATED",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "LdAccumulated",
				DataType = "DECIMAL",
				Desc = "Accumulated Leave Days"
			},
			new EmployeeDBMap
			{
				DBFieldName = "PAYBY",
				FieldNullable = false,
				StringField = true,
				FieldLength = 30L,
				FieldDefault = "Cash",
				SchemaField = "PayBy",
				DataType = "NVARCHAR(30)",
				Desc = "Payment Method\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "SSCODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 25L,
				FieldDefault = "",
				SchemaField = "SSCode",
				DataType = "NVARCHAR(25)",
				Desc = "Rate Stamp"
			},
			new EmployeeDBMap
			{
				DBFieldName = "STATUSCODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 5L,
				FieldDefault = "01",
				SchemaField = "",
				DataType = "NVARCHAR(5)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TERMNOTE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 145L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(145)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "SSCATEGORY",
				FieldNullable = false,
				StringField = true,
				FieldLength = 25L,
				FieldDefault = "",
				SchemaField = "SSCategory",
				DataType = "NVARCHAR(25)",
				Desc = "Rate Stamp Category"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DIRECTIVENO",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "DirectiveNo",
				DataType = "NVARCHAR(20)",
				Desc = "Directive Number 1"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DIRECTIVEPERC",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "DirectivePerc",
				DataType = "DECIMAL",
				Desc = "Directive Tax Percent"
			},
			new EmployeeDBMap
			{
				DBFieldName = "GRADE",
				FieldNullable = true,
				StringField = true,
				FieldLength = 30L,
				FieldDefault = "",
				SchemaField = "Grade",
				DataType = "NVARCHAR(30)",
				Desc = "Grade\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "UIFREASONCODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 3L,
				FieldDefault = "",
				SchemaField = "UifReasonCode",
				DataType = "NVARCHAR(3)",
				Desc = "UIF Reason Code"
			},
			new EmployeeDBMap
			{
				DBFieldName = "RSCAREA",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(10)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "EARLYPAY",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "BIT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PREVPAID",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "FOREMANPRLID",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "-1",
				SchemaField = "",
				DataType = "INT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "KEYSTATUS",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "KeyStatus",
				DataType = "NVARCHAR(10)",
				Desc = "Key Status"
			},
			new EmployeeDBMap
			{
				DBFieldName = "EMPUNION",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "EmpUnion",
				DataType = "NVARCHAR(15)",
				Desc = "Employee Union"
			},
			new EmployeeDBMap
			{
				DBFieldName = "JOBCODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "JobCode",
				DataType = "NVARCHAR(10)",
				Desc = "Job Code"
			},
			new EmployeeDBMap
			{
				DBFieldName = "EMPSTATUS",
				FieldNullable = false,
				StringField = true,
				FieldLength = 80L,
				FieldDefault = "Unknown",
				SchemaField = "EmpStatus",
				DataType = "NVARCHAR(80)",
				Desc = "Employee Employment Status\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "EMPDISABILITY",
				FieldNullable = false,
				StringField = true,
				FieldLength = 200L,
				FieldDefault = "",
				SchemaField = "Empdisability",
				DataType = "NVARCHAR(200)",
				Desc = "Disability"
			},
			new EmployeeDBMap
			{
				DBFieldName = "NATURE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 2L,
				FieldDefault = "A",
				SchemaField = "Nature",
				DataType = "NVARCHAR(2)",
				Desc = "Nature of Person\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "EARLYPAYVAL",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IT3REASONCODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 3L,
				FieldDefault = "",
				SchemaField = "It3ReasonCode",
				DataType = "NVARCHAR(3)",
				Desc = "IT 3 Reason Code"
			},
			new EmployeeDBMap
			{
				DBFieldName = "TYAMOUNTTAX",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TYAMOUNT3695",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TYAMOUNT3696",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TYAMOUNT3697",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TYAMOUNT3698",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "ISRFI",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "IsRfi",
				DataType = "BIT",
				Desc = "This Employee has RFI"
			},
			new EmployeeDBMap
			{
				DBFieldName = "EMPOCCCAT",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "EmpOccCat",
				DataType = "SMALLINT",
				Desc = "Occupational Category"
			},
			new EmployeeDBMap
			{
				DBFieldName = "EMPOCCLEVEL",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "EmpOcclevel",
				DataType = "SMALLINT",
				Desc = "Occupational Level"
			},
			new EmployeeDBMap
			{
				DBFieldName = "MDCLNAME",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "MdclName",
				DataType = "NVARCHAR(50)",
				Desc = "Medical Aid Name"
			},
			new EmployeeDBMap
			{
				DBFieldName = "MDCLNUMBER",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "MdclNumber",
				DataType = "NVARCHAR(20)",
				Desc = "Medical Aid Number"
			},
			new EmployeeDBMap
			{
				DBFieldName = "PENSPROVNUMBER",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "PensProvNumber",
				DataType = "NVARCHAR(20)",
				Desc = "Pension/Provident Number"
			},
			new EmployeeDBMap
			{
				DBFieldName = "STANDARDBANK_PROFILE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 16L,
				FieldDefault = "",
				SchemaField = "StandardBank_Profile",
				DataType = "NVARCHAR(16)",
				Desc = "Standard Bank Profile Number"
			},
			new EmployeeDBMap
			{
				DBFieldName = "EQMOVE",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "EqMove",
				DataType = "SMALLINT",
				Desc = "Equity Movement"
			},
			new EmployeeDBMap
			{
				DBFieldName = "LASTROUND",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "THISROUND",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "STDHRSPAYPER",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "StdHrsPayPer",
				DataType = "DECIMAL",
				Desc = "Standard Hours per Pay Period"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEPENDENTS",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "Dependents",
				DataType = "INT",
				Desc = "Total Number of Dependants *"
			},
			new EmployeeDBMap
			{
				DBFieldName = "TPBANKACC",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(20)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TPBANKACCTYPE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(20)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TPBANKBRCODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(10)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TPBANKBRNAME",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TPSTANDARDBANK_PROFILE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 16L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(16)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TPNAME",
				FieldNullable = false,
				StringField = true,
				FieldLength = 75L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(75)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TPBANKACC1",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(15)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TPBANKACCTYPE1",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(20)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TPBANKBRCODE1",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(10)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TPBANKBRNAME1",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TPSTANDARDBANK_PROFILE1",
				FieldNullable = false,
				StringField = true,
				FieldLength = 16L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(16)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TPNAME1",
				FieldNullable = false,
				StringField = true,
				FieldLength = 75L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(75)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "EMPMAXNTHOURS",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "EmpMaxNtHours",
				DataType = "DECIMAL",
				Desc = "Standard NT Hours for NT-OT split"
			},
			new EmployeeDBMap
			{
				DBFieldName = "TYAMOUNT3810",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TYAMOUNT4025",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "EMPLOYLEVEL",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "Employlevel",
				DataType = "INT",
				Desc = "Employment Level"
			},
			new EmployeeDBMap
			{
				DBFieldName = "FILENO",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "FileNo",
				DataType = "NVARCHAR(15)",
				Desc = "File Number"
			},
			new EmployeeDBMap
			{
				DBFieldName = "PROBPER",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "INT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "COUNTRYORG",
				FieldNullable = false,
				StringField = true,
				FieldLength = 55L,
				FieldDefault = "",
				SchemaField = "CountryOrg",
				DataType = "NVARCHAR(55)",
				Desc = "Country of Origin"
			},
			new EmployeeDBMap
			{
				DBFieldName = "PENSIONSTARTDATE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "PensionStartDate",
				DataType = "DATETIME",
				Desc = "Pension Start Date"
			},
			new EmployeeDBMap
			{
				DBFieldName = "MEDICALSTARTDATE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "MedicalStartDate",
				DataType = "DATETIME",
				Desc = "Medical Aid Start Date"
			},
			new EmployeeDBMap
			{
				DBFieldName = "COSTTOCOMP",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "CostToComp",
				DataType = "DECIMAL",
				Desc = "Cost To Company"
			},
			new EmployeeDBMap
			{
				DBFieldName = "SHIFTSBFWD",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "ShiftsBfwd",
				DataType = "DECIMAL",
				Desc = "Shifts Brought Forward"
			},
			new EmployeeDBMap
			{
				DBFieldName = "SHIFTSTP",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "Shiftstp",
				DataType = "DECIMAL",
				Desc = "System Calculated Shifts This Period"
			},
			new EmployeeDBMap
			{
				DBFieldName = "BLOCKED",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "Blocked",
				DataType = "BIT",
				Desc = "Employee is blocked"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DOLEAVEENCASH",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "BIT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "BONUS",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPBENEFICIARY",
				FieldNullable = false,
				StringField = true,
				FieldLength = 75L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(75)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPADDR1",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPADDR2",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPADDR3",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPBANKACCOUNT",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPBANKNAME",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPBANKADDR1",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPBANKADDR2",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPBANKADDR3",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPBRANCHNAME",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPBANKTEL1",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(15)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPBANKTEL2",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(15)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPSWIFT",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(15)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPSORT",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(15)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPABA",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(20)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPIBAN",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPCORRESPONDENTBANKNAME",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPCORRESPONDENTABA",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(20)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IPINFO",
				FieldNullable = false,
				StringField = true,
				FieldLength = 200L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(200)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TNALEDGERCODECONTRACT",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "CHAR(10)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TNALEDGERCODEPLANT",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "CHAR(10)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TNALEDGERCODEBS",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "CHAR(10)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TNALEDGERCODEOH",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "CHAR(10)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PENSPROVNAME",
				FieldNullable = false,
				StringField = true,
				FieldLength = 60L,
				FieldDefault = "",
				SchemaField = "PensprovName",
				DataType = "NVARCHAR(60)",
				Desc = "Pension/Provident Name"
			},
			new EmployeeDBMap
			{
				DBFieldName = "TITLE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "Mr",
				SchemaField = "Title",
				DataType = "NVARCHAR(15)",
				Desc = "Title"
			},
			new EmployeeDBMap
			{
				DBFieldName = "ACCIDENTDATE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "DATETIME",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PASSPORTEXPDATE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "PassportExpDate",
				DataType = "SMALLDATETIME",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IDEXPDATE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "IdExpDate",
				DataType = "SMALLDATETIME",
				Desc = "ID Card Expiry Date"
			},
			new EmployeeDBMap
			{
				DBFieldName = "LABCARDNO",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(20)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "LABCARDEXPDATE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "SMALLDATETIME",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "VISANO",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(20)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "VISAEXPDATE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "SMALLDATETIME",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "DISABUSEFORTAX",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "BIT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "SPOUSEEMPLOYED",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "BIT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "EXARMY",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "BIT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "QUALIFIC",
				FieldNullable = true,
				StringField = true,
				FieldLength = 80L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(80)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "RELIGION",
				FieldNullable = true,
				StringField = true,
				FieldLength = 30L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(30)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "BSNEW",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "BIT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PSNEW",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "BIT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PROVINCEID",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "-1",
				SchemaField = "ProvinceId",
				DataType = "INT",
				Desc = "Province"
			},
			new EmployeeDBMap
			{
				DBFieldName = "ESINUMBER",
				FieldNullable = false,
				StringField = true,
				FieldLength = 25L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(25)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "APPNAME",
				FieldNullable = false,
				StringField = true,
				FieldLength = 30L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(30)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "REJOININGDATE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "DATETIME",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "CARCAT",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "NoCat",
				SchemaField = "CarCat",
				DataType = "NVARCHAR(10)",
				Desc = "Car\u00a0Category"
			},
			new EmployeeDBMap
			{
				DBFieldName = "MOLPERSNO",
				FieldNullable = false,
				StringField = true,
				FieldLength = 25L,
				FieldDefault = "UAE",
				SchemaField = "MolPersNo",
				DataType = "NVARCHAR(25)",
				Desc = "MOL Personal Number"
			},
			new EmployeeDBMap
			{
				DBFieldName = "MOLOCCUPATION",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PASSCOUNTRYISSUE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 30L,
				FieldDefault = "ARE",
				SchemaField = "PassCountryIssue",
				DataType = "NVARCHAR(30)",
				Desc = "Country of Issue\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "ADDRUNITNUM",
				FieldNullable = false,
				StringField = true,
				FieldLength = 11L,
				FieldDefault = "",
				SchemaField = "AddrUnitNum",
				DataType = "NVARCHAR(11)",
				Desc = "Unit Number or Postnet Suit ID"
			},
			new EmployeeDBMap
			{
				DBFieldName = "ADDRCOMPLEX",
				FieldNullable = false,
				StringField = true,
				FieldLength = 25L,
				FieldDefault = "",
				SchemaField = "AddrComplex",
				DataType = "NVARCHAR(25)",
				Desc = "Complex"
			},
			new EmployeeDBMap
			{
				DBFieldName = "ADDRSTREETNUM",
				FieldNullable = false,
				StringField = true,
				FieldLength = 11L,
				FieldDefault = "",
				SchemaField = "AddrStreetNum",
				DataType = "NVARCHAR(11)",
				Desc = "Street Number"
			},
			new EmployeeDBMap
			{
				DBFieldName = "ADDRSTREET",
				FieldNullable = false,
				StringField = true,
				FieldLength = 25L,
				FieldDefault = "",
				SchemaField = "AddrStreet",
				DataType = "NVARCHAR(25)",
				Desc = "Street or Farm Name\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "ADDRSUBURB",
				FieldNullable = false,
				StringField = true,
				FieldLength = 34L,
				FieldDefault = "",
				SchemaField = "AddrSuburb",
				DataType = "NVARCHAR(34)",
				Desc = "Suburb or District\u00a0* or"
			},
			new EmployeeDBMap
			{
				DBFieldName = "ADDRCITY",
				FieldNullable = false,
				StringField = true,
				FieldLength = 24L,
				FieldDefault = "",
				SchemaField = "AddrCity",
				DataType = "NVARCHAR(24)",
				Desc = "City or Town\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "POSTALADDR1",
				FieldNullable = false,
				StringField = true,
				FieldLength = 35L,
				FieldDefault = "",
				SchemaField = "PostalAddr1",
				DataType = "NVARCHAR(35)",
				Desc = "Postal Address - Line 1"
			},
			new EmployeeDBMap
			{
				DBFieldName = "POSTALADDR2",
				FieldNullable = false,
				StringField = true,
				FieldLength = 35L,
				FieldDefault = "",
				SchemaField = "PostalAddr2",
				DataType = "NVARCHAR(35)",
				Desc = "Postal Address - Line 2"
			},
			new EmployeeDBMap
			{
				DBFieldName = "POSTALADDR3",
				FieldNullable = false,
				StringField = true,
				FieldLength = 35L,
				FieldDefault = "",
				SchemaField = "PostalAddr3",
				DataType = "NVARCHAR(35)",
				Desc = "Postal Address - Line 3"
			},
			new EmployeeDBMap
			{
				DBFieldName = "ACCOUNTHOLDERNAME",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "0",
				SchemaField = "AccountHolderName",
				DataType = "NVARCHAR(50)",
				Desc = "Bank Account Holder Name\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "ACCOUNTHOLDERRELATIONSHIP",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "1",
				SchemaField = "AccountHolderRelationship",
				DataType = "INT",
				Desc = "Employee Account Holder Relationship"
			},
			new EmployeeDBMap
			{
				DBFieldName = "POSTALAVAILABLE",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "Postalavailable",
				DataType = "BIT",
				Desc = "Check box if residential address is the same as the postal address (Pre 2017 Aug submission)."
			},
			new EmployeeDBMap
			{
				DBFieldName = "FAX",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "Fax",
				DataType = "NVARCHAR(20)",
				Desc = "Fax"
			},
			new EmployeeDBMap
			{
				DBFieldName = "STAMPREGISTRATION",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(20)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "ENTERPRISEID",
				FieldNullable = false,
				StringField = true,
				FieldLength = 32L,
				FieldDefault = "UAE",
				SchemaField = "EnterpriseId",
				DataType = "NVARCHAR(32)",
				Desc = "Enterprise ID"
			},
			new EmployeeDBMap
			{
				DBFieldName = "WPSROUTINGCODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 18L,
				FieldDefault = "",
				SchemaField = "WpsRoutingCode",
				DataType = "NVARCHAR(18)",
				Desc = "STAMP Registration"
			},
			new EmployeeDBMap
			{
				DBFieldName = "AVGWEEKDAYS",
				FieldNullable = true,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "AvgWeekdays",
				DataType = "NVARCHAR(10)",
				Desc = "Number of working days in a week"
			},
			new EmployeeDBMap
			{
				DBFieldName = "LDTAKENINCYCLE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "LDFUTUREDAYSPLANNED",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "LDAVAILABLE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "SDAVAILABLE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "SDACCRUEDTHISMONTH",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "STDHRSDAY",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "StdHrsday",
				DataType = "DECIMAL",
				Desc = "Standard Hours per Day"
			},
			new EmployeeDBMap
			{
				DBFieldName = "UNIONCODE",
				FieldNullable = true,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "UnionCode",
				DataType = "NVARCHAR(15)",
				Desc = "Union Code (Mibfa/BCCEI)"
			},
			new EmployeeDBMap
			{
				DBFieldName = "USERNAME",
				FieldNullable = true,
				StringField = true,
				FieldLength = 40L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(40)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PASSWORD",
				FieldNullable = true,
				StringField = true,
				FieldLength = 40L,
				FieldDefault = "",
				SchemaField = "Password",
				DataType = "NVARCHAR(40)",
				Desc = "Email Payslip Password"
			},
			new EmployeeDBMap
			{
				DBFieldName = "RFISPLIT",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "RFISplit",
				DataType = "DECIMAL",
				Desc = "RFI Split % for IRP5 Code 3697 (Up to 2017 Tax Year)"
			},
			new EmployeeDBMap
			{
				DBFieldName = "FULL3697",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PAYSLIPNOTES",
				FieldNullable = true,
				StringField = true,
				FieldLength = 400L,
				FieldDefault = "",
				SchemaField = "PayslipNotes",
				DataType = "NVARCHAR(400)",
				Desc = "Payslip Notes - Can be Cleared at Period End"
			},
			new EmployeeDBMap
			{
				DBFieldName = "TOTALRATEINCREMENT",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "INT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "INDUSTRYNO",
				FieldNullable = false,
				StringField = true,
				FieldLength = 12L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(12)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "RMAREGION",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "|0",
				SchemaField = "",
				DataType = "NVARCHAR(20)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "MINENO",
				FieldNullable = false,
				StringField = true,
				FieldLength = 5L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(5)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "POSTALADDR4",
				FieldNullable = false,
				StringField = true,
				FieldLength = 35L,
				FieldDefault = "",
				SchemaField = "PostalAddr4",
				DataType = "NVARCHAR(35)",
				Desc = "Postal Address - Line 4"
			}
		};
	}

	public List<EmployeeDBMap> GetExtDBFieldList()
	{
		return new List<EmployeeDBMap>
		{
			new EmployeeDBMap
			{
				DBFieldName = "BANKREFERENCE",
				FieldNullable = true,
				StringField = true,
				FieldLength = 16L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(16)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "FUNDREFERENCE",
				FieldNullable = true,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(15)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "LEAVEENCASHMENTRECORD",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "LeaveEncashmentRecord",
				DataType = "DECIMAL",
				Desc = "Leave Encashment Days"
			},
			new EmployeeDBMap
			{
				DBFieldName = "FAMILYPROVNUMBER",
				FieldNullable = true,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(20)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "ENABLEMIBFA",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "BIT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "ISRETIRED",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "IsRetired",
				DataType = "BIT",
				Desc = "Retired Employee"
			},
			new EmployeeDBMap
			{
				DBFieldName = "PASSPORTISSUEDATE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "PassportIssueDate",
				DataType = "DATETIME",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "HREMPLOYEEINDEX",
				FieldNullable = true,
				StringField = true,
				FieldLength = 32L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(32)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "ARREARSPERIODS",
				FieldNullable = true,
				StringField = true,
				FieldLength = 30L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(30)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "SHIFTSTOBEPAID",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "ShiftsTobePaid",
				DataType = "DECIMAL",
				Desc = "Shifts To Be Paid This Period"
			},
			new EmployeeDBMap
			{
				DBFieldName = "PAIDMANUALSHIFTSYTD",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "PaidManualShiftsYTD",
				DataType = "DECIMAL",
				Desc = "Shifts Paid Manually YTD"
			},
			new EmployeeDBMap
			{
				DBFieldName = "USERMUSTCHANGEDETAILS",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "1",
				SchemaField = "",
				DataType = "BIT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "INDUSTRYWAGECATEGORY",
				FieldNullable = true,
				StringField = true,
				FieldLength = 30L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(30)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "HOMELANGUAGE",
				FieldNullable = true,
				StringField = true,
				FieldLength = 100L,
				FieldDefault = "",
				SchemaField = "HomeLanguage",
				DataType = "NVARCHAR(100)",
				Desc = "Home Language"
			},
			new EmployeeDBMap
			{
				DBFieldName = "PREVLEAVEENCASHMENT",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "PrevLeaveEncashment",
				DataType = "DECIMAL",
				Desc = "Previous Leave Encashment Days"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DIRECTIVENO2",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "DirectiveNo2",
				DataType = "NVARCHAR(20)",
				Desc = "Directive Number 2"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DIRECTIVENO3",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "DirectiveNo3",
				DataType = "NVARCHAR(20)",
				Desc = "Directive Number 3"
			},
			new EmployeeDBMap
			{
				DBFieldName = "SITEID",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "INT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "SEZCODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 26L,
				FieldDefault = "1",
				SchemaField = "SezCode",
				DataType = "NVARCHAR(26)",
				Desc = "Sez Code"
			},
			new EmployeeDBMap
			{
				DBFieldName = "SICCODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 26L,
				FieldDefault = "1",
				SchemaField = "SicCode",
				DataType = "NVARCHAR(26)",
				Desc = "Sic Code\u00a0*"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DONOTCALCETI",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "BIT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "POSADDRTYPE",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "1",
				SchemaField = "PosAddrType",
				DataType = "INT",
				Desc = "Postal Address Type"
			},
			new EmployeeDBMap
			{
				DBFieldName = "POSADDRUNITNUM",
				FieldNullable = false,
				StringField = true,
				FieldLength = 8L,
				FieldDefault = "",
				SchemaField = "PosAddrunitNum",
				DataType = "NVARCHAR(8)",
				Desc = "Postal Unit Number or PO BOX or Private bag/ Postnet Suit ID"
			},
			new EmployeeDBMap
			{
				DBFieldName = "POSADDRCOMPLEX",
				FieldNullable = false,
				StringField = true,
				FieldLength = 26L,
				FieldDefault = "",
				SchemaField = "PosAddrcomplex",
				DataType = "NVARCHAR(26)",
				Desc = "Postal Complex"
			},
			new EmployeeDBMap
			{
				DBFieldName = "POSADDRSTREETNUM",
				FieldNullable = false,
				StringField = true,
				FieldLength = 8L,
				FieldDefault = "",
				SchemaField = "PosAddrStreetNum",
				DataType = "NVARCHAR(8)",
				Desc = "Postal Street Number"
			},
			new EmployeeDBMap
			{
				DBFieldName = "POSADDRSTREETNAME",
				FieldNullable = false,
				StringField = true,
				FieldLength = 35L,
				FieldDefault = "",
				SchemaField = "PosAddrStreetName",
				DataType = "NVARCHAR(35)",
				Desc = "Postal Street Name"
			},
			new EmployeeDBMap
			{
				DBFieldName = "POSADDRSUBURB",
				FieldNullable = false,
				StringField = true,
				FieldLength = 35L,
				FieldDefault = "",
				SchemaField = "PosAddrsuburb",
				DataType = "NVARCHAR(35)",
				Desc = "Postal Suburb"
			},
			new EmployeeDBMap
			{
				DBFieldName = "POSADDRCITY",
				FieldNullable = false,
				StringField = true,
				FieldLength = 35L,
				FieldDefault = "",
				SchemaField = "PosAddrcity",
				DataType = "NVARCHAR(35)",
				Desc = "Postal City"
			},
			new EmployeeDBMap
			{
				DBFieldName = "POSADDRPOSTALCODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "PosAddrPostalCode",
				DataType = "NVARCHAR(20)",
				Desc = "Postal Postal Code"
			},
			new EmployeeDBMap
			{
				DBFieldName = "POSADDRCOUNTRY",
				FieldNullable = false,
				StringField = true,
				FieldLength = 3L,
				FieldDefault = "0",
				SchemaField = "PosAddrCountry",
				DataType = "NVARCHAR(3)",
				Desc = "Postal Country"
			},
			new EmployeeDBMap
			{
				DBFieldName = "POSADDRBRANCH",
				FieldNullable = false,
				StringField = true,
				FieldLength = 22L,
				FieldDefault = "",
				SchemaField = "PosAddrBranch",
				DataType = "NVARCHAR(22)",
				Desc = "Postal Office Branch"
			},
			new EmployeeDBMap
			{
				DBFieldName = "MONTHSWORKED",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "INT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PLAHOURS",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "Plahours",
				DataType = "DECIMAL",
				Desc = "PA Hours"
			},
			new EmployeeDBMap
			{
				DBFieldName = "SSCNUMBER",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(10)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PROVREGNUMBER",
				FieldNullable = false,
				StringField = true,
				FieldLength = 12L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(12)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "RETIREMENTREGNO",
				FieldNullable = false,
				StringField = true,
				FieldLength = 12L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(12)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "ASSURANCEREGNO",
				FieldNullable = false,
				StringField = true,
				FieldLength = 12L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(12)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PROVREGNAME",
				FieldNullable = false,
				StringField = true,
				FieldLength = 120L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(120)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "RETIREMENTNAME",
				FieldNullable = false,
				StringField = true,
				FieldLength = 120L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(120)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "ASSURANCENAME",
				FieldNullable = false,
				StringField = true,
				FieldLength = 120L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(120)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "ASSURANCEREGNO2",
				FieldNullable = false,
				StringField = true,
				FieldLength = 12L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(12)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "ETIHOURSAGREEMENT",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PSIOCCCATEGORY",
				FieldNullable = false,
				StringField = true,
				FieldLength = 250L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(250)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PSIOCCLEVEL",
				FieldNullable = false,
				StringField = true,
				FieldLength = 250L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(250)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "RFICATFACTOR",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "Rficatfactor",
				DataType = "DECIMAL",
				Desc = "Retirement Fund Member Category Factor"
			},
			new EmployeeDBMap
			{
				DBFieldName = "RFICEILALLOWBFWD",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "MOBILEAPPROVERUSERID",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "-1",
				SchemaField = "",
				DataType = "INT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "BANKROUTINGCODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(10)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PROVINCE",
				FieldNullable = true,
				StringField = true,
				FieldLength = 30L,
				FieldDefault = "-1",
				SchemaField = "",
				DataType = "NVARCHAR(30)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "ISFOREIGNINCOME",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "BIT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "ISINSURABLE",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "BIT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "EDTEMPLATEID",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "-1",
				SchemaField = "",
				DataType = "INT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "CLAIMCODE",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "1",
				SchemaField = "",
				DataType = "INT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "AUSHELPCAPAMOUNT",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "ALTIDNUM",
				FieldNullable = false,
				StringField = true,
				FieldLength = 32L,
				FieldDefault = "",
				SchemaField = "AltIdNum",
				DataType = "NVARCHAR(32)",
				Desc = "Alternate Identification Number"
			},
			new EmployeeDBMap
			{
				DBFieldName = "ALTIDNUMTYPE",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "-1",
				SchemaField = "AltIdNumType",
				DataType = "INT",
				Desc = "Alternate Identification Type"
			},
			new EmployeeDBMap
			{
				DBFieldName = "ADDRCOUNTRYCODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 4L,
				FieldDefault = "",
				SchemaField = "AddrCountryCode",
				DataType = "NVARCHAR(4)",
				Desc = "Country Code"
			},
			new EmployeeDBMap
			{
				DBFieldName = "POSTSTRUCTURE",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "1",
				SchemaField = "PostStructure",
				DataType = "INT",
				Desc = "Postal Structure"
			},
			new EmployeeDBMap
			{
				DBFieldName = "ADDRPOSTALCODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(20)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "CAREADDRINDICATOR",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "CareAddrIndicator",
				DataType = "BIT",
				Desc = "Care Address Indicator."
			},
			new EmployeeDBMap
			{
				DBFieldName = "CAREADDR",
				FieldNullable = false,
				StringField = true,
				FieldLength = 21L,
				FieldDefault = "",
				SchemaField = "CareAddr",
				DataType = "NVARCHAR(21)",
				Desc = "Care Address"
			},
			new EmployeeDBMap
			{
				DBFieldName = "NT2OTSPLITSETUP",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "INT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "FEDERALALLOW",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "1",
				SchemaField = "",
				DataType = "INT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "WAGEREGULATION",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(20)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TASKGRADE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 4L,
				FieldDefault = "-1",
				SchemaField = "TaskGrade",
				DataType = "NVARCHAR(4)",
				Desc = "Task Grade (BCCEI Disk)"
			},
			new EmployeeDBMap
			{
				DBFieldName = "FOREMANNAME",
				FieldNullable = true,
				StringField = true,
				FieldLength = 127L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(127)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TPBANKROUTINGCODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(10)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TPBANKROUTINGCODE1",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(10)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFSAFETYBONUSPERC",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "DefSafetyBonusPerc",
				DataType = "DECIMAL",
				Desc = "Default Safety Bonus Percentage"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFPRODBONUSPERC",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "DefProdBonusPerc",
				DataType = "DECIMAL",
				Desc = "Default Production Bonus Percentage"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DEFRETABONUSPERC",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "DefRetaBonusPerc",
				DataType = "DECIMAL",
				Desc = "Default Retainer Bonus Percentage"
			},
			new EmployeeDBMap
			{
				DBFieldName = "SWAZILANDMA",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(20)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "ALLOWMAXRFD",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "Allowmaxrfd",
				DataType = "BIT",
				Desc = "Allow Maximum RF Deduction Before Tax"
			},
			new EmployeeDBMap
			{
				DBFieldName = "AusPayTaxOccupationRebate",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "EmailPayslipAllowBlankPassword",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "BIT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "PayslipAnnualSalary",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "ETPTERMINATIONTYPE",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "-1",
				SchemaField = "",
				DataType = "INT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "HousingType",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "HousingTypeRefNo",
				FieldNullable = false,
				StringField = true,
				FieldLength = 50L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(50)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "IsLSLEligible",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "BIT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "LSLBF",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "CALCMC",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "1",
				SchemaField = "",
				DataType = "BIT",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "SickDaysBF",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "SickDaysAccumulated",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "VolOverDeduct",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "VolOverDeduct",
				DataType = "BIT",
				Desc = "Voluntary Over Deduction"
			},
			new EmployeeDBMap
			{
				DBFieldName = "FixedRateTax",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "FixedRateTax",
				DataType = "BIT",
				Desc = "Fixed Rate Taxation"
			},
			new EmployeeDBMap
			{
				DBFieldName = "SuperABN",
				FieldNullable = false,
				StringField = true,
				FieldLength = 11L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(11)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "SuperUSI",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(20)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "RDOTOACCUM",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "RDOLIMIT",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "RDOMINCCREQUIRED",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "RDOCALCTYPE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "PerPeriod",
				SchemaField = "",
				DataType = "VARCHAR(10)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "DIRECTIVENO4",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "DirectiveNo4",
				DataType = "NVARCHAR(20)",
				Desc = "Directive Number 4"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DIRECTIVENO5",
				FieldNullable = false,
				StringField = true,
				FieldLength = 20L,
				FieldDefault = "",
				SchemaField = "DirectiveNo5",
				DataType = "NVARCHAR(20)",
				Desc = "Directive Number 5"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DIRECTIVETYPE",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "DirectiveType",
				DataType = "INT",
				Desc = "Directive Type 1"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DIRECTIVETYPE2",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "DirectiveType2",
				DataType = "INT",
				Desc = "Directive Type 2"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DIRECTIVETYPE3",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "DirectiveType3",
				DataType = "INT",
				Desc = "Directive Type 3"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DIRECTIVETYPE4",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "DirectiveType4",
				DataType = "INT",
				Desc = "Directive Type 4"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DIRECTIVETYPE5",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "DirectiveType5",
				DataType = "INT",
				Desc = "Directive Type 5"
			},
			new EmployeeDBMap
			{
				DBFieldName = "INCOMECODE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 10L,
				FieldDefault = "SAW",
				SchemaField = "",
				DataType = "VARCHAR(10)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "DIRECTIVEDATE1",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "DirectiveDate1",
				DataType = "DATETIME",
				Desc = "Directive Date 1"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DIRECTIVEDATE2",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "DirectiveDate2",
				DataType = "DATETIME",
				Desc = "Directive Date 2"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DIRECTIVEDATE3",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "DirectiveDate3",
				DataType = "DATETIME",
				Desc = "Directive Date 3"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DIRECTIVEDATE4",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "DirectiveDate4",
				DataType = "DATETIME",
				Desc = "Directive Date 4"
			},
			new EmployeeDBMap
			{
				DBFieldName = "DIRECTIVEDATE5",
				FieldNullable = true,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "",
				SchemaField = "DirectiveDate5",
				DataType = "DATETIME",
				Desc = "Directive Date 5"
			},
			new EmployeeDBMap
			{
				DBFieldName = "EmploymentBasis",
				FieldNullable = false,
				StringField = true,
				FieldLength = 5L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "VARCHAR(5)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "TaxTreatmentCode",
				FieldNullable = false,
				StringField = true,
				FieldLength = 15L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "NVARCHAR(15)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "STPLumpSumFinYearR",
				FieldNullable = false,
				StringField = true,
				FieldLength = 4L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "VARCHAR(4)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "STPLumpSumFinYearT",
				FieldNullable = false,
				StringField = true,
				FieldLength = 4L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "VARCHAR(4)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "STPLumpSumFinYearB",
				FieldNullable = false,
				StringField = true,
				FieldLength = 4L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "VARCHAR(4)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "STPLumpSumFinYearD",
				FieldNullable = false,
				StringField = true,
				FieldLength = 4L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "VARCHAR(4)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "STPLumpSumFinYearE",
				FieldNullable = false,
				StringField = true,
				FieldLength = 4L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "VARCHAR(4)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "STPLumpSumFinYearW",
				FieldNullable = false,
				StringField = true,
				FieldLength = 4L,
				FieldDefault = "",
				SchemaField = "",
				DataType = "VARCHAR(4)",
				Desc = ""
			},
			new EmployeeDBMap
			{
				DBFieldName = "YearlyTaxOffsetAmount",
				FieldNullable = false,
				StringField = false,
				FieldLength = 0L,
				FieldDefault = "0",
				SchemaField = "",
				DataType = "DECIMAL",
				Desc = ""
			}
		};
	}
}
