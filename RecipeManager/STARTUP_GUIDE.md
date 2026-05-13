# 🚀 Ръководство за стартиране на Recipe Manager

## Преглед

Този документ съдържа пълни инструкции за инсталация, конфигурация и стартиране на Recipe Manager приложението.

## Системни изисквания

- **Operating System:** Windows 10/11, macOS, или Linux
- **.NET:** SDK 10.0 или по-висока версия
- **IDE:** Visual Studio 2022+, Visual Studio Code, или другото
- **Database:** SQLite (включена в Entity Framework Core)
- **Браузър:** Chrome, Firefox, Edge, Safari (последни версии)

## Инсталация - Стъпка по стъпка

### Стъпка 1: Клониране или намаляване на проекта

#### Вариант A: Чрез Git (ако проектът е в Git repository)
```bash
git clone https://github.com/yourusername/RecipeManager.git
cd RecipeManager
```

#### Вариант B: Ако имате ZIP файл
1. Разпакетирайте ZIP файла
2. Отворете команден ред в папката

### Стъпка 2: Навигирайте до папката на проекта

```bash
cd RecipeManager
```

### Стъпка 3: Възстановяване на NuGet пакетите

```bash
dotnet restore
```

**Какво се случва:** Тази команда изтегля всички необходими библиотеки, дефинирани в `.csproj` файла.

### Стъпка 4: Инициализиране на база данни

#### Ако вече имате миграция:
```bash
dotnet ef database update
```

#### Ако нямате миграция:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

**Какво се случва:** 
- Създава се SQLite база данни (`recipes.db`)
- Таблици: `Categories` и `Recipes`
- Seed данни се вмъкват (8 категории + 3 примерни рецепти)

### Стъпка 5: Стартиране на приложението

```bash
dotnet run
```

**Резултат:**
```
info: Microsoft.Hosting.Lifetime[14]
	  Now listening on: https://localhost:5001
	  Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
	  Application started. Press Ctrl+C to exit.
```

### Стъпка 6: Отворете приложението в браузър

Отворете един от следните URL адреси в вашия браузър:

- **HTTPS:** `https://localhost:5001`
- **HTTP:** `http://localhost:5000`

## Алтернативни методи на стартиране

### Чрез Visual Studio

1. **Отворете проекта:** File → Open → Projet/Solution → Изберете `RecipeManager.sln`
2. **Изчакайте:** Visual Studio да зареди всички файлове
3. **Стартирайте:** Натиснете `F5` или нажмите "IIS Express" бутона

### Чрез Visual Studio Code

1. **Отворете папката:** `code .`
2. **Отворете терминал:** Ctrl + `
3. **Напишете:** `dotnet run`
4. **Отворете:** `localhost:5000` в браузър

### Чрез Docker (ако имате Dockerfile)

```bash
docker build -t recipe-manager .
docker run -p 5000:5000 recipe-manager
```

## Структура на файловете

```
RecipeManager/
│
├── 📁 Models/
│   ├── Recipe.cs           # Модел на рецепта със валидации
│   └── Category.cs         # Модел на категория
│
├── 📁 Data/
│   ├── ApplicationDbContext.cs  # EF Core контекст
│   └── Migrations/              # EF Core миграции
│
├── 📁 Pages/
│   ├── Index.cshtml        # Начална страница
│   ├── NotFound.cshtml     # 404 страница
│   ├── 📁 Recipes/
│   │   ├── Index.cshtml    # Список с всички рецепти
│   │   ├── Create.cshtml   # Добавяне нова рецепта
│   │   ├── Details.cshtml  # Детайли на рецепта
│   │   ├── Edit.cshtml     # Редактиране на рецепта
│   │   └── Delete.cshtml   # Изтриване на рецепта
│   ├── 📁 Categories/
│   │   └── Index.cshtml    # Категории
│   └── 📁 Shared/
│       └── _Layout.cshtml  # Общ layout за всички страници
│
├── 📁 wwwroot/
│   ├── 📁 css/
│   │   └── site.css        # CSS стилове
│   ├── 📁 js/
│   │   └── site.js         # JavaScript
│   └── 📁 uploads/
│       └── default.jpg     # Default снимка за рецепти
│
├── Program.cs             # Главна точка на входа
├── appsettings.json       # Конфигурация (default)
├── appsettings.Development.json  # Конфигурация (development)
├── README.md              # Основна документация
└── RecipeManager.csproj   # Проект конфигурация
```

## Конфигурация

### Database Connection String

**Файл:** `appsettings.json`

```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Data Source=recipes.db"
  }
}
```

За промяна на локация на БД, измените `Data Source` пътя.

### Development Settings

**Файл:** `appsettings.Development.json`

```json
{
  "Logging": {
	"LogLevel": {
	  "Default": "Debug",
	  "Microsoft": "Warning"
	}
  }
}
```

## Проверка на инсталацията

Когато приложението е стартирано, проверете следните елементи:

### ✅ Начална страница

```
URL: http://localhost:5000
Очаквано: 
- Заглавие "🍳 Добре дошли в Recipe Manager"
- Статистика (брой рецепти, категории)
- 3-те най-нови рецепти
- Навигационни бутони
```

### ✅ Страница с всички рецепти

```
URL: http://localhost:5000/Recipes
Очаквано:
- Список с 3 seed рецепти
- Картички с информация
- Функции за търсене, филтриране, сортиране
- Пагинация
```

### ✅ Добавяне на рецепта

```
URL: http://localhost:5000/Recipes/Create
Очаквано:
- Форма с всички полета
- Възможност за качване на снимка
- Валидация при попълнение
```

### ✅ Детайли на рецепта

```
URL: http://localhost:5000/Recipes/Details/1
Очаквано:
- Пълна информация за рецепта
- Снимка
- Съставки и инструкции
- Бутони за редактиране/изтриване
```

### ✅ Категории

```
URL: http://localhost:5000/Categories
Очаквано:
- Всички 8 категории
- Брой рецепти в всяка
- Кликване за филтриране
```

## Отстраняване на проблеми

### Проблем: "Cannot find path" при стартиране

**Причина:** Папката `uploads` не съществува

**Решение:**
```bash
mkdir wwwroot/uploads
# Или чрез PowerShell:
New-Item -ItemType Directory -Path "wwwroot/uploads" -Force
```

### Проблем: "The database provider has not been configured"

**Причина:** Миграциите не са приложени

**Решение:**
```bash
dotnet ef database update
```

### Проблем: Port 5000 или 5001 е вече зает

**Решение - Вариант 1:** Намерете и спрете приложението, което използва порта

**Решение - Вариант 2:** Променете порта

Редактирайте `launchSettings.json`:
```json
"applicationUrl": "https://localhost:5002;http://localhost:5003"
```

### Проблем: Не вижда се база данни

**Причина:** SQLite БД файла не е създадена

**Решение:**
```bash
# Изтрийте старата БД (ако съществува)
rm recipes.db

