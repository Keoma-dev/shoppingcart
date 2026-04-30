public interface IProductProvider
{
    Task<IEnumerable<Product>> GetProductsAsync(GetProductsQuery query);
}