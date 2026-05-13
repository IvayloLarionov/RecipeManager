using Microsoft.EntityFrameworkCore;
using RecipeManager.Data;

var builder = WebApplication.CreateBuilder(args);

// Добавяне на Razor Pages
builder.Services.AddRazorPages();

// Конфигурация на базата данни - SQLite за лесно стартиране
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=recipes.db"));

var app = builder.Build();

// Автоматично прилагане на миграции и seed данни при стартиране
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
