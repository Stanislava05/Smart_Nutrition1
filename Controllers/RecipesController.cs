using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartNutrition.Data;
using SmartNutrition.Models;
using SmartNutrition.Services;

namespace SmartNutrition.Controllers
{
    public class RecipesController : Controller
    {
        private readonly IRecipeGeneratorService _generator;
        private readonly AppDbContext _db;

        public RecipesController(IRecipeGeneratorService generator, AppDbContext db)
        {
            _generator = generator;
            _db = db;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(string ingredientsInput, int targetCalories = 500)
        {
            var ingredients = ingredientsInput?
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                ?? Array.Empty<string>();

            if (!ingredients.Any())
            {
                ModelState.AddModelError("", "Моля, въведете поне един продукт.");
                return View();
            }

            try
            {
                var recipe = await _generator.BuildRecipeAsync(ingredients, targetCalories);
                recipe.TotalNutrition = new NutritionInfo
                {
                    Calories = recipe.Ingredients.Sum(i => i.Calories),
                    Protein = recipe.Ingredients.Sum(i => i.Protein),
                    Carbs = recipe.Ingredients.Sum(i => i.Carbs),
                    Fat = recipe.Ingredients.Sum(i => i.Fat)
                };

                _db.Recipes.Add(recipe);
                await _db.SaveChangesAsync();

                return RedirectToAction(nameof(Details), new { id = recipe.Id });
            }
            catch (Exception ex)
            {
                var message = ex.InnerException?.Message ?? ex.Message;
                ModelState.AddModelError("", $"Възникна грешка при създаването на рецептата: {message}");
                return View();
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            var recipe = await _db.Recipes
                .Include(r => r.Ingredients)
                    .ThenInclude(i => i.Nutrition)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null) return NotFound();
            return View(recipe);
        }

        public async Task<IActionResult> History()
        {
            var list = await _db.Recipes
                .Include(r => r.Ingredients)
                    .ThenInclude(i => i.Nutrition)
                .OrderByDescending(r => r.CreatedAt)
                .Take(50)
                .ToListAsync();

            return View(list);
        }

    }
}

