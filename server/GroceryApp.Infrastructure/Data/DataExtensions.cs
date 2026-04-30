using GroceryApp.Domain.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GroceryApp.Infrastructure.Data;

public static class DataExtensions
{
    public static void MigrateDatabase(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<GroceryAppContext>();
        dbContext.Database.Migrate();
    }

    public static void AddGroceryAppDb(
        this WebApplicationBuilder builder,
        string connectionString)
    {
        builder.Services.AddSqlite<GroceryAppContext>(
            connectionString,
            optionsAction: options => options.UseSeeding((context, _) =>
            {
                if (!context.Set<GroceryItem>().Any())
                {
                    context.Set<GroceryItem>().AddRange(
                        new GroceryItem { ExternalProductId = "Milk", IsPurchased = false },
                        new GroceryItem { ExternalProductId = "Bread", IsPurchased = false },
                        new GroceryItem { ExternalProductId = "Eggs", IsPurchased = false }
                    );

                    context.SaveChanges();
                }
            }));
    }
}
