using System.Collections.Generic;
using System.Linq;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace DelvinsmartWebAPI.Swagger;

public class SwaggerDocumentFilter : IDocumentFilter
{
	public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
	{
		List<KeyValuePair<string, OpenApiPathItem>> list = swaggerDoc.Paths.ToList();
		foreach (KeyValuePair<string, OpenApiPathItem> item in list)
		{
			if (!item.Key.ToString().Contains("GetOrderList"))
			{
				continue;
			}
			foreach (KeyValuePair<OperationType, OpenApiOperation> operation in item.Value.Operations)
			{
				operation.Value.RequestBody = null;
			}
		}
	}
}
