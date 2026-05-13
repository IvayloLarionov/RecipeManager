using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecipeManager.Models
{
    /// <summary>
    /// Модел за рецепта - съдържа всички данни за една готварска рецепта
    /// </summary>
    public class Recipe
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Името на рецептата е задължително.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Името трябва да е между 3 и 100 символа.")]
        [Display(Name = "Заглавие")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Описанието е задължително.")]
        [StringLength(500, ErrorMessage = "Описанието не може да е по-дълго от 500 символа.")]
        [Display(Name = "Кратко описание")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Съставките са задължителни.")]
        [Display(Name = "Съставки")]
        public string Ingredients { get; set; } = string.Empty;

        [Required(ErrorMessage = "Инструкциите за приготвяне са задължителни.")]
        [Display(Name = "Начин на приготвяне")]
        public string Instructions { get; set; } = string.Empty;

        [Required(ErrorMessage = "Времето за приготвяне е задължително.")]
        [Range(1, 1440, ErrorMessage = "Времето трябва да е между 1 и 1440 минути.")]
        [Display(Name = "Време за приготвяне (мин)")]
        public int PreparationTime { get; set; }

        [Required(ErrorMessage = "Броят порции е задължителен.")]
        [Range(1, 100, ErrorMessage = "Броят порции трябва да е между 1 и 100.")]
        [Display(Name = "Брой порции")]
        public int Servings { get; set; }

        [Required(ErrorMessage = "Нивото на трудност е задължително.")]
        [Display(Name = "Ниво на трудност")]
        public string Difficulty { get; set; } = string.Empty;

        [Display(Name = "Снимка")]
        public string ImagePath { get; set; } = "/uploads/default.jpg";

        [Required(ErrorMessage = "Името на автора е задължително.")]
        [StringLength(100, ErrorMessage = "Името на автора не може да е по-дълго от 100 символа.")]
        [Display(Name = "Автор")]
        public string AuthorName { get; set; } = string.Empty;

        [Display(Name = "Дата на добавяне")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Дали рецептата е маркирана като любима
        [Display(Name = "Любима")]
        public bool IsFavorite { get; set; } = false;

        [Required(ErrorMessage = "Моля, изберете категория.")]
        [Display(Name = "Категория")]
        public int CategoryId { get; set; }

        // Навигационно свойство към категорията
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }
    }
}