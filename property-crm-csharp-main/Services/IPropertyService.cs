using PropertyCrmLab.DTOs;

namespace PropertyCrmLab.Services;

/// <summary>
/// Бизнес-логика объектов недвижимости.
/// Ошибки: NotFoundException — объект отсутствует;
/// BusinessRuleException — операция запрещена правилом предметной области.
/// </summary>
public interface IPropertyService
{
    /// <summary>Страница объектов с фильтрацией (поиск по адресу, диапазон цены и площади).</summary>
    Task<PagedResultDto<PropertyResponseDto>> GetAllAsync(
        string? search,
        decimal? minRentPrice,
        decimal? maxRentPrice,
        decimal? minArea,
        int page,
        int pageSize);

    Task<PropertyResponseDto> GetByIdAsync(int id);

    /// <summary>Сводная статистика по всем объектам.</summary>
    Task<PropertyStatsDto> GetStatsAsync();

    Task<PropertyResponseDto> CreateAsync(PropertyCreateDto dto);

    Task<PropertyResponseDto> UpdateAsync(int id, PropertyUpdateDto dto);

    /// <summary>
    /// Удаление объекта. Бизнес-правило: объект с арендаторами удалять нельзя —
    /// сначала нужно удалить (или переселить) его арендаторов.
    /// </summary>
    Task DeleteAsync(int id);
}
