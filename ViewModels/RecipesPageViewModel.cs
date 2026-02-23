using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using shephjl_Recipes_Explorer.Models;
using shephjl_Recipes_Explorer.Services;

namespace shephjl_Recipes_Explorer.ViewModels;

public class RecipesPageViewModel : INotifyPropertyChanged
{
    private readonly RecipeStorageService _storageService;
    
    public ObservableCollection<Recipe> Recipes { get; set; }

    public RecipesPageViewModel(RecipeStorageService storageService)
    {
        _storageService = storageService;
        Recipes = new ObservableCollection<Recipe>();
        LoadRecipes();
    }

    private async void LoadRecipes()
    {
        try
        {
            var recipes = await _storageService.LoadRecipesAsync();
            
            Recipes.Clear();
            foreach (var recipe in recipes)
            {
                Recipes.Add(recipe);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading recipes: {ex.Message}");
        }
    }

    public async Task AddRecipeAsync(Recipe recipe)
    {
        Recipes.Add(recipe);
        await _storageService.SaveRecipesAsync(Recipes.ToList());
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    
    protected void OnPropertyChanged(
        [CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(
            this, new PropertyChangedEventArgs(name));
    }
}
