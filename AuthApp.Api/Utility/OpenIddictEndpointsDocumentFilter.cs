using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

/// <summary>
/// 
/// </summary>
public class OpenIddictEndpointsDocumentFilter : IDocumentFilter
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="swaggerDoc"></param>
    /// <param name="context"></param>
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        // Add /connect/token endpoint
        swaggerDoc.Paths.Add("/connect/token", new OpenApiPathItem
        {
            Operations =
            {
                [OperationType.Post] = new OpenApiOperation
                {
                    Tags = new List<OpenApiTag> { new OpenApiTag { Name = "OpenIddict" } },
                    Summary = "Token endpoint",
                    Description = "Exchanges user credentials or authorization code for an access token.",
                    RequestBody = new OpenApiRequestBody
                    {
                        Required = true,
                        Content = new Dictionary<string, OpenApiMediaType>
                        {
                            ["application/x-www-form-urlencoded"] = new OpenApiMediaType
                            {
                                Schema = new OpenApiSchema
                                {
                                    Type = "object",
                                    Properties = new Dictionary<string, OpenApiSchema>
                                    {
                                        ["grant_type"] = new OpenApiSchema { Type = "string", Example = new OpenApiString("password") },
                                        ["username"] = new OpenApiSchema { Type = "string", Example = new OpenApiString("admin@example.com") },
                                        ["password"] = new OpenApiSchema { Type = "string", Example = new OpenApiString("your-password") },
                                        ["scope"] = new OpenApiSchema { Type = "string", Example = new OpenApiString("openid profile") },
                                        ["client_id"] = new OpenApiSchema { Type = "string", Example = new OpenApiString("mvc-client-1") },
                                        ["client_secret"] = new OpenApiSchema { Type = "string", Example = new OpenApiString("secret1") },
                                    },
                                    Required = new HashSet<string> { "grant_type" }
                                }
                            }
                        }
                    },
                    Responses = new OpenApiResponses
                    {
                        ["200"] = new OpenApiResponse
                        {
                            Description = "Token response",
                            Content = new Dictionary<string, OpenApiMediaType>
                            {
                                ["application/json"] = new OpenApiMediaType
                                {
                                    Schema = new OpenApiSchema
                                    {
                                        Type = "object",
                                        Properties = new Dictionary<string, OpenApiSchema>
                                        {
                                            ["access_token"] = new OpenApiSchema { Type = "string" },
                                            ["token_type"] = new OpenApiSchema { Type = "string" },
                                            ["expires_in"] = new OpenApiSchema { Type = "integer" }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        });
    }
}
