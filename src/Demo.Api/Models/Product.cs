namespace Demo.Api.Models;

public class Product
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public uint Quantity { get; set; }
    public double Price { get; set; }
}
