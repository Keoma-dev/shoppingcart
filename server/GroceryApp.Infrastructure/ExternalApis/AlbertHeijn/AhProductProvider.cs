using System.Net.Http.Json;
using Microsoft.Extensions.Options;

public class AhProductProvider(
    IOptions<AhOptions> options,
    HttpClient httpClient) : IProductProvider
{
    private readonly AhOptions _options = options.Value;

    public async Task<IEnumerable<Product>> GetProductsAsync(GetProductsQuery query)
    {
        var url = $"{_options.BaseUrl}{_options.ProductsPath}?query={query.Query}&page={query.Page}&size={query.Size}";

        var response = await httpClient.GetAsync(url);
        var raw = await response.Content.ReadAsStringAsync();
        Console.WriteLine((int)response.StatusCode);
        Console.WriteLine(raw);

        var data = await response.Content.ReadFromJsonAsync<AhProductResponse>();

        if (data is null)
        {
            throw new Exception("Failed to retrieve products from Albert Heijn API");
        }

        return data.Products.Select(product => new Product
        {
            Id = product.WebShopId.ToString(),
            Name = product.Title,
            Price = product.PriceBeforeBonus,
            ImageUrl = product.Images.FirstOrDefault()?.Url
        });
    }
}