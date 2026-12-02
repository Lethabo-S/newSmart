using System.Text.Json.Serialization;

namespace DelvinsmartWebAPI;

public static class SystemEnums
{
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum ReferenceTable
	{
		REQ,
		INVOICEPENDING
	}

	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum System
	{
		POS,
		ACC
	}
}
