namespace GroceryApp.Api.Dtos;

public record class GroceryListDto
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    public string Name { get; init; }
}
