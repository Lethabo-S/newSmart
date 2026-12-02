using System;
using System.Text.Json.Serialization;

namespace DelvinsmartWebAPI.Models.Payroll;

public class EmployeeUpdate
{
	public string EmpNumber { get; set; }

	public string PrevNumber { get; set; }

	public string FileNo { get; set; }

	public string Title { get; set; }

	public string EmpName { get; set; }

	public string SurName { get; set; }

	public string HomeLanguage { get; set; }

	public string KnownAs { get; set; }

	public string Initials { get; set; }

	public string CountryOrg { get; set; }

	public int? ProvinceId { get; set; }

	public DateTime Birthday { get; set; }

	public int? AltIdNumType { get; set; }

	public string AltIdNum { get; set; }

	public string IdNum { get; set; }

	public DateTime? IdExpDate { get; set; }

	public string PassportNo { get; set; }

	public string PassCountryIssue { get; set; }

	public DateTime? PassportIssueDate { get; set; }

	public DateTime? PassportExpDate { get; set; }

	public string Sex { get; set; }

	public string Race { get; set; }

	public string MaritalStatus { get; set; }

	public string Nature { get; set; }

	public string Tel1 { get; set; }

	public string Tel2 { get; set; }

	public string Cell1 { get; set; }

	public string Cell2 { get; set; }

	public string Fax { get; set; }

	public string Email { get; set; }

	public string AddrUnitNum { get; set; }

	public string AddrComplex { get; set; }

	public string AddrStreetNum { get; set; }

	public string AddrStreet { get; set; }

	public string AddrSuburb { get; set; }

	public string AddrCity { get; set; }

	public string PCode { get; set; }

	public string AddrCountryCode { get; set; }

	public bool? CareAddrIndicator { get; set; }

	public string CareAddr { get; set; }

	public int? PostStructure { get; set; }

	public bool? Postalavailable { get; set; }

	public string PostalAddr1 { get; set; }

	public string PostalAddr2 { get; set; }

	public string PostalAddr3 { get; set; }

	public string PostalAddr4 { get; set; }

	public int? PosAddrType { get; set; }

	public string PosAddrBranch { get; set; }

	public string PosAddrunitNum { get; set; }

	public string PosAddrcomplex { get; set; }

	public string PosAddrStreetNum { get; set; }

	public string PosAddrStreetName { get; set; }

	public string PosAddrsuburb { get; set; }

	public string PosAddrcity { get; set; }

	public string PosAddrPostalCode { get; set; }

	public string PosAddrCountry { get; set; }

	public string AccountHolderName { get; set; }

	public int? AccountHolderRelationship { get; set; }

	public string BankAccount { get; set; }

	public string BankAccType { get; set; }

	public string BankBranchName { get; set; }

	public string BankBranchCode { get; set; }

	public string StandardBank_Profile { get; set; }

	public string HFNumber { get; set; }

	public short? Children { get; set; }

	public int? Dependents { get; set; }

	public string SpouseName { get; set; }

	public string SpouseAddr { get; set; }

	public string SpouseTel { get; set; }

	public string SpouseCell { get; set; }

	public string Empdisability { get; set; }

	public string MdclName { get; set; }

	public string MdclNumber { get; set; }

	public string PensprovName { get; set; }

	public decimal? Rficatfactor { get; set; }

	public bool? IsRfi { get; set; }

	public bool? Allowmaxrfd { get; set; }

	public decimal? RFISplit { get; set; }

	public string PensProvNumber { get; set; }

	public bool? Blocked { get; set; }

	public DateTime? GRStartDate { get; set; }

	public DateTime StartDate { get; set; }

	public DateTime? PensionStartDate { get; set; }

	public DateTime? PenDate { get; set; }

	public DateTime? MedicalStartDate { get; set; }

	public DateTime? TermDate { get; set; }

	public int? DepDiv { get; set; }

	public string PayPoint { get; set; }

	public string PeriodPayment { get; set; }

	public string TypePayment { get; set; }

	public string PayBy { get; set; }

	public bool? IsForeman { get; set; }

	public string ForemanNum { get; set; }

	public decimal? Rate1 { get; set; }

	public decimal? Rate2 { get; set; }

	public decimal? Rate3 { get; set; }

	public decimal? TravelRate { get; set; }

