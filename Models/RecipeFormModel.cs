using System.ComponentModel.DataAnnotations;

namespace RecipeApp.Models;

public sealed class RecipeFormModel
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(60, MinimumLength = 2,
        ErrorMessage = "Le nom doit contenir de 2 à 60 caractères.")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 600,
        ErrorMessage = "Le temps doit être entre 1 et 600 minutes.")]
    public int CookingTime { get; set; } = 15;

    public string Category { get; set; } = "Repas";
}
