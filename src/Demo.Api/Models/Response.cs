namespace Demo.Api.Models;

public record Response(
    Guid Id,
    string Name,
    uint Quantity,
    double Price);
