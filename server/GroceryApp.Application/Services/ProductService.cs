public class ProductService(
    IProductProvider productProvider)
{
    public Task<IEnumerable<Product>> GetProductsAsync(GetProductsQuery query)
    {
        return productProvider.GetProductsAsync(query);
    }
}