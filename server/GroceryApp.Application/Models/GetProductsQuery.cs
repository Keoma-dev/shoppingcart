public record GetProductsQuery
{
    public string? Query { get; init; }

    public int? Page { get; init; }

    public int? Size { get; init; }
}