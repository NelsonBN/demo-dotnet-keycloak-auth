namespace Demo.Api.Models;

public record Request(
    string Name,
    uint Quantity,
    double Price);
