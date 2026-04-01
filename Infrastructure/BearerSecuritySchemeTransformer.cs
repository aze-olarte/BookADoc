using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace BookADoc.Api.Infrastructure;

// IOpenApiDocumentTransformer lets you modify the OpenApi document that Scalar reads to generate its UI
// internal = only accessible within the project
// sealed = no other class can inherit from it
internal sealed class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer
{
    // This service knows all about the auth schemes registered in your app. 
    // Inject it to check whether Bearer auth was actually configured
    private readonly IAuthenticationSchemeProvider _authenticationSchemeProvider;

    public BearerSecuritySchemeTransformer(IAuthenticationSchemeProvider authenticationSchemeProvider)
    {
        _authenticationSchemeProvider = authenticationSchemeProvider;
    }

    public async Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        // Get all registered schems and check if "Bearer" is one of them
        var authenticationSchemes = await _authenticationSchemeProvider.GetAllSchemesAsync();
        if (authenticationSchemes.Any(authScheme => authScheme.Name == "Bearer"))
        {
            // Safely initialize Components and SecuritySchemes if they dont exist
            document.Components ??= new OpenApiComponents();
            document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

            // Register Bearer security scheme
            document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http, // HTTP auth scheme, not API key or OAuth
                Scheme = "bearer", // Bearer token auth
                In = ParameterLocation.Header, // token goes in the request header
                BearerFormat = "JWT" // token is JWT 
            };

            // Show the Authorize button on all endpoints
            foreach (var operation in document.Paths.Values.SelectMany(path => path.Operations))
            {
                operation.Value.Security ??= new List<OpenApiSecurityRequirement>();
                operation.Value.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });
            }
        }
    }
}