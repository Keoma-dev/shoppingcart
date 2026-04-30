using System;

namespace GroceryApp.Api.Endpoints;

public static class ProductsEndpoints
{
    public static void MapProductsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/products");
        group.MapGet("/", GetProducts);
        group.MapGet("/{id}", GetProductById);
    }

    private static async Task<IResult> GetProducts(
        string query,
        int page,
        int size,
        ProductService productService)
    {
        var result = await productService.GetProductsAsync(new GetProductsQuery
        {
            Query = query,
            Page = page,
            Size = size
        });
        return Results.Ok(result);
    }

    private static IResult GetProductById(string id)
    {
        // Implementation to retrieve a product by ID
        return Results.Ok(new { ProductId = id, Name = "Sample Product" });
    }
}
