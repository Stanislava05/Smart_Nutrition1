namespace SmartNutrition.Services
{
    public interface IMockAiService
    {
        Task<string> GenerateRecipeTextAsync(IEnumerable<string> ingredients, int targetCalories, CancellationToken ct = default);
    }
}
