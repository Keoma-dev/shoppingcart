namespace GroceryApp.Api.Dtos;

public record ProductDto
{
    public string ProductId { get; init; }

    public string StoreId { get; init; }

    public ProductDisplayDto Display { get; init; }

    public ProductPricingDto Pricing { get; init; }

    public ProductNutritionDto Nutrition { get; init; }
}

public record ProductDisplayDto
{
    public string Name { get; init; }

    public string Brand { get; init; }

    public string ImageUrl { get; init; }

    public string Description { get; init; }

    public string Category { get; init; }

    public bool IsAvailable { get; init; }
}


public record ProductPricingDto
{
    public decimal Price { get; init; }

    public decimal OriginalPrice { get; init; }

    public bool IsInPromotion { get; init; }

    public string Currency { get; init; }

    public string Unit { get; init; }

    public decimal UnitPrice { get; init; }
}

public record ProductNutritionDto
{
    public int Calories { get; init; }

    public decimal Carbohydrates { get; init; }

    public decimal Protein { get; init; }

    public decimal Fat { get; init; }

    public decimal Sugar { get; init; }

    public decimal Fiber { get; init; }
}
