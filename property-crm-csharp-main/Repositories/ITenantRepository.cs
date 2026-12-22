using PropertyCrmLab.Models;

namespace PropertyCrmLab.Repositories;

/// <summary>
/// Репозиторий арендаторов: только доступ к данным, без бизнес-логики.
/// </summary>
public interface ITenantRepository
{
    /// <summary>Все арендаторы; если задан propertyId — только арендаторы этого объекта.</summary>
    Task<List<Tenant>> GetAllAsync(int? propertyId);

    /// <summary>Арендатор со своим объектом для чтения (не отслеживается EF).</summary>
    Task<Tenant?> GetByIdAsync(int id);

    /// <summary>Отслеживаемый арендатор для обновления (объект не загружается).</summary>
    Task<Tenant?> GetByIdTrackedAsync(int id);

    Task<Tenant> AddAsync(Tenant tenant);

    Task UpdateAsync(Tenant tenant);

    Task DeleteAsync(int id);
}
