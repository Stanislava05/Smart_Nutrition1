using System.Text;

namespace SmartNutrition.Services
{
    public class MockAiService : IMockAiService
    {
        public Task<string> GenerateRecipeTextAsync(IEnumerable<string> ingredients, int targetCalories, CancellationToken ct = default)
        {
            var ingList = ingredients.Select(i => i.Trim()).Where(i => !string.IsNullOrEmpty(i)).ToList();
            var sb = new StringBuilder();

            sb.AppendLine($"Рецепта за ~{targetCalories} kcal с: {string.Join(", ", ingList)}");
            sb.AppendLine();
            sb.AppendLine("Начин на приготвяне:");

            // Подготовка
            sb.AppendLine("1. Подготовка на продуктите:");
            foreach (var ing in ingList)
            {
                sb.AppendLine($"   - {ing}: измийте и нарежете на подходящи парчета.");
            }

            // Готвене
            sb.AppendLine("2. Готвене:");
            sb.AppendLine("   - Загрейте тиган или печка на средна температура.");
            sb.AppendLine("   - Използвайте нискомаслени методи: задушаване, печене или варене.");
            sb.AppendLine("   - Добавете съставките поетапно, започвайки с тези, които се готвят по-дълго.");

            // Овкусяване
            sb.AppendLine("3. Овкусяване и сервиране:");
            sb.AppendLine("   - Добавете подправки по вкус: сол, черен пипер, билки.");
            sb.AppendLine("   - Сервирайте топло, гарнирано с пресни зеленчуци или магданоз.");

            return Task.FromResult(sb.ToString());
        }

    }
}
