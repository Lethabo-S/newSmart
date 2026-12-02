using System;
using System.Collections.Generic;
using System.Data;
using DelvinsmartWebAPI.Models.Transactions;
using DelvinsmartWebAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DelvinsmartWebAPI.Controllers;

[Authorize]
[ApiController]
[Produces("application/json", new string[] { })]
public class TransactionsController : Controller
{
	private readonly ITransactionsRepository _transactionsRepository;

	private readonly IInfrastructureRepository _infrastructureRepository;

	public TransactionsController(ITransactionsRepository transactionsRepository, IInfrastructureRepository infrastructureRepository)
	{
		_transactionsRepository = transactionsRepository;
		_infrastructureRepository = infrastructureRepository;
	}

	[Route("api/Transactions/GetLedgerTransactions")]
	[HttpGet]
	public LedgerTransactions GetLedgerTransactions(int Year, int Period, long SkipRows = 0L, string LedgerCode = "")
	{
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		_infrastructureRepository.CheckUserAccess(User.Identity, shortNameFromClaim, "Transactions", "GetLedgerTransactions");
		DataSet ledgerTransactions = _transactionsRepository.GetLedgerTransactions(Year, Period, SkipRows, LedgerCode, orgIdFromClaim, shortNameFromClaim);
		long totalCount = long.Parse(ledgerTransactions.Tables[0].Rows[0]["TotalCount"].ToString());
		List<LedgerTransaction> ledgerTransactions2 = Infrastructure.DataTableToList<LedgerTransaction>(ledgerTransactions.Tables[1]);
		LedgerTransactions ledgerTransactions3 = new LedgerTransactions();
		ledgerTransactions3.TotalCount = totalCount;
		ledgerTransactions3.ledgerTransactions = ledgerTransactions2;
		ledgerTransactions3.SkipRows = SkipRows;
		return ledgerTransactions3;
	}

	[Route("api/Transactions/GetTranscations")]
	[HttpGet]
	public Transcations GetTranscations(int Year, int Period, long SkipRows = 0L, int TransactionID = -1)
	{
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		_infrastructureRepository.CheckUserAccess(User.Identity, shortNameFromClaim, "Transactions", "GetTranscations");
		DataSet transcations = _transactionsRepository.GetTranscations(Year, Period, SkipRows, TransactionID, orgIdFromClaim, shortNameFromClaim);
		long totalCount = long.Parse(transcations.Tables[0].Rows[0]["TotalCount"].ToString());
		List<TranscationDetail> transcationDetails = Infrastructure.DataTableToList<TranscationDetail>(transcations.Tables[1]);
		Transcations transcations2 = new Transcations();
		transcations2.TotalCount = totalCount;
		transcations2.transcationDetails = transcationDetails;
		transcations2.SkipRows = SkipRows;
		return transcations2;
	}

	[Route("api/Transactions/GetSubCRecons")]
	[HttpGet]
	public SubCRecons GetSubCRecons(DateTime? LastEdited, bool UnpostedOnly, string ContractNumber, bool ActiveOnly, long SkipRows = 0L)
	{
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		_infrastructureRepository.CheckUserAccess(User.Identity, shortNameFromClaim, "Transactions", "GetSubCRecons");
		DataSet subCRecons = _transactionsRepository.GetSubCRecons(LastEdited, UnpostedOnly, ContractNumber, ActiveOnly, SkipRows, orgIdFromClaim, shortNameFromClaim);
		long totalCount = long.Parse(subCRecons.Tables[0].Rows[0]["TotalCount"].ToString());
		List<SubCRecon> subCRecons2 = Infrastructure.DataTableToList<SubCRecon>(subCRecons.Tables[1]);
		SubCRecons subCRecons3 = new SubCRecons();
		subCRecons3.TotalCount = totalCount;
		subCRecons3.subCRecons = subCRecons2;
		subCRecons3.SkipRows = SkipRows;
		return subCRecons3;
	}

	[Route("api/Transactions/GetAccruals")]
	[HttpGet]
	public Accruals GetAccruals(string AccrualDate, string Alloc, long SkipRows = 0L)
	{
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		_infrastructureRepository.CheckUserAccess(User.Identity, shortNameFromClaim, "Transactions", "GetAccruals");
		DataTable accruals = _transactionsRepository.GetAccruals(AccrualDate, Alloc, SkipRows, orgIdFromClaim, valueFromClaim, shortNameFromClaim);
		List<Accrual> accrual = Infrastructure.DataTableToList<Accrual>(accruals);
		int totalCount = 0;
		if (accruals.Rows.Count > 0 && accruals.Columns.Contains("TotalCount"))
		{
			totalCount = Convert.ToInt32(accruals.Rows[0]["TotalCount"]);
		}
		return new Accruals
		{
			accrual = accrual,
			SkipRows = SkipRows + 1000,
			TotalCount = totalCount
		};
	}
}
