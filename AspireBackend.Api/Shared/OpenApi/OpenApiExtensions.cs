using Microsoft.Extensions.Options;
using AspireBackend.Api.Shared.Authentication;
using Microsoft.OpenApi;
using Scalar.AspNetCore;

namespace AspireBackend.Api.Shared.OpenApi;

public static class OpenApiExtensions
{
    public static WebApplicationBuilder AddScalarApi(this WebApplicationBuilder builder)
    {
        builder.Services.AddOpenApi(options =>
            options.AddDocumentTransformer((document, context, _) =>
            {
                var scalarAuthOptions = context.ApplicationServices
                    .GetRequiredService<IOptions<ScalarAuthOptions>>()
                    .Value;

                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
                document.Components.SecuritySchemes["OAuth2"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.OAuth2,
                    Flows = new OpenApiOAuthFlows
                    {
                        AuthorizationCode = new OpenApiOAuthFlow
                        {
                            AuthorizationUrl = new Uri(scalarAuthOptions.AuthorizationUrl),
                            TokenUrl = new Uri(scalarAuthOptions.TokenUrl),
                            RefreshUrl = new Uri(scalarAuthOptions.TokenUrl),
                            Scopes = scalarAuthOptions.ApiScopes.ToDictionary(scope => scope, scope => scope)
                        }
                    }
                };

                document.Security ??= [];
                document.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("OAuth2", document)] = [.. scalarAuthOptions.ApiScopes]
                });

                return Task.CompletedTask;
            }));

        return builder;
    }

    public static WebApplication UseScalar(this WebApplication app)
    {
        app.MapOpenApi();

        var scalarAuthOptions = app.Services.GetRequiredService<IOptions<ScalarAuthOptions>>().Value;

        app.MapScalarApiReference(options =>
        {
            options.WithTitle("Scalar Api Docs");
            options.DefaultHttpClient = new(ScalarTarget.CSharp, ScalarClient.HttpClient);

            options.AddDefaultScopes("OAuth2", scalarAuthOptions.ApiScopes);
            options.AddPreferredSecuritySchemes("OAuth2")
                .AddAuthorizationCodeFlow("OAuth2", flow =>
                {
                    flow.ClientId = scalarAuthOptions.ClientId;
                    flow.Pkce = Pkce.Sha256;
                    flow.SelectedScopes = scalarAuthOptions.ApiScopes;
                    flow.AuthorizationUrl = scalarAuthOptions.AuthorizationUrl;
                    flow.TokenUrl = scalarAuthOptions.TokenUrl;
                    flow.RefreshUrl = scalarAuthOptions.TokenUrl;
                });
        });

        return app;
    }
}