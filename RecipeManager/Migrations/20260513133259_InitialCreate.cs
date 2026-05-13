using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RecipeManager.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Recipes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Ingredients = table.Column<string>(type: "TEXT", nullable: false),
                    Instructions = table.Column<string>(type: "TEXT", nullable: false),
                    PreparationTime = table.Column<int>(type: "INTEGER", nullable: false),
                    Servings = table.Column<int>(type: "INTEGER", nullable: false),
                    Difficulty = table.Column<string>(type: "TEXT", nullable: false),
                    ImagePath = table.Column<string>(type: "TEXT", nullable: false),
                    AuthorName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IsFavorite = table.Column<bool>(type: "INTEGER", nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recipes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recipes_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Рецепти за закуска и сутрешни ястия", "Закуска" },
                    { 2, "Основни ястия за обяд", "Обяд" },
                    { 3, "Ястия подходящи за вечеря", "Вечеря" },
                    { 4, "Сладкиши, торти и сладки изкушения", "Десерт" },
                    { 5, "Smoothies, сокове и коктейли", "Напитки" },
                    { 6, "Пресни и питателни салати", "Салати" },
                    { 7, "Малки хапки и предястия", "Предястия" },
                    { 8, "Здравословни и диетични рецепти", "Здравословни" }
                });

            migrationBuilder.InsertData(
                table: "Recipes",
                columns: new[] { "Id", "AuthorName", "CategoryId", "CreatedAt", "Description", "Difficulty", "ImagePath", "Ingredients", "Instructions", "IsFavorite", "PreparationTime", "Servings", "Title" },
                values: new object[,]
                {
                    { 1, "Мария Иванова", 4, new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Класическа влажна шоколадова торта с ганаш", "Средна", "/uploads/default.jpg", "200г брашно\n150г захар\n100г какао\n3 яйца\n200мл мляко\n100г масло", "1. Разбийте яйцата със захарта.\n2. Добавете масло и мляко.\n3. Смесете сухите съставки.\n4. Печете на 180°C за 35 минути.", false, 60, 8, "Шоколадова торта" },
                    { 2, "Георги Петров", 6, new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Свежа средиземноморска салата с фета", "Лесна", "/uploads/default.jpg", "2 домата\n1 краставица\n1 червена чушка\n100г фета\nMaslini\nОлио и лимон", "1. Нарежете зеленчуците.\n2. Добавете фета и маслини.\n3. Полейте с олио и лимонов сок.\n4. Поръсете с риган.", false, 15, 2, "Гръцка салата" },
                    { 3, "Елена Стоянова", 2, new DateTime(2024, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Домашна пилешка супа с зеленчуци", "Лесна", "/uploads/default.jpg", "500г пилешко\n2 моркова\n2 стебла целина\n1 лук\nМагданоз\nСол и пипер", "1. Сварете пилешкото.\n2. Добавете зеленчуците.\n3. Варете 30 минути.\n4. Добавете подправки.", false, 90, 4, "Пилешка супа" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_CategoryId",
                table: "Recipes",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Recipes");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
