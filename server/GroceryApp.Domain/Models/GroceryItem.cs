namespace GroceryApp.Domain.Models;

public class GroceryItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public required string ExternalProductId { get; set; }

    public bool IsPurchased { get; set; }

}
