using shephjl_Recipes_Explorer.ViewModels;
using shephjl_Recipes_Explorer.Models;
using shephjl_Recipes_Explorer.Services;

namespace shephjl_Recipes_Explorer.Pages;

public partial class RecipesPage : ContentPage
{
    private RecipesPageViewModel ViewModel =>
        (RecipesPageViewModel)BindingContext;

    public RecipesPage(RecipesPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnRecipeTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is Recipe selectedRecipe)
        {
            Console.WriteLine($"Recipe tapped: {selectedRecipe.Name}");
            
            // Navigate to details page
            await Navigation.PushAsync(
                new RecipeDetailsPage(selectedRecipe));
        }
    }
    
    private async void OnAddRecipeClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddRecipePage(
            new ImageService(), 
            ViewModel));
    }
}
