using Microsoft.EntityFrameworkCore;
using RESTfull.Infrastructure.Data;
using RESTfull.Infrastructure.Repository;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Регистрация DbContext с использованием SQLite (работает на macOS/Linux/Windows)
builder.Services.AddDbContext<Context>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Database")));

// Регистрация репозиториев для демографических данных
builder.Services.AddScoped<DistrictRepository>();
builder.Services.AddScoped<PopulationDataRepository>();
builder.Services.AddScoped<DemographicIndicatorRepository>();
builder.Services.AddScoped<AgeGroupDataRepository>();

builder.Services.AddControllers();

// Настройка Blazor Server
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Настройка Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Добавление CORS для фронтенда
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Инициализация базы данных с seed-данными
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<Context>();
        context.Database.EnsureCreated(); // Создает БД если её нет
        SeedData.Initialize(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

// Configure the HTTP request pipeline.

// Swagger (только для разработки, на /swagger)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "SPB Demographics API v1");
        options.RoutePrefix = "swagger"; // Swagger UI доступен только на /swagger
        options.DocumentTitle = "SPB Demographics API";
        options.DefaultModelsExpandDepth(2);
        options.DefaultModelExpandDepth(2);
    });
}

app.UseHttpsRedirection();

// Добавляем поддержку статических файлов (CSS, JS) - ПОСЛЕ HttpsRedirection
app.UseStaticFiles();  // Раздача файлов из wwwroot

app.UseCors("AllowAll");

app.UseRouting();

app.UseAuthorization();

app.MapControllers();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
