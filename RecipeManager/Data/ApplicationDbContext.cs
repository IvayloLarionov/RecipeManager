using Microsoft.EntityFrameworkCore;
using RecipeManager.Models;
using System.Reflection.Emit;

namespace RecipeManager.Data
{
    /// <summary>
    /// Контекст на базата данни - управлява връзката с SQL базата данни
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Таблици в базата данни
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed данни за категории - начални категории при първо стартиране
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Закуска", Description = "Рецепти за закуска и сутрешни ястия" },
                new Category { Id = 2, Name = "Обяд", Description = "Основни ястия за обяд" },
                new Category { Id = 3, Name = "Вечеря", Description = "Ястия подходящи за вечеря" },
                new Category { Id = 4, Name = "Десерт", Description = "Сладкиши, торти и сладки изкушения" },
                new Category { Id = 5, Name = "Напитки", Description = "Smoothies, сокове и коктейли" },
                new Category { Id = 6, Name = "Салати", Description = "Пресни и питателни салати" },
                new Category { Id = 7, Name = "Предястия", Description = "Малки хапки и предястия" },
                new Category { Id = 8, Name = "Здравословни", Description = "Здравословни и диетични рецепти" }
            );

            // Seed данни за примерни рецепти
            modelBuilder.Entity<Recipe>().HasData(
                new Recipe
                {
                    Id = 1,
                    Title = "Шоколадова торта",
                    Description = "Класическа влажна шоколадова торта с ганаш",
                    Ingredients = "200г брашно\n150г захар\n100г какао\n3 яйца\n200мл мляко\n100г масло",
                    Instructions = "1. Разбийте яйцата със захарта.\n2. Добавете масло и мляко.\n3. Смесете сухите съставки.\n4. Печете на 180°C за 35 минути.",
                    PreparationTime = 60,
                    Servings = 8,
                    Difficulty = "Средна",
                    ImagePath = "/uploads/default.jpg",
                    AuthorName = "Мария Иванова",
                    CreatedAt = new DateTime(2024, 1, 15),
                    CategoryId = 4
                },
                new Recipe
                {
                    Id = 2,
                    Title = "Гръцка салата",
                    Description = "Свежа средиземноморска салата с фета",
                    Ingredients = "2 домата\n1 краставица\n1 червена чушка\n100г фета\nMaslini\nОлио и лимон",
                    Instructions = "1. Нарежете зеленчуците.\n2. Добавете фета и маслини.\n3. Полейте с олио и лимонов сок.\n4. Поръсете с риган.",
                    PreparationTime = 15,
                    Servings = 2,
                    Difficulty = "Лесна",
                    ImagePath = "/uploads/default.jpg",
                    AuthorName = "Георги Петров",
                    CreatedAt = new DateTime(2024, 2, 10),
                    CategoryId = 6
                },
                new Recipe
                {
                    Id = 3,
                    Title = "Пилешка супа",
                    Description = "Домашна пилешка супа с зеленчуци",
                    Ingredients = "500г пилешко\n2 моркова\n2 стебла целина\n1 лук\nМагданоз\nСол и пипер",
                    Instructions = "1. Сварете пилешкото.\n2. Добавете зеленчуците.\n3. Варете 30 минути.\n4. Добавете подправки.",
                    PreparationTime = 90,
                    Servings = 4,
                    Difficulty = "Лесна",
                    ImagePath = "/uploads/default.jpg",
                    AuthorName = "Елена Стоянова",
                    CreatedAt = new DateTime(2024, 3, 5),
                    CategoryId = 2
                }
            );
        }
    }
}