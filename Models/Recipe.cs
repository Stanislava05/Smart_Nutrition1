namespace SmartNutrition.Models
{
    public class Recipe
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Instructions { get; set; } = "";
       

        public List<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
        public NutritionInfo? TotalNutrition { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Computed properties за лесен достъп до хранителните стойности
        public double Calories => TotalNutrition?.Calories ?? Ingredients.Sum(i => i.Calories);
        public double Protein => TotalNutrition?.Protein ?? Ingredients.Sum(i => i.Protein);
        public double Carbs => TotalNutrition?.Carbs ?? Ingredients.Sum(i => i.Carbs);
        public double Fat => TotalNutrition?.Fat ?? Ingredients.Sum(i => i.Fat);

    }
}