using GroceryApp.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace GroceryApp.Infrastructure.Data;

public class GroceryAppContext(DbContextOptions<GroceryAppContext> options)
 : DbContext(options)
{
    public DbSet<GroceryList> GroceryLists => Set<GroceryList>();
}
