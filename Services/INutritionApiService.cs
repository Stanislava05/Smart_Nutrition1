using SmartNutrition.Models;

namespace SmartNutrition.Services
{
    public interface INutritionApiService
    {
        Task<NutritionInfo> GetNutritionForIngredientAsync(string ingredientName, double grams, CancellationToken ct = default);
    }
}
