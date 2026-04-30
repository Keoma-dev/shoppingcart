using GroceryApp.Domain.Models;

public interface IGroceryListRepository
{
    Task<GroceryList> GetGroceryListByIdAsync(string id);

    Task<IEnumerable<GroceryList>> GetGroceryListsAsync();

    Task CreateGroceryListAsync(GroceryList groceryList);

    Task UpdateGroceryListAsync(GroceryList groceryList);

    Task DeleteGroceryListAsync(string id);
}