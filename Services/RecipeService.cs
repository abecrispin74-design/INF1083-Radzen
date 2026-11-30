using RecipeApp.Models;

namespace RecipeApp.Services;

public interface IRecipeService
{
    List<Recipe> GetRecipes();
    void AddRecipe(Recipe recipe);
    void DeleteRecipe(Guid id);
}

public sealed class RecipeService : IRecipeService
{
    private readonly List<Recipe> _recipes =
    [
        new Recipe { Name = "Omelette", CookingTime = 10 },
        new Recipe { Name = "Spaghetti bolognaise", CookingTime = 45 }
    ];

    public List<Recipe> GetRecipes() => _recipes.ToList();

    public void AddRecipe(Recipe recipe)
    {
        if (string.IsNullOrWhiteSpace(recipe.Name))
            throw new ArgumentException("Le nom est obligatoire.");
        if (_recipes.Any(r => r.Name.Equals(recipe.Name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Cette recette existe déjà.");
        _recipes.Add(recipe);
    }

    public void DeleteRecipe(Guid id)
    {
        var recipe = _recipes.FirstOrDefault(r => r.Id == id)
            ?? throw new KeyNotFoundException("Recette introuvable.");
        _recipes.Remove(recipe);
    }
}
