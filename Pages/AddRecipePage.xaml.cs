using shephjl_Recipes_Explorer.Models;
using shephjl_Recipes_Explorer.Services;
using shephjl_Recipes_Explorer.ViewModels;

namespace shephjl_Recipes_Explorer.Pages;

public partial class AddRecipePage : ContentPage
{
    private readonly ImageService _imageService;
    private readonly RecipesPageViewModel _viewModel;
    private string? _selectedImagePath;
    
    private readonly List<IngredientInputRow> _ingredientRows = new();
    private readonly List<Entry> _instructionEntries = new();
    private readonly List<Entry> _equipmentEntries = new();

    public AddRecipePage(
        ImageService imageService, 
        RecipesPageViewModel viewModel)
    {
        InitializeComponent();
        _imageService = imageService;
        _viewModel = viewModel;
        
        AddIngredientRow();
        AddInstructionRow();
        AddEquipmentRow();
    }

    private async void OnAddPhotoClicked(object sender, EventArgs e)
    {
        try
        {
            var action = await DisplayActionSheetAsync(
                "Add Photo",
                "Cancel",
                null,
                "Take Photo",
                "Choose from Gallery");

            string? imagePath = action switch
            {
                "Take Photo" => await _imageService.TakePhotoAsync(),
                "Choose from Gallery" => 
                    await _imageService.PickAndSaveImageAsync(),
                _ => null
            };

            if (imagePath != null)
            {
                _selectedImagePath = imagePath;
                RecipeImage.Source = ImageSource.FromFile(imagePath);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private void OnAddIngredientClicked(object sender, EventArgs e)
    {
        AddIngredientRow();
    }

    private void OnAddInstructionClicked(object sender, EventArgs e)
    {
        AddInstructionRow();
    }

    private void OnAddEquipmentClicked(object sender, EventArgs e)
    {
        AddEquipmentRow();
    }

    private void AddIngredientRow()
    {
        var row = new IngredientInputRow();
        _ingredientRows.Add(row);
        
        var grid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitionCollection
            {
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) },
                new ColumnDefinition { Width = GridLength.Auto }
            },
            ColumnSpacing = 5
        };

        row.AmountEntry.Placeholder = "2";
        row.AmountEntry.Keyboard = Keyboard.Numeric;
        
        row.UnitEntry.Placeholder = "cups";
        
        row.IngredientEntry.Placeholder = "flour";

        var deleteButton = new Button
        {
            Text = "✕",
            BackgroundColor = Colors.Red,
            TextColor = Colors.White,
            FontAttributes =  FontAttributes.Bold,
            WidthRequest = 40
        };
        deleteButton.Clicked += (s, e) =>
        {
            IngredientsContainer.Children.Remove(grid);
            _ingredientRows.Remove(row);
        };

        grid.Add(row.AmountEntry, 0, 0);
        grid.Add(row.UnitEntry, 1, 0);
        grid.Add(row.IngredientEntry, 2, 0);
        grid.Add(deleteButton, 3, 0);

        IngredientsContainer.Children.Add(grid);
    }

    private void AddInstructionRow()
    {
        var entry = new Entry
        {
            Placeholder = $"Step {_instructionEntries.Count + 1}"
        };
        _instructionEntries.Add(entry);

        var grid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitionCollection
            {
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                new ColumnDefinition { Width = GridLength.Auto }
            },
            ColumnSpacing = 5
        };

        var deleteButton = new Button
        {
            Text = "✕",
            BackgroundColor = Colors.Red,
            TextColor = Colors.White,
            WidthRequest = 40
        };
        deleteButton.Clicked += (s, e) =>
        {
            InstructionsContainer.Children.Remove(grid);
            _instructionEntries.Remove(entry);
            UpdateInstructionPlaceholders();
        };

        grid.Add(entry, 0, 0);
        grid.Add(deleteButton, 1, 0);

