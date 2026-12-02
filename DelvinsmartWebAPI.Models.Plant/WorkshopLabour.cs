using System;

namespace DelvinsmartWebAPI.Models.Plant;

public class WorkshopLabour
{
	public int ReceivingCompany { get; set; }

	public int? Workshop { get; set; }

	public DateTime Date { get; set; }

	public string Allocation { get; set; }

	public string PlantNumber { get; set; }

	public string ContractNumber { get; set; }

	public int? DivisionCode { get; set; }

	public string Debtnumber { get; set; }

	public string JobCardCode { get; set; }

	public string ActivityNumber { get; set; }

	public string LedgerCode { get; set; }

	public string Description { get; set; }

	public string SmrUnit { get; set; }

	public decimal Smr { get; set; }

	public string Unit { get; set; }

	public decimal Quantity { get; set; }

	public decimal Rate { get; set; }

	public decimal Discount { get; set; }

	public string Currency { get; set; }

	public string VatType { get; set; }

	public string Name { get; set; }
}
