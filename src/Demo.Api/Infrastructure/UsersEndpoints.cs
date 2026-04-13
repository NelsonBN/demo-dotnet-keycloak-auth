using System.Security.Claims;

namespace Demo.Api.Infrastructure;

public static class UsersEndpoints
{
    public static void MapUsersEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("users")
            .RequireAuthorization();

        group.MapGet("claims", (ClaimsPrincipal claimsPrincipal) =>
        {
            var claims = claimsPrincipal.Claims.ToDictionary(c => c.Type, c => c.Value);
            return Results.Ok(claims);
        });
    }
}
