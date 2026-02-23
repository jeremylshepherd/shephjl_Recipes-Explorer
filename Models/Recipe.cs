using System.Text.Json.Serialization;

namespace shephjl_Recipes_Explorer.Models;

public class Recipe
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public string Category { get; set; }
    public required string Description { get; set; }
    public required List<Ingredient> Ingredients { get; set; }
    public required List<string> Instructions { get; set; }
    public int PrepTimeMinutes { get; set; }
    public int CookTimeMinutes { get; set; }
    public required List<string>? EquipmentRequired { get; set; }
    public required string? Image { get; set; }
}

public class Ingredient
{
    public required string Unit { get; set; }
    public double Amount { get; set; }
    public required string IngredientName { get; set; }
}