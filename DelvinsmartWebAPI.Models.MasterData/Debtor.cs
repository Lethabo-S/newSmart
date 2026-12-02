namespace DelvinsmartWebAPI.Models.MasterData;

public class Debtor
{
	public string DebtorCode { get; set; }

	public string DebtorName { get; set; }

	public int DebtorStatus { get; set; }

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

	public string StatementEmailAddress { get; set; }

	public string WebAddress { get; set; }

	public string ContactName { get; set; }

	public string ContractLedgerCode { get; set; }

	public string ControlLedgerCode { get; set; }

	public bool InvoicePerPlantItem { get; set; }

	public string PlantPenaltyDescription { get; set; }

	public int? PaymentTermsID { get; set; }

	public string PaymentTerms { get; set; }

	public string InterfaceCode { get; set; }
}
