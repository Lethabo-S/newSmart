using System.Collections.Generic;
using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace DelvinsmartWebAPI.Models.Notification;

public class Config
{
	public string Type { get; set; }

	public string Name { get; set; }

	public string Api { get; set; }

	public List<APIParams> ApiParms { get; set; }

	public string URLType { get; set; }

	public string URL { get; set; }

	public string URLJWT { get; set; }

	public List<APIParams> URLParms { get; set; }

	public string Display1type { get; set; }

	public string Display1 { get; set; }

	public string Display2type { get; set; }

	public string Display2 { get; set; }

	public string Display3type { get; set; }

	public string Display3 { get; set; }

	[Newtonsoft.Json.JsonIgnore]
	[global::System.Text.Json.Serialization.JsonIgnore]
	public int LinkApiParms { get; set; }

	[Newtonsoft.Json.JsonIgnore]
	[global::System.Text.Json.Serialization.JsonIgnore]
	public int LinkURLJWTParms { get; set; }
}
