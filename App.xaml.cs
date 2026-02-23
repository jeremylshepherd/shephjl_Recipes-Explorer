using Microsoft.Extensions.DependencyInjection;

namespace shephjl_Recipes_Explorer;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
		
		MainPage = new AppShell();
	}
}