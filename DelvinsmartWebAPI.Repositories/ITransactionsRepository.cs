using System;
using System.Data;

namespace DelvinsmartWebAPI.Repositories;

public interface ITransactionsRepository
{
	DataSet GetLedgerTransactions(int year, int period, long skipRows, string ledgerCode, string orgId, string shortName);

	DataSet GetTranscations(int year, int period, long skipRows, int transactionId, string orgId, string shortName);

	DataSet GetSubCRecons(DateTime? lastEdited, bool unpostedOnly, string contractNumber, bool activeOnly, long skipRows, string orgId, string shortName);

	DataTable GetAccruals(string accrualDate, string alloc, long skipRows, string orgId, string userId, string shortName);
}
