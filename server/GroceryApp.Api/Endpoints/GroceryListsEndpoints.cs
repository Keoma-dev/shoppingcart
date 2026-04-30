using System;
using GroceryApp.Api.Dtos;
using GroceryApp.Domain.Models;
using GroceryApp.Infrastructure.Data;

namespace GroceryApp.Api.Endpoints;

public static class GroceryListsEndpoints
{
    const string GetGroceryListEndpointName = "GetGroceryList";

    public static void MapGroceryListsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/grocerylists");

        group.MapGet("/", GetGroceryLists);
        group.MapGet("/{id}", GetGroceryListById);
        group.MapPost("/", CreateGroceryList);
        group.MapPut("/{id}", UpdateGroceryList);
        group.MapDelete("/{id}", DeleteGroceryList);
    }

    private static IResult GetGroceryLists()
    {
        // Implementation to retrieve all grocery lists
        return Results.Ok(new[] { new { Id = Guid.NewGuid(), Name = "Sample List" } });
    }

    private static IResult GetGroceryListById(Guid id)
    {
        // Implementation to retrieve a grocery list by ID
        return Results.Ok(new { Id = id, Name = "Sample List" });
    }

    private static async Task<IResult> CreateGroceryList(
        CreateGroceryListDto newGroceryList,
        GroceryListService groceryListService)
    {
        var result = await groceryListService.CreateGroceryListAsync(newGroceryList.Name);
        return Results.Created("/grocerylists/{newId}", result);
    }

    private static IResult UpdateGroceryList(Guid id, UpdateGroceryListDto updatedGroceryList)
    {
        // Implementation to update an existing grocery list
        return Results.NoContent();
    }

    private static IResult DeleteGroceryList(Guid id)
    {
        // Implementation to delete a grocery list
        return Results.NoContent();
    }

}
