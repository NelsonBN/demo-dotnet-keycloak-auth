using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Demo.Api.Infrastructure;

public static class AuthenticationSetup
{
    public static void SetupAuthentication(this IServiceCollection services, IConfiguration configuration)
        => services
            .AddAuthorization()
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.Audience = configuration["Authentication:Audience"];
                options.MetadataAddress = configuration["Authentication:MetadataUrl"]!;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Authentication:Issuer"],
                    ValidAudience = configuration["Authentication:Audience"],
                    ClockSkew = TimeSpan.Zero
                };
            });

    public static void SetupAuthentication(this WebApplication app)
        => app
            .UseAuthentication()
            .UseAuthorization();
}
