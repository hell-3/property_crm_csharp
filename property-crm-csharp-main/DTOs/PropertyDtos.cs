using System.ComponentModel.DataAnnotations;
using PropertyCrmLab.Models;

namespace PropertyCrmLab.DTOs;

// ============================================================================
//  Схемы (DTO) объекта недвижимости.
//  Входящие схемы описывают тело запросов и валидируются атрибутами
//  ([ApiController] автоматически возвращает 400 при ошибках валидации).
//  Исходящая схема отделяет API-контракт от EF-моделей.
// ============================================================================

/// <summary>Схема создания объекта недвижимости (POST /api/properties).</summary>
public class PropertyCreateDto
{
    [Required(ErrorMessage = "Адрес обязателен")]
    [MaxLength(200, ErrorMessage = "Адрес не должен превышать 200 символов")]
    public string Address { get; set; } = string.Empty;

    [Range(0.01, 100000, ErrorMessage = "Площадь должна быть больше 0 м²")]
    public decimal Area { get; set; }

    [Range(0.01, 100000000, ErrorMessage = "Цена аренды должна быть больше 0")]
    public decimal RentPrice { get; set; }
}

/// <summary>
/// Схема полного обновления объекта (PUT /api/properties/{id}).
/// Поля совпадают со схемой создания, поэтому наследуемся от неё.
/// </summary>
public class PropertyUpdateDto : PropertyCreateDto
{
}

/// <summary>Схема ответа с данными объекта недвижимости.</summary>
public class PropertyResponseDto
{
    public int Id { get; set; }

    public string Address { get; set; } = string.Empty;

    public decimal Area { get; set; }

    public decimal RentPrice { get; set; }

    /// <summary>Цена за 1 м²: RentPrice / Area (вычисляемое поле).</summary>
    public decimal PricePerSqm { get; set; }

    public int TenantsCount { get; set; }

    public List<TenantResponseDto> Tenants { get; set; } = new();

    /// <summary>Преобразование EF-модели в схему ответа.</summary>
    public static PropertyResponseDto FromProperty(Property property)
    {
        return new PropertyResponseDto
        {
            Id = property.Id,
            Address = property.Address,
            Area = property.Area,
            RentPrice = property.RentPrice,
            PricePerSqm = property.Area > 0
                ? Math.Round(property.RentPrice / property.Area, 2)
                : 0m,
            TenantsCount = property.Tenants.Count,
            Tenants = property.Tenants
                .Select(t => TenantResponseDto.FromTenant(t, property.Address))
                .ToList()
        };
    }
}

/// <summary>Сводная статистика по объектам недвижимости (GET /api/properties/stats).</summary>
public class PropertyStatsDto
{
    public int TotalProperties { get; set; }

    /// <summary>Объекты, у которых есть хотя бы один арендатор.</summary>
    public int OccupiedProperties { get; set; }

    /// <summary>Объекты без арендаторов.</summary>
    public int FreeProperties { get; set; }

    public int TotalTenants { get; set; }

    public decimal TotalArea { get; set; }

    public decimal AverageRentPrice { get; set; }

    /// <summary>Средняя цена за 1 м² по всем объектам.</summary>
    public decimal AveragePricePerSqm { get; set; }
}
