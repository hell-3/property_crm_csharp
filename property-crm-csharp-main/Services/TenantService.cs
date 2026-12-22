using PropertyCrmLab.DTOs;
using PropertyCrmLab.Models;
using PropertyCrmLab.Repositories;

namespace PropertyCrmLab.Services;

/// <summary>
/// Бизнес-логика арендаторов. Главное правило предметной области:
/// арендатор не может существовать без объекта недвижимости — при создании
/// и при переселении (PUT) целевой объект должен существовать.
/// </summary>
public class TenantService : ITenantService
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IPropertyRepository _propertyRepository;

    public TenantService(ITenantRepository tenantRepository, IPropertyRepository propertyRepository)
    {
        _tenantRepository = tenantRepository;
        _propertyRepository = propertyRepository;
    }

    public async Task<List<TenantResponseDto>> GetAllAsync(int? propertyId)
    {
        var tenants = await _tenantRepository.GetAllAsync(propertyId);
        return tenants.Select(t => TenantResponseDto.FromTenant(t)).ToList();
    }

    public async Task<TenantResponseDto> GetByIdAsync(int id)
    {
        var tenant = await _tenantRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Арендатор с ID={id} не найден");

        return TenantResponseDto.FromTenant(tenant);
    }

    public async Task<List<TenantResponseDto>> GetByPropertyIdAsync(int propertyId)
    {
        await EnsurePropertyExistsForRouteAsync(propertyId);

        var tenants = await _tenantRepository.GetAllAsync(propertyId);
        return tenants.Select(t => TenantResponseDto.FromTenant(t)).ToList();
    }

    public async Task<TenantResponseDto> CreateAsync(TenantCreateWithPropertyDto dto)
    {
        if (!await _propertyRepository.ExistsAsync(dto.PropertyId))
        {
            throw new BusinessRuleException(
                $"Объект недвижимости с ID={dto.PropertyId} не найден — " +
                "арендатора можно создать только для существующего объекта");
        }

        return await CreateCoreAsync(dto.PropertyId, dto);
    }

    public async Task<TenantResponseDto> CreateForPropertyAsync(int propertyId, TenantCreateDto dto)
    {
        await EnsurePropertyExistsForRouteAsync(propertyId);

        return await CreateCoreAsync(propertyId, dto);
    }

    public async Task<TenantResponseDto> UpdateAsync(int id, TenantUpdateDto dto)
    {
        var tenant = await _tenantRepository.GetByIdTrackedAsync(id)
            ?? throw new NotFoundException($"Арендатор с ID={id} не найден");

        // Бизнес-правило: переселять арендатора можно только в существующий объект.
        if (dto.PropertyId != tenant.PropertyId
            && !await _propertyRepository.ExistsAsync(dto.PropertyId))
        {
            throw new BusinessRuleException(
                $"Объект недвижимости с ID={dto.PropertyId} не найден — " +
                "нельзя переселить арендатора в несуществующий объект");
        }

        tenant.FullName = dto.FullName.Trim();
        tenant.Phone = dto.Phone.Trim();
        tenant.PropertyId = dto.PropertyId;

        await _tenantRepository.UpdateAsync(tenant);

        var updated = await _tenantRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Арендатор с ID={id} не найден");

        return TenantResponseDto.FromTenant(updated);
    }

    public async Task DeleteAsync(int id)
    {
        var tenant = await _tenantRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Арендатор с ID={id} не найден");

        await _tenantRepository.DeleteAsync(tenant.Id);
    }

    /// <summary>Проверка объекта из адреса URL (например /api/properties/{id}/tenants): нет объекта — 404.</summary>
    private async Task EnsurePropertyExistsForRouteAsync(int propertyId)
    {
        if (!await _propertyRepository.ExistsAsync(propertyId))
        {
            throw new NotFoundException($"Объект недвижимости с ID={propertyId} не найден");
        }
    }

    private async Task<TenantResponseDto> CreateCoreAsync(int propertyId, TenantCreateDto dto)
    {
        var tenant = new Tenant
        {
            FullName = dto.FullName.Trim(),
            Phone = dto.Phone.Trim(),
            PropertyId = propertyId
        };

        await _tenantRepository.AddAsync(tenant);

        // Перечитываем вместе с объектом, чтобы заполнить PropertyAddress в ответе.
        var created = await _tenantRepository.GetByIdAsync(tenant.Id)
            ?? throw new NotFoundException($"Арендатор с ID={tenant.Id} не найден");

        return TenantResponseDto.FromTenant(created);
    }
}
