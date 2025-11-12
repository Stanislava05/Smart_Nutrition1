using Microsoft.EntityFrameworkCore;
using Smart_Nutrition.Models;
using SmartNutrition.Models;

namespace SmartNutrition.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Ingredient> Ingredients { get; set; } = null!;
        public DbSet<NutritionInfo> NutritionInfos { get; set; } = null!;
        public DbSet<Recipe> Recipes { get; set; } = null!;
        public DbSet<UserRequest> UserRequests { get; set; } = null!;
    }
}
