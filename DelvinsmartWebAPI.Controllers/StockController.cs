using System.Data;
using DelvinsmartWebAPI.Models.Generic;
using DelvinsmartWebAPI.Models.Stock;
using DelvinsmartWebAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DelvinsmartWebAPI.Controllers;

[Authorize]
[ApiController]
[Produces("application/json", new string[] { })]
public class StockController : ControllerBase
{
	private IInfrastructureRepository _infrastructureRepository;

	private IStockRepository _stockRepository;

	public StockController(IInfrastructureRepository infrastructureRepository, IStockRepository stockRepository)
	{
		_infrastructureRepository = infrastructureRepository;
		_stockRepository = stockRepository;
	}

	[Route("api/Stock/CreateStockRequisition")]
	[HttpPost]
	public StockRequisitionResult CreateStockRequisition([FromBody] StockRequisition stockRequisitionDTO)
	{
		string orgIdFromClaim = Infrastructure.GetOrgIdFromClaim(User.Identity);
		string shortNameFromClaim = Infrastructure.GetShortNameFromClaim(User.Identity);
		string valueFromClaim = Infrastructure.GetValueFromClaim(User.Identity, "UserId");
		StockRequisition stockRequisition = Infrastructure.HtmlEncodeClass(stockRequisitionDTO);
		_infrastructureRepository.CheckUserAccess(User.Identity, shortNameFromClaim, "Stock", "CreateStockRequisition");
		DataSet dataSet = _stockRepository.CreateStockRequisition(stockRequisition, valueFromClaim, orgIdFromClaim, shortNameFromClaim);
		StockRequisitionResult stockRequisitionResult = new StockRequisitionResult();
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		int result = -1;
		stockRequisitionResult.RequistionNumber = dataRow["RequistionNumber"].ToString();
		int.TryParse(dataRow["RequistionId"].ToString(), out result);
		stockRequisitionResult.RequistionId = result;
		if (dataSet.Tables.Count == 2)
		{
			stockRequisitionResult.requisitionErrors = Infrastructure.DataTableToList<InsertErrors>(dataSet.Tables[1]);
		}
		return stockRequisitionResult;
	}
}
