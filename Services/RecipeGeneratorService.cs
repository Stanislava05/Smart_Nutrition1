using Microsoft.Extensions.Logging;
using SmartNutrition.Data;
using SmartNutrition.Models;
using Microsoft.EntityFrameworkCore;

namespace SmartNutrition.Services
{
    public class RecipeGeneratorService : IRecipeGeneratorService
    {
        private readonly IMockAiService _ai;
        private readonly INutritionApiService _nutrition;
        private readonly AppDbContext _db;
        private readonly ILogger<RecipeGeneratorService> _logger;

        public RecipeGeneratorService(IMockAiService ai, INutritionApiService nutrition, AppDbContext db, ILogger<RecipeGeneratorService> logger)
        {
            _ai = ai;
            _nutrition = nutrition;
            _db = db;
            _logger = logger;
        }

        public async Task<Recipe> BuildRecipeAsync(string[] ingredients, int targetCalories, CancellationToken ct = default)
        {
            var text = await _ai.GenerateRecipeTextAsync(ingredients, targetCalories, ct);

            var tasks = ingredients.Select(async ing =>
            {
                double grams = 100;
                var nut = await _nutrition.GetNutritionForIngredientAsync(ing, grams, ct);
                return new Ingredient
                {
                    Name = ing,
                    Quantity = grams,
                    Unit = "g",
                    Nutrition = nut
                };
            });

            var ingredientObjs = (await Task.WhenAll(tasks)).ToList();

            var total = new NutritionInfo
            {
                Calories = ingredientObjs.Sum(i => i.Nutrition?.Calories ?? 0),
                Protein = ingredientObjs.Sum(i => i.Nutrition?.Protein ?? 0),
                Fat = ingredientObjs.Sum(i => i.Nutrition?.Fat ?? 0),
                Carbs = ingredientObjs.Sum(i => i.Nutrition?.Carbs ?? 0)
            };

            var recipe = new Recipe
            {
                Title = $"Авто-рецепта ~{targetCalories} kcal",
                Instructions = text,
                Ingredients = ingredientObjs,
                TotalNutrition = total,
                CreatedAt = DateTime.UtcNow
            };

            return recipe;
        }
    }
}
