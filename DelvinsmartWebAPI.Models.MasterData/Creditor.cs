namespace DelvinsmartWebAPI.Models.MasterData;

public class Creditor
{
	public string CreditorCode { get; set; }

	public string CreditorName { get; set; }

	public int CreditorStatus { get; set; }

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

	public string OurContact { get; set; }

	public string Category { get; set; }

	public string SelectCode { get; set; }

	public int PaymentMethodID { get; set; }

	public string PaymentMethod { get; set; }

	public decimal? CreditLimit { get; set; }

	public decimal? DiscountPercentage { get; set; }

	public int? PaymentTermsID { get; set; }

	public string PaymentTerms { get; set; }

	public bool TermsEndOfMonth { get; set; }

	public string InterfaceCode { get; set; }
}
