namespace SmartNutrition.Models
{
    public class UserRequest
    {
        public int Id { get; set; }
        public string IngredientsCsv { get; set; } = "";
        public int TargetCalories { get; set; }
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public int? ResultRecipeId { get; set; }
    }
}
