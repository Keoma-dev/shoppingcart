using System.ComponentModel.DataAnnotations;

namespace GroceryApp.Api.Dtos;

public record CreateGroceryListDto([Required][StringLength(50)] string Name);
