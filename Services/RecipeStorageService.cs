using System.Text.Json;
using shephjl_Recipes_Explorer.Models;

namespace shephjl_Recipes_Explorer.Services;

public class RecipeStorageService
{
    private readonly string _filePath;

    public RecipeStorageService()
    {
        _filePath = Path.Combine(
            FileSystem.AppDataDirectory, "recipes.json");
    }

    public async Task<List<Recipe>> LoadRecipesAsync()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                var json = await File.ReadAllTextAsync(_filePath);
                var recipes = JsonSerializer.Deserialize<List<Recipe>>(
                    json, 
                    new JsonSerializerOptions 
                    { 
                        PropertyNameCaseInsensitive = true 
                    });
                return recipes ?? new List<Recipe>();
            }
            
            return await LoadBundledRecipesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading recipes: {ex.Message}");
            return new List<Recipe>();
        }
    }

    public async Task SaveRecipesAsync(List<Recipe> recipes)
    {
        try
        {
            var json = JsonSerializer.Serialize(
                recipes, 
                new JsonSerializerOptions 
                { 
                    WriteIndented = true 
                });
            await File.WriteAllTextAsync(_filePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving recipes: {ex.Message}");
        }
    }

    private async Task<List<Recipe>> LoadBundledRecipesAsync()
    {
        try
        {
            using var stream = await FileSystem
                .OpenAppPackageFileAsync("recipes.json");
            using var reader = new StreamReader(stream);
            var json = await reader.ReadToEndAsync();
            
            var recipes = JsonSerializer.Deserialize<List<Recipe>>(
                json,
                new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                });
            return recipes ?? new List<Recipe>();
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Error loading bundled recipes: {ex.Message}");
            return new List<Recipe>();
        }
    }
}