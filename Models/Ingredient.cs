using Smart_Nutrition.Models;
using SmartNutrition.Models;

namespace SmartNutrition.Models
{
    public class Ingredient
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public double Quantity { get; set; } // grams
        public string Unit { get; set; } = "g";
        public NutritionInfo? Nutrition { get; set; }

        public double Calories => Nutrition?.Calories ?? 0;
        public double Protein => Nutrition?.Protein ?? 0;
        public double Carbs => Nutrition?.Carbs ?? 0;
        public double Fat => Nutrition?.Fat ?? 0;
    }
}
