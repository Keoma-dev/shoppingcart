using GroceryApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class GroceryAppContextFactory : IDesignTimeDbContextFactory<GroceryAppContext>
{
    public GroceryAppContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<GroceryAppContext>();
        optionsBuilder.UseSqlite("Data Source=groceryapp.db");

        return new GroceryAppContext(optionsBuilder.Options);
    }
}