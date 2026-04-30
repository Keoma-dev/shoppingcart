using GroceryApp.Api.Dtos;

public static class ProductSeed
{
    public static List<ProductDto> GetProducts() => new()
    {
        new ProductDto
        {
            ProductId = "P001",
            StoreId = "S001",
            Display = new ProductDisplayDto
            {
                Name = "Bananas",
                Brand = "FreshFarm",
                ImageUrl = "https://example.com/images/bananas.jpg",
                Description = "Fresh organic bananas",
                Category = "Fruits",
                IsAvailable = true
            },
            Pricing = new ProductPricingDto
            {
                Price = 1.99m,
                OriginalPrice = 2.49m,
                IsInPromotion = true,
                Currency = "EUR",
                Unit = "kg",
                UnitPrice = 1.99m
            },
            Nutrition = new ProductNutritionDto
            {
                Calories = 89,
                Carbohydrates = 22.8m,
                Protein = 1.1m,
                Fat = 0.3m,
                Sugar = 12.2m,
                Fiber = 2.6m
            }
        },

        new ProductDto
        {
            ProductId = "P002",
            StoreId = "S001",
            Display = new ProductDisplayDto
            {
                Name = "Whole Milk",
                Brand = "DairyPure",
                ImageUrl = "https://example.com/images/milk.jpg",
                Description = "1L whole milk",
                Category = "Dairy",
                IsAvailable = true
            },
            Pricing = new ProductPricingDto
            {
                Price = 1.29m,
                OriginalPrice = 1.29m,
                IsInPromotion = false,
                Currency = "EUR",
                Unit = "liter",
                UnitPrice = 1.29m
            },
            Nutrition = new ProductNutritionDto
            {
                Calories = 60,
                Carbohydrates = 4.8m,
                Protein = 3.2m,
                Fat = 3.3m,
                Sugar = 5.0m,
                Fiber = 0m
            }
        },

        new ProductDto
        {
            ProductId = "P003",
            StoreId = "S001",
            Display = new ProductDisplayDto
            {
                Name = "Chicken Breast",
                Brand = "Butcher's Best",
                ImageUrl = "https://example.com/images/chicken.jpg",
                Description = "Fresh chicken breast fillets",
                Category = "Meat",
                IsAvailable = true
            },
            Pricing = new ProductPricingDto
            {
                Price = 8.99m,
                OriginalPrice = 9.99m,
                IsInPromotion = true,
                Currency = "EUR",
                Unit = "kg",
                UnitPrice = 8.99m
            },
            Nutrition = new ProductNutritionDto
            {
                Calories = 165,
                Carbohydrates = 0m,
                Protein = 31m,
                Fat = 3.6m,
                Sugar = 0m,
                Fiber = 0m
            }
        },

        new ProductDto
        {
            ProductId = "P004",
            StoreId = "S001",
            Display = new ProductDisplayDto
            {
                Name = "Whole Wheat Bread",
                Brand = "BakeHouse",
                ImageUrl = "https://example.com/images/bread.jpg",
                Description = "Healthy whole wheat bread loaf",
                Category = "Bakery",
                IsAvailable = true
            },
            Pricing = new ProductPricingDto
            {
                Price = 2.49m,
                OriginalPrice = 2.99m,
                IsInPromotion = true,
                Currency = "EUR",
                Unit = "piece",
                UnitPrice = 2.49m
            },
            Nutrition = new ProductNutritionDto
            {
                Calories = 247,
                Carbohydrates = 41m,
                Protein = 13m,
                Fat = 4.2m,
                Sugar = 6m,
                Fiber = 7m
            }
        },

        new ProductDto
        {
            ProductId = "P005",
            StoreId = "S002",
            Display = new ProductDisplayDto
            {
                Name = "Orange Juice",
                Brand = "SunnyFresh",
                ImageUrl = "https://example.com/images/orange-juice.jpg",
                Description = "Fresh squeezed orange juice",
                Category = "Beverages",
                IsAvailable = true
            },
            Pricing = new ProductPricingDto
            {
                Price = 3.49m,
                OriginalPrice = 3.49m,
                IsInPromotion = false,
                Currency = "EUR",
                Unit = "liter",
                UnitPrice = 3.49m
            },
            Nutrition = new ProductNutritionDto
            {
                Calories = 45,
                Carbohydrates = 10.4m,
                Protein = 0.7m,
                Fat = 0.2m,
                Sugar = 8.4m,
                Fiber = 0.2m
            }
        },

        new ProductDto
        {
            ProductId = "P006",
            StoreId = "S002",
            Display = new ProductDisplayDto
            {
                Name = "Eggs (12 pack)",
                Brand = "FarmGold",
                ImageUrl = "https://example.com/images/eggs.jpg",
                Description = "Free-range eggs",
                Category = "Dairy",
                IsAvailable = true
            },
            Pricing = new ProductPricingDto
            {
                Price = 2.99m,
                OriginalPrice = 3.49m,
                IsInPromotion = true,
                Currency = "EUR",
                Unit = "dozen",
                UnitPrice = 2.99m
            },
            Nutrition = new ProductNutritionDto
            {
                Calories = 155,
                Carbohydrates = 1.1m,
                Protein = 13m,
                Fat = 11m,
                Sugar = 1.1m,
                Fiber = 0m
            }
        }
    };
}