# Направете миграция отново
dotnet ef database update
```

### Проблем: Снимки не се зареждат

**Причина:** Снимките са в погрешната папка

**Решение:**
1. Проверете че папката `wwwroot/uploads/` съществува
2. Проверете че пътят е начало с `/uploads/` в БД
3. Пребутонирайте приложението

### Проблем: При качване на снимка - "Failed to save file"

**Причина:** Недостатъчни права на достъп

**Решение:**
```bash
# На Linux/Mac, дайте права:
chmod 755 wwwroot/uploads/
```

## Развитие и тестване

### Стартиране в Debug режим

```bash
dotnet run
```

или в Visual Studio: `F5`

### Вижте Entity Framework логове

Добавете в `Program.cs`:
```csharp
builder.Services.AddLogging(config =>
	config.AddConsole()
		.SetMinimumLevel(LogLevel.Information));
```

### Тестване на валидиране

1. Отворете Create страница
2. Напишете невалидни данни (например: като назву на рецепта, напишете "ab")
3. Очакваното: Съобщение за грешка

### Профилиране на приложението

```bash
dotnet run --configuration Release
```

## Deployment

### Публикуване за Production

```bash
dotnet publish -c Release -o ./publish
```

### Хостване на Azure

1. Создайте Azure Web App
2. Свържете Git repository
3. Azure ще автоматично build и deploy

### Хостване на IIS

```bash
# Публикувайте
dotnet publish -c Release

# Копирайте папката publish/ в IIS приложения директория
# Конфигурирайте IIS приложение
```

## Команди за управление на базата данни

### Преглед на миграции

```bash
dotnet ef migrations list
```

### Отмяна на последна миграция

```bash
dotnet ef migrations remove
```

### Изтриване на БД и преинициализация

```bash
dotnet ef database drop
dotnet ef database update
```

### Видяне на SQL команди

```bash
dotnet ef database update --verbose
```

## Полезни команди

### Cleaning и Rebuild

```bash
# Изчистване
dotnet clean

# Rebuild
dotnet build

# Clean + Build + Restore
dotnet build --no-restore
```

### Работа с пакети

```bash
# Добавяне на пакет
dotnet add package <package-name>

# Премахване на пакет
dotnet remove package <package-name>

# Списък с всички пакети
dotnet list package
```

### Документиране на кода

```bash
# Генериране на XML документация
dotnet build /p:GenerateDocumentationFile=true
```

## Следващи стъпки

След успешно стартиране:

1. ✅ **Разгледайте** началната страница
2. ✅ **Добавете** нова рецепта
3. ✅ **Тествайте** търсене и филтриране
4. ✅ **Редактирайте** съществуваща рецепта
5. ✅ **Проверете** валидиране на данни
6. ✅ **Качете** собствена снимка

## Ressources

- **Microsoft Docs:** https://learn.microsoft.com/aspnet/core/
- **Entity Framework Core:** https://learn.microsoft.com/ef/core/
- **Bootstrap Documentation:** https://getbootstrap.com/docs/
- **Razor Pages Guide:** https://learn.microsoft.com/aspnet/core/razor-pages/

## Поддръжка и Помощ

Ако има проблеми:

1. Проверете грешките в Output прозореца
2. Прочетете README.md файла
3. Проверете appsettings.json конфигурацията
4. Попробвайте `dotnet clean` + `dotnet build`

## Версия

- **Recipe Manager Version:** 1.0
- **Date:** 2026
- **.NET Version:** 10.0
- **ASP.NET Core:** Latest

---

**Успешно стартиране! Наслаждавайте се на Recipe Manager! 🍽️👨‍🍳**
