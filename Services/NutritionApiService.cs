using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using SmartNutrition.Models;

namespace SmartNutrition.Services
{
    public class NutritionApiService : INutritionApiService
    {
        private readonly IHttpClientFactory _factory;
        private readonly IConfiguration _config;
        private readonly ILogger<NutritionApiService> _logger;

        public NutritionApiService(IHttpClientFactory factory, IConfiguration config, ILogger<NutritionApiService> logger)
        {
            _factory = factory;
            _config = config;
            _logger = logger;
        }

        public async Task<NutritionInfo> GetNutritionForIngredientAsync(string ingredientName, double grams, CancellationToken ct = default)
        {
            var baseUrl = _config["NutritionApi:BaseUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                return GetMockNutrition(ingredientName, grams);
            }

            try
            {
                var client = _factory.CreateClient("NutritionApi");
                // Example for a provider — adapt body/headers per API docs
                var body = new { query = $"{grams}g {ingredientName}" };
                using var resp = await client.PostAsJsonAsync(baseUrl, body, ct);
                resp.EnsureSuccessStatusCode();
                var json = await resp.Content.ReadAsStringAsync(ct);
                var doc = JsonDocument.Parse(json);

                // Sample parsing — change per actual API
                if (doc.RootElement.TryGetProperty("calories", out var cal))
                {
                    return new NutritionInfo
                    {
                        Calories = cal.GetDouble(),
                        Protein = doc.RootElement.GetProperty("protein_g").GetDouble(),
                        Fat = doc.RootElement.GetProperty("fat_g").GetDouble(),
                        Carbs = doc.RootElement.GetProperty("carbs_g").GetDouble()
                    };
                }

                return GetMockNutrition(ingredientName, grams);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Nutrition API error for {ingredient}", ingredientName);
                return GetMockNutrition(ingredientName, grams);
            }
        }

        private NutritionInfo GetMockNutrition(string name, double grams)
        {
            var n = name.ToLower();
            double calPer100 = 100; double p = 5, f = 5, c = 10;
            if (n.Contains("chicken") || n.Contains("пиле")) { calPer100 = 165; p = 31; f = 3.6; c = 0; }
            else if (n.Contains("egg") || n.Contains("яйц")) { calPer100 = 155; p = 13; f = 11; c = 1.1; }
            else if (n.Contains("rice") || n.Contains("ориз")) { calPer100 = 130; p = 2.7; f = 0.3; c = 28; }
            else if (n.Contains("apple") || n.Contains("ябълка")) { calPer100 = 52; p = 0.3; f = 0.2; c = 14; }
            var factor = grams / 100.0;
            return new NutritionInfo
            {
                Calories = Math.Round(calPer100 * factor, 2),
                Protein = Math.Round(p * factor, 2),
                Fat = Math.Round(f * factor, 2),
                Carbs = Math.Round(c * factor, 2)
            };
        }
    }
}
