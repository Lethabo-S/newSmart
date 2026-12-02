using System.Collections.Generic;
//using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace DelvinsmartWebAPI.Swagger;

public class RemoveSchemasDocumentFilter : IDocumentFilter
{
	public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
	{
		foreach (KeyValuePair<string, OpenApiSchema> schema in swaggerDoc.Components.Schemas)
		{
			if (schema.Key == "ODataQueryOptions")
			{
				swaggerDoc.Components.Schemas.Remove(schema.Key);
			}
		}
	}
}
