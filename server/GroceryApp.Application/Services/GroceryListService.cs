using GroceryApp.Domain.Models;

public class GroceryListService(IGroceryListRepository groceryListRepository)
{
    public Task<GroceryList> GetGroceryListByIdAsync(string id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<GroceryList>> GetGroceryListsAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<GroceryList> CreateGroceryListAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Grocery list name cannot be empty.", nameof(name));
        }

        var newGroceryList = new GroceryList
        {
            Name = name,
        };

        await groceryListRepository.CreateGroceryListAsync(newGroceryList);

        return newGroceryList;
    }

    public Task UpdateGroceryListAsync(GroceryList groceryList)
    {
        throw new NotImplementedException();
    }

    public Task DeleteGroceryListAsync(string id)
    {
        throw new NotImplementedException();
    }
}