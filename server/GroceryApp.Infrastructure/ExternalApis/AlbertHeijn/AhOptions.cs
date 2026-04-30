public record AhOptions
{
    public required string BaseUrl { get; init; }

    public required string AuthPath { get; init; }

    public required string ProductsPath { get; init; }

    public required string ClientId { get; init; }
}