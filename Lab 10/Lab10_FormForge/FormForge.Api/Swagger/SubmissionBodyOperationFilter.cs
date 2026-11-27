using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace FormForge.Api.Swagger;

/// <summary>Marks the public submit action so Swagger shows a JSON and a form-encoded request body.</summary>
[AttributeUsage(AttributeTargets.Method)]
public class SubmissionRequestBodyAttribute : Attribute { }

/// <summary>
/// The public endpoint reads the raw request (JSON or form-encoded, FR-1),
/// so Swagger cannot infer its body. This filter describes it for Swagger UI.
/// </summary>
public class SubmissionBodyOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (!context.MethodInfo.GetCustomAttributes(typeof(SubmissionRequestBodyAttribute), false).Any())
            return;

        var jsonSchema = new OpenApiSchema
        {
            Type = "object",
            AdditionalPropertiesAllowed = true,
            AdditionalProperties = new OpenApiSchema { Type = "string" },
            Example = new OpenApiObject
            {
                ["name"] = new OpenApiString("Ali Khan"),
                ["email"] = new OpenApiString("ali@example.com"),
                ["message"] = new OpenApiString("Hello from my static site!"),
                ["_gotcha"] = new OpenApiString("")
            }
        };

        var formSchema = new OpenApiSchema
        {
            Type = "object",
            Properties = new Dictionary<string, OpenApiSchema>
            {
                ["name"] = new() { Type = "string", Example = new OpenApiString("Sara Ahmed") },
                ["email"] = new() { Type = "string", Example = new OpenApiString("sara@example.com") },
                ["message"] = new() { Type = "string", Example = new OpenApiString("Sent as form-encoded") },
                ["_gotcha"] = new() { Type = "string", Description = "Honeypot field. Leave EMPTY for a real visitor; fill it to simulate a spam bot." },
                ["_redirect"] = new() { Type = "string", Description = "Optional. Must be an https/http URL on the form's AllowedDomain." },
                ["g-recaptcha-response"] = new() { Type = "string", Description = "Required only when the form has reCAPTCHA enabled." }
            }
        };

        operation.RequestBody = new OpenApiRequestBody
        {
            Required = true,
            Description = "Any fields the website's form sends. Special fields: _gotcha (honeypot), _redirect, g-recaptcha-response.",
            Content = new Dictionary<string, OpenApiMediaType>
            {
                ["application/json"] = new() { Schema = jsonSchema },
                ["application/x-www-form-urlencoded"] = new() { Schema = formSchema }
            }
        };
    }
}
