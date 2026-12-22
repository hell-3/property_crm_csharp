using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using PropertyCrmLab.Data;
using PropertyCrmLab.Repositories;
using PropertyCrmLab.Services;

// ============================================================================
//  Property CRM API — точка входа веб-приложения.
//
//  Структура слоёв (внедрение зависимостей настраивается ниже):
//
//      Controllers  (HTTP: маршруты, коды ответов)
//          |
//      Services     (бизнес-логика, проверка правил предметной области)
//          |
//      Repositories (доступ к данным, EF Core)
//          |
//      AppDbContext (EF Core: SQLite по умолчанию / PostgreSQL)
//
//  DTO (папка DTOs) — схемы запросов/ответов, отдельно от EF-моделей.
// ============================================================================

var builder = WebApplication.CreateBuilder(args);

// --- База данных -------------------------------------------------------------
// Провайдер выбирается настройкой Database:Provider (appsettings.json
// или переменная окружения Database__Provider):
//   "Sqlite"     — по умолчанию: файл property_crm.db рядом с проектом,
//                  устанавливать ничего не нужно;
//   "PostgreSQL" — существующая БД property_crm_lab, схема создаётся
//                  миграцией InitialPostgres (как в исходной работе).
var provider = builder.Configuration["Database:Provider"] ?? "Sqlite";
var usePostgreSql = string.Equals(provider, "PostgreSQL", StringComparison.OrdinalIgnoreCase);

if (usePostgreSql)
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSqlConnection")));
}
else
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
}

// --- Регистрация слоёв приложения в DI-контейнере -----------------------------
builder.Services.AddScoped<IPropertyRepository, PropertyRepository>();
builder.Services.AddScoped<ITenantRepository, TenantRepository>();
builder.Services.AddScoped<IPropertyService, PropertyService>();
builder.Services.AddScoped<ITenantService, TenantService>();

builder.Services.AddControllers();

// Встроенный генератор OpenAPI-схемы: GET /openapi/v1.json
builder.Services.AddOpenApi();

// CORS: разрешаем запросы из браузера/Postman с любого источника.
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// --- Глобальная обработка ошибок бизнес-слоя ---------------------------------
// Сервисы бросают NotFoundException (нет сущности) и BusinessRuleException
// (нарушено правило предметной области) — здесь они превращаются в JSON-ответ.
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        var (statusCode, title) = exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Объект не найден"),
            BusinessRuleException => (StatusCodes.Status409Conflict, "Нарушение бизнес-правила"),
            _ => (StatusCodes.Status500InternalServerError, "Внутренняя ошибка сервера")
        };

        if (statusCode == StatusCodes.Status500InternalServerError && exception is not null)
        {
            app.Logger.LogError(exception, "Необработанная ошибка при обработке запроса {Path}", context.Request.Path);
        }

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(new
        {
            status = statusCode,
            title,
            detail = exception?.Message ?? "Произошла непредвиденная ошибка."
        });
    });
});

app.UseCors();

// --- Инициализация базы данных -----------------------------------------------
// PostgreSQL: применяем миграции. SQLite: создаём схему по модели EF.
// Затем добавляем демонстрационные данные, если БД пустая (см. DbSeeder).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (usePostgreSql)
    {
        await db.Database.MigrateAsync();
    }
    else
    {
        await db.Database.EnsureCreatedAsync();
    }

    await DbSeeder.SeedAsync(db);
}

// --- Маршруты ------------------------------------------------------------------

// OpenAPI-схема сервиса (можно импортировать в Postman: Import -> URL).
app.MapOpenApi();

// Корень: краткая информация об API и список эндпоинтов.
app.MapGet("/", () => Results.Ok(new
{
    name = "Property CRM API",
    description = "API управления объектами недвижимости и арендаторами",
    version = "1.0.0",
    documentation = "/openapi/v1.json",
    health = "/health",
    endpoints = new[]
    {
        "GET    /api/properties",
        "GET    /api/properties/stats",
        "GET    /api/properties/{id}",
        "POST   /api/properties",
        "PUT    /api/properties/{id}",
        "DELETE /api/properties/{id}",
        "GET    /api/properties/{id}/tenants",
        "POST   /api/properties/{id}/tenants",
        "GET    /api/tenants?propertyId={id}",
        "GET    /api/tenants/{id}",
        "POST   /api/tenants",
        "PUT    /api/tenants/{id}",
        "DELETE /api/tenants/{id}"
    }
}));

// Проверка доступности сервиса и базы данных.
app.MapGet("/health", async (AppDbContext db, CancellationToken cancellationToken) =>
{
    var canConnect = await db.Database.CanConnectAsync(cancellationToken);
    return canConnect
        ? Results.Ok(new { status = "Healthy" })
        : Results.Problem("База данных недоступна", statusCode: StatusCodes.Status503ServiceUnavailable);
});

app.MapControllers();

app.Run();
