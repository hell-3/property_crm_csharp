using PropertyCrmLab.DTOs;

namespace PropertyCrmLab.Services;

/// <summary>
/// Бизнес-логика арендаторов.
/// Ошибки: NotFoundException — арендатор или родительский объект отсутствует;
/// BusinessRuleException — арендатора нельзя создать/переселить в несуществующий объект.
/// </summary>
public interface ITenantService
{
    /// <summary>Список арендаторов; propertyId ограничивает выборку одним объектом.</summary>
    Task<List<TenantResponseDto>> GetAllAsync(int? propertyId);

    Task<TenantResponseDto> GetByIdAsync(int id);

    /// <summary>Арендаторы конкретного объекта (404, если объект не существует).</summary>
    Task<List<TenantResponseDto>> GetByPropertyIdAsync(int propertyId);

    /// <summary>Создание арендатора (объект указан в теле запроса).</summary>
    Task<TenantResponseDto> CreateAsync(TenantCreateWithPropertyDto dto);

    /// <summary>Создание арендатора для объекта из адреса URL.</summary>
    Task<TenantResponseDto> CreateForPropertyAsync(int propertyId, TenantCreateDto dto);

    Task<TenantResponseDto> UpdateAsync(int id, TenantUpdateDto dto);

    Task DeleteAsync(int id);
}
