using System.ComponentModel.DataAnnotations;
using PropertyCrmLab.Models;

namespace PropertyCrmLab.DTOs;

// ============================================================================
//  Схемы (DTO) арендатора.
// ============================================================================

/// <summary>
/// Схема создания арендатора внутри объекта:
/// POST /api/properties/{id}/tenants — Id объекта берётся из адреса URL.
/// </summary>
public class TenantCreateDto
{
    [Required(ErrorMessage = "ФИО арендатора обязательно")]
    [MaxLength(100, ErrorMessage = "ФИО не должно превышать 100 символов")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Телефон обязателен")]
    [StringLength(20, MinimumLength = 9, ErrorMessage = "Телефон должен быть от 9 до 20 символов")]
    [RegularExpression(@"^\+?[0-9\s\-()]+$", ErrorMessage = "Некорректный формат телефона, например +7 (925) 123-45-67")]
    public string Phone { get; set; } = string.Empty;
}

/// <summary>
/// Плоский вариант создания арендатора: POST /api/tenants —
/// объект недвижимости указывается в теле запроса.
/// </summary>
public class TenantCreateWithPropertyDto : TenantCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Некорректный ID объекта недвижимости")]
    public int PropertyId { get; set; }
}

/// <summary>
/// Схема обновления арендатора (PUT /api/tenants/{id}).
/// PropertyId можно изменить — так арендатор «переезжает» в другой объект.
/// </summary>
public class TenantUpdateDto : TenantCreateWithPropertyDto
{
}

/// <summary>Схема ответа с данными арендатора.</summary>
public class TenantResponseDto
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public int PropertyId { get; set; }

    /// <summary>Адрес объекта, в котором проживает арендатор (для удобства клиента).</summary>
    public string? PropertyAddress { get; set; }

    /// <summary>Преобразование EF-модели в схему ответа.</summary>
    public static TenantResponseDto FromTenant(Tenant tenant, string? propertyAddress = null)
    {
        return new TenantResponseDto
        {
            Id = tenant.Id,
            FullName = tenant.FullName,
            Phone = tenant.Phone,
            PropertyId = tenant.PropertyId,
            PropertyAddress = propertyAddress ?? tenant.Property?.Address
        };
    }
}
