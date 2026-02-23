using shephjl_Recipes_Explorer.Models;

namespace shephjl_Recipes_Explorer.Pages;

public partial class RecipeDetailsPage : ContentPage
{
    public RecipeDetailsPage(Recipe recipe)
    {
        InitializeComponent();
        BindingContext = recipe;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}