using System;

namespace DelvinsmartWebAPI.Models.MasterData;

public class Assets
{
	public int AssetID { get; set; }

	public int BorgID { get; set; }

	public string AssetNumber { get; set; }

	public string AssetName { get; set; }

	public DateTime AssetPDate { get; set; }

	public decimal AssetPPrice { get; set; }

	public decimal AssetInitAllow { get; set; }

	public string AssetDepMethod { get; set; }

	public decimal AssetPeriod { get; set; }

	public decimal AssetBookValue { get; set; }

	public decimal AssetAccumDep { get; set; }

	public decimal AssetMarketValue { get; set; }

	public DateTime AssetLastPostDate { get; set; }

	public decimal AssetLifeHours { get; set; }

	public decimal AssetHrsToDate { get; set; }

	public string AssetDepCode { get; set; }

	public string AssetAlloc { get; set; }

	public string AssetOppCode { get; set; }

	public string AssetOppAlloc { get; set; }

	public decimal AssetDepProg { get; set; }

	public decimal AssetSalvage { get; set; }

	public decimal AssetDepTM { get; set; }

	public decimal AssetAdd { get; set; }

	public decimal AssetSale { get; set; }

	public decimal AssetRevalu { get; set; }

	public int ToJoinAsset { get; set; }

	public string AssetLocation { get; set; }

	public string AssetContact { get; set; }

	public string AssetCategory { get; set; }

	public int AssetAllocDiv { get; set; }

	public decimal Usage { get; set; }

	public int AssetStatus { get; set; }

	public DateTime AssetSellDate { get; set; }

	public decimal AssetSellAmount { get; set; }

	public string ASSETTAXDEPPERCS { get; set; }

	public int ASSETTAXDEPTYPE { get; set; }

	public decimal ASSETTAXYEARS { get; set; }

	public decimal ASSETTAXPPRICE { get; set; }

	public bool ASSETISIFRS { get; set; }

	public decimal LASTDEPTM { get; set; }

	public decimal ASSETSPLIT { get; set; }

	public decimal INSURANCEVALUE { get; set; }

	public decimal ASSETHRSTODATEPREV { get; set; }

	public bool BOOKVALUELESSSALVAGE { get; set; }

	public int LOGUSERID { get; set; }

	public DateTime LOGDATETIME { get; set; }
}
