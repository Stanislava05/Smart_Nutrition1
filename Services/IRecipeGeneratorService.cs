using SmartNutrition.Models;

namespace SmartNutrition.Services
{
    public interface IRecipeGeneratorService
    {
        Task<Recipe> BuildRecipeAsync(string[] ingredients, int targetCalories, CancellationToken ct = default);
    }
}
