using System;

namespace DelvinsmartWebAPI.Models.MasterData;

public class AttributeValue
{
	public string Name { get; set; }

	public string Value { get; set; }

	public string ColType { get; set; }

	public string ColSize { get; set; }

	public string TableName { get; set; }

	public int UserId { get; set; }

	public DateTime LogDateTime { get; set; }
}
