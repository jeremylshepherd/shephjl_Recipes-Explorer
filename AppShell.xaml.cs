using shephjl_Recipes_Explorer.Pages;

namespace shephjl_Recipes_Explorer;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		
		Routing.RegisterRoute(
			nameof(RecipeDetailsPage), 
			typeof(RecipeDetailsPage));
		Routing.RegisterRoute(
			nameof(AddRecipePage), 
			typeof(AddRecipePage));
	}
}
