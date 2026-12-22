using PropertyCrmLab.Models;

namespace PropertyCrmLab.Repositories;

/// <summary>
/// Репозиторий объектов недвижимости: только доступ к данным, без бизнес-логики.
/// </summary>
public interface IPropertyRepository
{
    /// <summary>
    /// Страница объектов с фильтрами: подстрока адреса, диапазон цены и минимальной площади.
    /// Возвращает элементы страницы и общее число объектов без учёта пагинации.
    /// </summary>
    Task<(List<Property> Items, int TotalCount)> GetAllAsync(
        string? search,
        decimal? minRentPrice,
        decimal? maxRentPrice,
        decimal? minArea,
        int page,
        int pageSize);

    /// <summary>Все объекты без пагинации (для расчёта статистики).</summary>
    Task<List<Property>> GetAllUnpagedAsync();

    /// <summary>Объект с арендаторами для чтения (не отслеживается EF).</summary>
    Task<Property?> GetByIdAsync(int id);

    /// <summary>
    /// Отслеживаемый объект для обновления: сервис меняет поля и вызывает UpdateAsync.
    /// Арендаторы намеренно не загружаются, чтобы EF не пытался их пересоздавать.
    /// </summary>
    Task<Property?> GetByIdTrackedAsync(int id);

    Task<bool> ExistsAsync(int id);

    Task<Property> AddAsync(Property property);

    Task UpdateAsync(Property property);

    Task DeleteAsync(int id);
}
