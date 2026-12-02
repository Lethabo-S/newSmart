using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace DelvinsmartWebAPI.Models.Notification;

public class APIParams
{
	public string Name { get; set; }

	public string Type { get; set; }

	public string Value { get; set; }

	[Newtonsoft.Json.JsonIgnore]
	[global::System.Text.Json.Serialization.JsonIgnore]
	public int Link { get; set; }
}
