using Microsoft.EntityFrameworkCore;
using PropertyCrmLab.Models;

namespace PropertyCrmLab.Data;

/// <summary>
/// Контекст базы данных EF Core.
/// Провайдер (SQLite или PostgreSQL) и строка подключения передаются через
/// DbContextOptions при регистрации в DI (см. Program.cs); выбор — в appsettings.json.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Property> Properties => Set<Property>();

    public DbSet<Tenant> Tenants => Set<Tenant>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Запасной вариант для design-time инструментов EF Core (dotnet ef ...),
        // когда контекст создаётся без опций DI. Для работающего приложения
        // IsConfigured == true, и этот блок не выполняется.
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Database=property_crm_lab;Username=postgres;Password=12345");
        }
    }
}
