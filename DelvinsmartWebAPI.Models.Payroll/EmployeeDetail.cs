using System;

namespace DelvinsmartWebAPI.Models.Payroll;

public class EmployeeDetail
{
	public int PayrollId { get; set; }

	public int EmpId { get; set; }

	public string EmpNumber { get; set; }

	public string EmpName { get; set; }

	public string KnownAs { get; set; }

	public string PayPoint { get; set; }

	public string Sex { get; set; }

	public string SpouseName { get; set; }

	public string SpouseAddr { get; set; }

	public string SpouseTel { get; set; }

	public string SpouseCell { get; set; }

	public string Race { get; set; }

	public string MaritalStatus { get; set; }

	public DateTime Birthday { get; set; }

	public DateTime StartDate { get; set; }

	public string Tel1 { get; set; }

	public string Tel2 { get; set; }

	public string Cell1 { get; set; }

	public string Cell2 { get; set; }

	public string Email { get; set; }

	public string TaxNumber { get; set; }

	public string IdNum { get; set; }

	public string Typepayment { get; set; }

	public string Occupation { get; set; }

	public string Initials { get; set; }

	public string PassportNo { get; set; }

	public DateTime? TobetermDate { get; set; }

	public string Taxalloc { get; set; }

	public string Surname { get; set; }

	public DateTime? GrstartDate { get; set; }

	public string Payby { get; set; }

	public string Statuscode { get; set; }

	public string StatusDesc { get; set; }

	public string Grade { get; set; }

	public string Empstatus { get; set; }

	public string Empdisability { get; set; }

	public string Nature { get; set; }

	public int EmpOccCat { get; set; }

	public string EmpOccCatDesc { get; set; }

	public int EmpOccLevel { get; set; }

	public string EmpOccLevelDesc { get; set; }

	public int Dependents { get; set; }

	public string Countryorg { get; set; }

	public string Title { get; set; }

	public DateTime? PassportExpDate { get; set; }

	public DateTime? IdExpDate { get; set; }

	public string LabcardNo { get; set; }

	public DateTime? LabcardExpDate { get; set; }

	public string VisaNo { get; set; }

	public DateTime? VisaExpDate { get; set; }

	public DateTime? RejoiningDate { get; set; }

	public string Passcountryissue { get; set; }

	public string AddrunitNum { get; set; }

	public string Addrcomplex { get; set; }

	public string AddrStreetNum { get; set; }

	public string AddrStreet { get; set; }

	public string Addrsuburb { get; set; }

	public string Addrcity { get; set; }

	public string AddrCountryCode { get; set; }

	public string AddrCountry { get; set; }

	public string Addr1 { get; set; }

	public string Addr2 { get; set; }

	public string Addr3 { get; set; }

	public string Pcode { get; set; }

	public string CareAddress { get; set; }

	public string PostalAddr1 { get; set; }

	public string PostalAddr2 { get; set; }

	public string PostalAddr3 { get; set; }

	public bool Postalavailable { get; set; }

	public string Wpsroutingcode { get; set; }

	public string IndustryNo { get; set; }

	public string DefCostAlloc { get; set; }

	public string DefContrNum { get; set; }

	public string DefActNum { get; set; }

	public string DefLedgerCode { get; set; }

	public string DefPlant { get; set; }

	public string DefDivisionID { get; set; }
}
