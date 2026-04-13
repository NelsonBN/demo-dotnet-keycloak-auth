using Demo.Api.Models;

namespace Demo.Api.Infrastructure;

public static class ProductsEndpoints
{
    public static void MapProductsEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("products")
            .RequireAuthorization();

        group.MapGet("", (ProductsRepository repository) =>
        {
            var products = repository
                .List()
                .Select(s => new Response(s.Id, s.Name, s.Quantity, s.Price));

            return Results.Ok(products);
        });


        group.MapGet("{id}", async (ProductsRepository repository, Guid id) =>
        {
            var product = repository.Get(id);
            if(product is null)
            {
                return Results.NotFound();
            }

            var response = new Response(
                product.Id,
                product.Name,
                product.Quantity,
                product.Price);

            return Results.Ok(response);
        }).WithName("GetProduct");


        group.MapPost("", (ProductsRepository repository, Request request) =>
        {
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Quantity = request.Quantity,
                Price = request.Price
            };

            repository.Add(product);

            return Results.CreatedAtRoute(
                "GetProduct",
                new { id = product.Id },
                product);
        });


        group.MapPut("{id}", (ProductsRepository repository, Guid id, Request request) =>
        {
            var product = repository.Get(id);
            if(product is null)
            {
                return Results.NotFound();
            }

            product.Name = request.Name;
            product.Quantity = request.Quantity;
            product.Price = request.Price;

            repository.Update(product);

            return Results.NoContent();
        });


        group.MapDelete("{id}", (ProductsRepository repository, Guid id) =>
        {
            if(!repository.Exists(id))
            {
                return Results.NotFound();
            }

            repository.Delete(id);

            return Results.NoContent();
        });
    }
}
