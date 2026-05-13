using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Data;
using RecipeManager.Models;

namespace RecipeManager.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Recipe> LatestRecipes { get; set; } = new();
        public int TotalRecipes { get; set; }
        public int TotalCategories { get; set; }

        public async Task OnGetAsync()
        {
            // Get latest 3 recipes
            LatestRecipes = await _context.Recipes
                .Include(r => r.Category)
                .OrderByDescending(r => r.CreatedAt)
                .Take(3)
                .ToListAsync();

            // Get counts
            TotalRecipes = await _context.Recipes.CountAsync();
            TotalCategories = await _context.Categories.CountAsync();
        }
    }
}