        InstructionsContainer.Children.Add(grid);
    }

    private void AddEquipmentRow()
    {
        var entry = new Entry
        {
            Placeholder = "e.g., Mixing bowl"
        };
        _equipmentEntries.Add(entry);

        var grid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitionCollection
            {
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                new ColumnDefinition { Width = GridLength.Auto }
            },
            ColumnSpacing = 5
        };

        var deleteButton = new Button
        {
            Text = "✕",
            BackgroundColor = Colors.Red,
            TextColor = Colors.White,
            WidthRequest = 40
        };
        deleteButton.Clicked += (s, e) =>
        {
            EquipmentContainer.Children.Remove(grid);
            _equipmentEntries.Remove(entry);
        };

        grid.Add(entry, 0, 0);
        grid.Add(deleteButton, 1, 0);

        EquipmentContainer.Children.Add(grid);
    }

    private void UpdateInstructionPlaceholders()
    {
        for (int i = 0; i < _instructionEntries.Count; i++)
        {
            _instructionEntries[i].Placeholder = $"Step {i + 1}";
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(NameEntry.Text))
            {
                await DisplayAlertAsync(
                    "Validation Error", 
                    "Recipe name is required", 
                    "OK");
                return;
            }
            
            if (string.IsNullOrWhiteSpace(CategoryEntry.Text))
            {
                await DisplayAlertAsync(
                    "Validation Error",
                    "Category is required",
                    "OK"
                );
                return;
            }

            if (string.IsNullOrWhiteSpace(DescriptionEditor.Text))
            {
                await DisplayAlertAsync(
                    "Validation Error", 
                    "Description is required", 
                    "OK");
                return;
            }

            if (!int.TryParse(PrepTimeEntry.Text, out int prepTime) || 
                prepTime <= 0)
            {
                await DisplayAlertAsync(
                    "Validation Error", 
                    "Valid prep time is required", 
                    "OK");
                return;
            }

            if (!int.TryParse(CookTimeEntry.Text, out int cookTime) || 
                cookTime < 0)
            {
                await DisplayAlertAsync(
                    "Validation Error", 
                    "Valid cook time is required", 
                    "OK");
                return;
            }

            var ingredients = new List<Ingredient>();
            foreach (var row in _ingredientRows)
            {
                if (!string.IsNullOrWhiteSpace(row.IngredientEntry.Text))
                {
                    if (!double.TryParse(
                        row.AmountEntry.Text, out double amount))
                    {
                        await DisplayAlertAsync(
                            "Validation Error",
                            "All ingredient amounts must be valid numbers",
                            "OK");
                        return;
                    }

                    ingredients.Add(new Ingredient
                    {
                        Amount = amount,
                        Unit = row.UnitEntry.Text?.Trim() ?? "",
                        IngredientName = row.IngredientEntry.Text.Trim()
                    });
                }
            }

            if (ingredients.Count == 0)
            {
                await DisplayAlertAsync(
                    "Validation Error",
                    "At least one ingredient is required",
                    "OK");
                return;
            }

            var instructions = _instructionEntries
                .Where(e => !string.IsNullOrWhiteSpace(e.Text))
                .Select(e => e.Text!.Trim())
                .ToList();

            if (instructions.Count == 0)
            {
                await DisplayAlertAsync(
                    "Validation Error",
                    "At least one instruction is required",
                    "OK");
                return;
            }

            var equipment = _equipmentEntries
                .Where(e => !string.IsNullOrWhiteSpace(e.Text))
                .Select(e => e.Text!.Trim())
                .ToList();

            var recipe = new Recipe
            {
                Id = Guid.NewGuid().ToString(),
                Name = NameEntry.Text.Trim(),
                Description = DescriptionEditor.Text.Trim(),
                PrepTimeMinutes = prepTime,
                CookTimeMinutes = cookTime,
                Ingredients = ingredients,
                Instructions = instructions,
                EquipmentRequired = equipment,
                Image = _selectedImagePath ?? "placeholder_recipe.png"
            };

            await _viewModel.AddRecipeAsync(recipe);

            await DisplayAlertAsync("Success", "Recipe added!", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        var confirm = await DisplayAlertAsync(
            "Cancel",
            "Discard changes?",
            "Yes",
            "No");

        if (confirm)
        {
            if (_selectedImagePath != null)
            {
                _imageService.DeleteImage(_selectedImagePath);
            }
            
            await Navigation.PopAsync();
        }
    }

    private class IngredientInputRow
    {
        public Entry AmountEntry { get; set; } = new Entry();
        public Entry UnitEntry { get; set; } = new Entry();
        public Entry IngredientEntry { get; set; } = new Entry();
    }
}