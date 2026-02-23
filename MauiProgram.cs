using Microsoft.Extensions.Logging;
using shephjl_Recipes_Explorer.Pages;
using shephjl_Recipes_Explorer.Services;
using shephjl_Recipes_Explorer.ViewModels;

namespace shephjl_Recipes_Explorer;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});
		builder.Services.AddSingleton<RecipeStorageService>();
		builder.Services.AddSingleton<ImageService>();
		builder.Services.AddSingleton<RecipesPageViewModel>();
		builder.Services.AddSingleton<RecipesPage>();
		
		builder.Services.AddTransient<RecipeDetailsPage>();
		builder.Services.AddTransient<AddRecipePage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
