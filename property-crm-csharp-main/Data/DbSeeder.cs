using Microsoft.EntityFrameworkCore;
using PropertyCrmLab.Models;

namespace PropertyCrmLab.Data;

/// <summary>
/// Начальные (демо) данные. Добавляются только в пустую базу при первом запуске,
/// чтобы API сразу отвечал непустыми списками, а коллекцию Postman можно было
/// прогонять без ручной подготовки. Первый объект — из исходной консольной программы.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Properties.AnyAsync())
        {
            return;
        }

        var properties = new List<Property>
        {
            new()
            {
                Address = "ул. Ленина, д. 10, оф. 402",
                Area = 75.5m,
                RentPrice = 45000m
            },
            new()
            {
                Address = "г. Москва, ул. Тверская, д. 15, кв. 32",
                Area = 48.0m,
                RentPrice = 60000m
            },
            new()
            {
                Address = "г. Казань, ул. Баумана, д. 7, офис 3",
                Area = 120.0m,
                RentPrice = 95000m
            }
        };

        db.Properties.AddRange(properties);
        await db.SaveChangesAsync(); // нужны сгенерированные Id для арендаторов

        db.Tenants.AddRange(
            new Tenant
            {
                FullName = "Иванов Иван Иванович",
                Phone = "+7 (925) 123-45-67",
                PropertyId = properties[0].Id
            },
            new Tenant
            {
                FullName = "Петрова Анна Сергеевна",
                Phone = "+7 (916) 987-65-43",
                PropertyId = properties[1].Id
            });

        await db.SaveChangesAsync();
    }
}
