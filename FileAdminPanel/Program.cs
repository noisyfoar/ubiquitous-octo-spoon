using Microsoft.AspNetCore.Authentication.Cookies;
using FileAdminPanel.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Добавление сервисов
builder.Services.AddControllersWithViews();

// Регистрация DbContext с SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=fileadmin.db"));

// Настройка аутентификации через Cookies (без Identity, простая кастомная)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Создание таблицы БД при старте (для простоты)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
    
    // Создаем админа по умолчанию если нет пользователей
    if (!db.Users.Any())
    {
        db.Users.Add(new FileAdminPanel.Models.User
        {
            Username = "admin",
            Password = "admin123", // Без хэша, как требовалось
            Email = "admin@example.com",
            IsActive = true
        });
        db.SaveChanges();
    }
}

// Конфигурация HTTP пайплайна
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
