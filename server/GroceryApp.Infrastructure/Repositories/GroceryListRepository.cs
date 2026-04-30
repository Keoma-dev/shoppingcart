using GroceryApp.Domain.Models;
using GroceryApp.Infrastructure.Data;

public class GroceryListRepository(GroceryAppContext dbContext) : IGroceryListRepository
{
    public Task<GroceryList> GetGroceryListByIdAsync(string id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<GroceryList>> GetGroceryListsAsync()
    {
        throw new NotImplementedException();
    }

    public async Task CreateGroceryListAsync(GroceryList groceryList)
    {
        dbContext.GroceryLists.Add(groceryList);
        await dbContext.SaveChangesAsync();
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