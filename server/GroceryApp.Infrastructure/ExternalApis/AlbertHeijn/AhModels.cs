using System.Text.Json.Serialization;

public record AhProductResponse
{
    public required ICollection<AhProduct> Products { get; init; }
}

public record AhProduct
{
    public required int WebShopId { get; init; }

    public required string Title { get; init; }

    public required decimal PriceBeforeBonus { get; init; }

    public List<AhImage> Images { get; init; }
}

public record AhImage
{
    public required string Url { get; init; }
}

public record AhAuthTokenResponse
{
    [JsonPropertyName("access_token")]
    public required string AccessToken { get; init; }

    [JsonPropertyName("expires_in")]
    public required int ExpiresIn { get; init; }
}