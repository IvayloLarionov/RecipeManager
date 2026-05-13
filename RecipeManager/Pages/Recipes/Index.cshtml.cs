using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Data;
using RecipeManager.Models;

namespace RecipeManager.Pages.Recipes
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Recipe> Recipes { get; set; } = new();
        public List<Category> Categories { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string SearchQuery { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public int? CategoryFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? DifficultyFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? MaxPreparationTime { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SortBy { get; set; } = "newest";

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 6;
        public int TotalPages { get; set; }
        public int TotalRecipes { get; set; }

        public async Task OnGetAsync()
        {
            // Load categories
            Categories = await _context.Categories.ToListAsync();

            // Start with all recipes including category
            var query = _context.Recipes.Include(r => r.Category).AsQueryable();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                var searchLower = SearchQuery.ToLower();
                query = query.Where(r =>
                    r.Title.ToLower().Contains(searchLower) ||
                    r.Description.ToLower().Contains(searchLower) ||
                    r.Ingredients.ToLower().Contains(searchLower) ||
                    r.AuthorName.ToLower().Contains(searchLower));
            }

            // Apply category filter
            if (CategoryFilter.HasValue && CategoryFilter > 0)
            {
                query = query.Where(r => r.CategoryId == CategoryFilter);
            }

            // Apply difficulty filter
            if (!string.IsNullOrWhiteSpace(DifficultyFilter))
            {
                query = query.Where(r => r.Difficulty == DifficultyFilter);
            }

            // Apply preparation time filter
            if (MaxPreparationTime.HasValue && MaxPreparationTime > 0)
            {
                query = query.Where(r => r.PreparationTime <= MaxPreparationTime);
            }

            // Get total count for pagination
            TotalRecipes = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(TotalRecipes / (double)PageSize);

            // Apply sorting
            query = SortBy switch
            {
                "oldest" => query.OrderBy(r => r.CreatedAt),
                "alphabetical" => query.OrderBy(r => r.Title),
                "time" => query.OrderBy(r => r.PreparationTime),
                "difficulty" => query.OrderBy(r => r.Difficulty),
                _ => query.OrderByDescending(r => r.CreatedAt)
            };

            // Apply pagination
            Recipes = await query
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }
    }
}
