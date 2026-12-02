using System.Data;
using DelvinsmartWebAPI.Models.Stock;

namespace DelvinsmartWebAPI.Repositories;

public interface IStockRepository
{
	DataSet CreateStockRequisition(StockRequisition stockRequisition, string UserId, string OrgId, string ShortName);
}
