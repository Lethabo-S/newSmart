using System.Collections.Generic;
using DelvinsmartWebAPI.Data;

namespace DelvinsmartWebAPI.Attachments;

public class AttachmentsManager
{
	public static string GetAttachmentTitle(string refTable, string refKey, string shortName)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		List<object> list = new List<object>();
		refTable = refTable.Replace("'", "''").Replace("%", "[%]");
		refKey = refKey.Replace("'", "''");
		list.Add("@refKey");
		list.Add(refKey);
		switch (refTable.ToUpper())
		{
		case "ASSETS":
			text = "select 'Asset Attachments: ' + AssetNumber from ASSETS where AssetID = @refKey;";
			break;
		case "BATCHREMIT":
		{
			string[] array4 = refKey.Split('|');
			list.Clear();
			list.Add("@batchKey0");
			list.Add(array4[0].Trim());
			list.Add("@batchKey1");
			list.Add(array4[1].Trim());
			list.Add("@batchKey2");
			list.Add(array4[2].Trim());
			text = "select top 1 'Batch Remittance Attachments: ' + case when BATPROCESS = 'S' then 'Subcontractors' when BATPROCESS = 'C' then 'Creditors' when BATPROCESS = 'B' then 'Beneficiary' else '' end + ' - ' + BATDESC from BATCHREMIT where BATCHNO = @batchKey0 and BATORGID = @batchKey1 and BATPROCESS = @batchKey2;";
			break;
		}
		case "CONTRACTS":
			text = "select 'Contract Attachments: ' + ltrim(rtrim(CONTRNUMBER)) + ' - ' + ltrim(rtrim(CONTRNAME)) from CONTRACTS where CONTRID = @refKey;";
			break;
		case "CREDITORS":
			text = "select 'Creditor Attachments: ' + ltrim(rtrim(CredNumber)) + ' - ' + ltrim(rtrim(CredName)) from CREDITORS where CredNumber = @refKey;";
			break;
		case "CREDITORSBANK":
			text = "select 'Creditor Bank Attachments: ' + ltrim(rtrim(CredNumber)) + ' - ' + ltrim(rtrim(CredAccName)) from CREDITORSBANK where CredBankID = @refKey;";
			break;
		case "DEBTORS":
			text = "select 'Debtor Attachments: ' + ltrim(rtrim(DebtNumber)) + ' - ' + ltrim(rtrim(DebtName)) from DEBTORS where DebtNumber = @refKey;";
			break;
		case "DEBTRECONS":
			text = "select top 1 'Debtor Recon Attachments: ' + cast(ReconID as nvarchar(50)) + ' - ' + ltrim(rtrim(SupName)) from DEBTRECONS where ReconID = @refKey;";
			break;
		case "EMPLOYEES":
		{
			string[] array5 = refKey.Split('|');
			list.Clear();
			list.Add("@empKey0");
			list.Add(array5[0].Trim());
			list.Add("@empKey1");
			list.Add(array5[1].Trim());
			text = "select 'Employee Attachments: ' + EMPNUMBER + ' - ' + EMPNAME from EMPLOYEES where EMPNUMBER = @empKey0 and PAYROLLID = @empKey1;";
			break;
		}
		case "INVENTORY":
			text = "select 'Stock Attachments: ' + ltrim(rtrim(StkCode)) + ' - ' + ltrim(rtrim(StkDesc)) from INVENTORY where StkID = @refKey;";
			break;
		case "INVOICEHEADER":
			text = "select 'Invoice Attachments: ' + ltrim(rtrim(InvNumber)) + ' - ' + ltrim(rtrim(InvOrderNo)) + ' - ' + ltrim(rtrim(InvDebtor)) from INVOICEHEADER where InvID = @refKey;";
			break;
		case "JOBCARDHEADER":
			text = "select 'Job Card Attachments: ' + ltrim(rtrim([JobCard#])) + ' - ' + ltrim(rtrim(JobDescription)) from JOBCARDHEADER where JobCardID = @refKey;";
			break;
		case "JOURNALHEADER":
			text = "select 'Journal Attachments: ' + ltrim(rtrim(JnlHeadBatch)) + ' - ' + ltrim(rtrim(JnlHeadDescription)) from JOURNALHEADER where JnlHeadID = @refKey;";
			break;
		case "PLANTANDEQ":
			text = "select 'Plant Attachments: ' + ltrim(rtrim(PeNumber)) + ' - ' + ltrim(rtrim(PeName)) from PLANTANDEQ where PeNumber = @refKey;";
			break;
		case "PLANTSERVICETYPES":
			text = "select 'Plant Service Type Attachments: ' + ltrim(rtrim(ServName)) + ' - ' + ltrim(rtrim(ServDescripsin)) from PLANTSERVICETYPES where ServID = @refKey;";
			break;
		case "REQ":
			if (refKey.Contains('|'))
			{
				string[] array3 = refKey.Split('|');
				list.Clear();
				list.Add("@reqKey0");
				list.Add(array3[0].Trim());
				text = "select 'Requisition Attachments: ' + ltrim(rtrim(REQNUMBER)) + ' - ' + ltrim(rtrim(REQSUBJECT)) from REQ where REQID = @reqKey0;";
			}
			else
			{
				text = "select 'Requisition Attachments: ' + ltrim(rtrim(REQNUMBER)) + ' - ' + ltrim(rtrim(REQSUBJECT)) from REQ where REQID = @refKey;";
			}
			break;
		case "SUBCONTRACTORS":
			text = "select 'Subcontractors Attachments: ' + ltrim(rtrim(SubNumber)) + ' - ' + ltrim(rtrim(SubName)) from SUBCONTRACTORS where SubNumber = @refKey;";
			break;
		case "SUBCONTRACTORSBANK":
			text = "select 'Subcontractors Bank Attachments: ' + ltrim(rtrim(CredNumber)) + ' - ' + ltrim(rtrim(CredAccName)) from SUBCONTRACTORSBANK where CredBankID = @refKey;";
			break;
		case "SUBCRECONS":
			text = "select 'Subcontractors Recon Attachments: ' + cast(SUBCRECONS.ReconID as nvarchar(50)) + ' - ' + ltrim(rtrim(SUBCONTRACTORS.SubNumber)) + ' - ' + ltrim(rtrim(SUBCONTRACTORS.SubName)) from SUBCRECONS left outer join SUBCONTRACTORS on SUBCRECONS.SubConNumber = SUBCONTRACTORS.SubID where SUBCRECONS.ReconID = @refKey";
			break;
		case "INVOICEPENDING":
			text = "select 'Pending Invoice Attachments: ' + INVNO from INVOICEPENDING where ID = @refKey;";
			break;
		case "TRANSACTIONS":
			if (refKey.Contains('|') || refKey.Contains('#'))
			{
				int num = refKey.IndexOf("#");
				if (num >= 0)
				{
					refKey = refKey.Substring(0, num);
				}
				text2 = "Transaction Attachments: " + refKey;
			}
			else
			{
				text = "select top 1 'Transaction Attachments: ' + ltrim(rtrim(BatchRef)) from TRANSACTIONS where TRANGRP = @refKey;";
			}
			break;
		case "DELIVERIES":
		{
			string[] array2 = refKey.Split('|');
			text2 = "Delivery Attachments: " + array2[0].Trim() + " - " + array2[1].Trim();
			break;
		}
		case "PLANTHIREDETAIL":
		{
			string[] array = refKey.Split('|');
			text2 = "Plant Hire Attachments: " + array[0].Trim() + " - " + array[1].Trim();
			break;
		}
		case "REQPLANTHIRERETURNSHEAD":
			text2 = "Plant Hire Returns Attachments: " + refKey;
			break;
		case "UDE":
			text2 = "User Defined Export Attachments: " + refKey;
			break;
		default:
			text2 = string.Empty;
			text = string.Empty;
			break;
		}
		if (string.IsNullOrEmpty(text))
		{
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "Attachments: " + refTable + " - " + refKey;
			}
		}
		else
		{
			text2 = DatabaseAdapter.GetScalar(text, list.ToArray(), shortName, 120).AsString();
		}
		return text2;
	}
}
