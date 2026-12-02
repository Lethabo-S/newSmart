namespace DelvinsmartWebAPI.Models.MasterData;

public class SubContractor
{
	public string SubContractorCode { get; set; }

	public string SubContractorName { get; set; }

	public int SubContractorStatus { get; set; }

	public string RegistrationNumber { get; set; }

	public string TaxNumber { get; set; }

	public string Address1 { get; set; }

	public string Address2 { get; set; }

	public string Address3 { get; set; }

	public string PostalCode { get; set; }

	public int? ProvinceID { get; set; }

	public string Province { get; set; }

	public string Country { get; set; }

	public string Telephone { get; set; }

	public string FaxNumber { get; set; }

	public string Email { get; set; }

	public string RemittanceEmail { get; set; }

	public string WebAddress { get; set; }

	public string ContactName { get; set; }

	public string ContactCell { get; set; }

	public string Category { get; set; }

	public string SelectCode { get; set; }

	public string PaymentMethod { get; set; }

	public string PaymentTerms { get; set; }

	public bool TermsEndOfMonth { get; set; }

	public string ContractorType { get; set; }

	public int ActivityID { get; set; }

	public string ActivityCode { get; set; }

	public string LedgerCode { get; set; }

	public bool HaveSelfInvoice { get; set; }

	public string InterfaceCode { get; set; }
}