	public decimal? DefSafetyBonusPerc { get; set; }

	public decimal? DefProdBonusPerc { get; set; }

	public decimal? DefRetaBonusPerc { get; set; }

	public decimal? CostToComp { get; set; }

	public string CarCat { get; set; }

	public string DirectiveNo { get; set; }

	public DateTime? DirectiveDate1 { get; set; }

	public int? DirectiveType { get; set; }

	public string DirectiveNo2 { get; set; }

	public DateTime? DirectiveDate2 { get; set; }

	public int? DirectiveType2 { get; set; }

	public string DirectiveNo3 { get; set; }

	public DateTime? DirectiveDate3 { get; set; }

	public int? DirectiveType3 { get; set; }

	public string DirectiveNo4 { get; set; }

	public DateTime? DirectiveDate4 { get; set; }

	public int? DirectiveType4 { get; set; }

	public string DirectiveNo5 { get; set; }

	public DateTime? DirectiveDate5 { get; set; }

	public int? DirectiveType5 { get; set; }

	public decimal? DirectivePerc { get; set; }

	public int? EdshId { get; set; }

	public string WcaType { get; set; }

	public string WpsRoutingCode { get; set; }

	public string SSCode { get; set; }

	public string SSCategory { get; set; }

	public string It3ReasonCode { get; set; }

	public string UifReasonCode { get; set; }

	public string TaxNumber { get; set; }

	public bool? VolOverDeduct { get; set; }

	public bool? FixedRateTax { get; set; }

	public string TaxAlloc { get; set; }

	public string SicCode { get; set; }

	public string SezCode { get; set; }

	public bool? IsRetired { get; set; }

	public string Grade { get; set; }

	public string Occupation { get; set; }

	public short? EmpOccCat { get; set; }

	public short? EmpOcclevel { get; set; }

	public int? Employlevel { get; set; }

	public string JobCode { get; set; }

	public string EmpStatus { get; set; }

	public short? EqMove { get; set; }

	public string TaskGrade { get; set; }

	public string KeyStatus { get; set; }

	public string EmpUnion { get; set; }

	public string UnionCode { get; set; }

	public decimal? Plahours { get; set; }

	public decimal? ShiftsBfwd { get; set; }

	public decimal? ShiftsTobePaid { get; set; }

	public decimal? PaidManualShiftsYTD { get; set; }

	public decimal? Shiftstp { get; set; }

	public decimal? LeaveEncashmentRecord { get; set; }

	public decimal? PrevLeaveEncashment { get; set; }

	public decimal? LdTotalYear { get; set; }

	public decimal? LdAccumulated { get; set; }

	public decimal? LdCurrent { get; set; }

	public decimal? LdTakenThisPer { get; set; }

	public decimal? SdTotal { get; set; }

	public decimal? SdTotalTaken { get; set; }

	public decimal? SdCurrent { get; set; }

	public string AvgWeekdays { get; set; }

	public decimal? StdHrsday { get; set; }

	public decimal? StdHrsPayPer { get; set; }

	public decimal? EmpMaxNtHours { get; set; }

	public decimal? DefNt { get; set; }

	public decimal? DefOt1 { get; set; }

	public decimal? DefOt2 { get; set; }

	public decimal? DefOt3 { get; set; }

	public decimal? DefOt4 { get; set; }

	public decimal? DefOt5 { get; set; }

	public string DefCostAlloc { get; set; }

	public int? DefContrId { get; set; }

	public int? DefActId { get; set; }

	public int? DefLedgerId { get; set; }

	public string DefPlant { get; set; }

	public string DefDivisionId { get; set; }

	public string DebtNumber { get; set; }

	public DateTime? ContractExpDate { get; set; }

	public string Notes { get; set; }

	public string PayslipNotes { get; set; }

	public string PermanentPayslipNotes { get; set; }

	public string Password { get; set; }

	public string EnterpriseId { get; set; }

	public string MolPersNo { get; set; }

	public string? Address1 { get; set; }

	[JsonIgnore]
	public string DefContrNum { get; set; }

	[JsonIgnore]
	public string DefActNum { get; set; }

	[JsonIgnore]
	public string DefLedgerCode { get; set; }

	public DateTime? ToBeTermDate { get; set; }
}
