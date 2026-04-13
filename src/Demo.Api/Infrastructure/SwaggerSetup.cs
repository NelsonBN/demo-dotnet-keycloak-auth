using Microsoft.AspNetCore.Routing.Constraints;
using Microsoft.OpenApi;

namespace Demo.Api.Infrastructure;

public static class SwaggerSetup
{
    public static void SetupSwagger(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.CustomSchemaIds(type => type.FullName!.Replace("+", "-"));
            options.AddSecurityDefinition("Keycloak", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Flows = new OpenApiOAuthFlows
                {
                    Implicit = new OpenApiOAuthFlow
                    {
                        AuthorizationUrl = new Uri(configuration["Authentication:AuthUrl"]!),
                        Scopes = new Dictionary<string, string>
                        {
                            ["openid"] = "openid",
                            ["profile"] = "profile"
                        }
                    }
                }
            });

            options.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
            {
                { new("Keycloak", doc), [] }
            });
        });

        services.Configure<RouteOptions>(options =>
            options.SetParameterPolicy<RegexInlineRouteConstraint>("regex"));
    }

    public static void SetupSwagger(this WebApplication app, IConfiguration configuration)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
            options.OAuthClientId(configuration["Authentication:ClientId"]));
    }
}
