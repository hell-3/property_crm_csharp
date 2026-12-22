using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PropertyCrmLab.Data;

/// <summary>
/// Фабрика контекста для design-time команд EF Core, например:
///   dotnet ef migrations add НазваниеМиграции
/// По умолчанию работает с PostgreSQL — так было в исходной лабораторной работе.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Database=property_crm_lab;Username=postgres;Password=12345");
        return new AppDbContext(optionsBuilder.Options);
    }
}
