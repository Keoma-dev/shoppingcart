namespace GroceryApp.Domain.Models;

public class GroceryList
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public required string Name { get; set; }

    public ICollection<GroceryItem> Items { get; set; }

}
