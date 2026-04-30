using System.ComponentModel.DataAnnotations;

namespace GroceryApp.Api.Dtos;

public record UpdateGroceryListDto([Required] string Name);