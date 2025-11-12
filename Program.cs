using Microsoft.EntityFrameworkCore;
using SmartNutrition.Data;
using SmartNutrition.Services;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpClient("NutritionApi")
    .SetHandlerLifetime(TimeSpan.FromMinutes(5));

builder.Services.AddScoped<IMockAiService, MockAiService>();
builder.Services.AddScoped<INutritionApiService, NutritionApiService>();
builder.Services.AddScoped<IRecipeGeneratorService, RecipeGeneratorService>();

builder.Services.AddLogging();

var app = builder.Build();

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
