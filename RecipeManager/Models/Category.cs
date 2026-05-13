using System.ComponentModel.DataAnnotations;

namespace RecipeManager.Models
{
    /// <summary>
    /// Модел за категория на рецепти
    /// </summary>
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Името на категорията е задължително.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Името трябва да е между 2 и 50 символа.")]
        [Display(Name = "Категория")]
        public string Name { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Описанието не може да е по-дълго от 200 символа.")]
        [Display(Name = "Описание")]
        public string Description { get; set; } = string.Empty;

        // Навигационно свойство - всички рецепти в тази категория
        public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
    }
}
