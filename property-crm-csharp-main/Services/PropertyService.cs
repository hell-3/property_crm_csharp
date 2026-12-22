using PropertyCrmLab.DTOs;
using PropertyCrmLab.Models;
using PropertyCrmLab.Repositories;

namespace PropertyCrmLab.Services;

/// <summary>
/// Бизнес-логика объектов недвижимости: пагинация и нормализация входных
/// данных, вычисление цены за м², статистика и правило «нельзя удалить
/// объект с арендаторами».
/// </summary>
public class PropertyService : IPropertyService
{
    private readonly IPropertyRepository _propertyRepository;

    public PropertyService(IPropertyRepository propertyRepository)
    {
        _propertyRepository = propertyRepository;
    }

    public async Task<PagedResultDto<PropertyResponseDto>> GetAllAsync(
        string? search,
        decimal? minRentPrice,
        decimal? maxRentPrice,
        decimal? minArea,
        int page,
        int pageSize)
    {
        // Нормализация пагинации: страница не меньше 1,
        // размер страницы ограничиваем сверху (1..100), чтобы список нельзя было «выкачать» целиком.
        if (page < 1)
        {
            page = 1;
        }

        if (pageSize < 1)
        {
            pageSize = 10;
        }
        else if (pageSize > 100)
        {
            pageSize = 100;
        }

        var (items, totalCount) = await _propertyRepository.GetAllAsync(
            search, minRentPrice, maxRentPrice, minArea, page, pageSize);

        return new PagedResultDto<PropertyResponseDto>
        {
            Items = items.Select(PropertyResponseDto.FromProperty).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<PropertyResponseDto> GetByIdAsync(int id)
    {
        var property = await _propertyRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Объект недвижимости с ID={id} не найден");

        return PropertyResponseDto.FromProperty(property);
    }

    public async Task<PropertyStatsDto> GetStatsAsync()
    {
        var properties = await _propertyRepository.GetAllUnpagedAsync();

        var totalArea = properties.Sum(p => p.Area);
        var totalRent = properties.Sum(p => p.RentPrice);

        return new PropertyStatsDto
        {
            TotalProperties = properties.Count,
            OccupiedProperties = properties.Count(p => p.Tenants.Count > 0),
            FreeProperties = properties.Count(p => p.Tenants.Count == 0),
            TotalTenants = properties.Sum(p => p.Tenants.Count),
            TotalArea = totalArea,
            AverageRentPrice = properties.Count > 0
                ? Math.Round(properties.Average(p => p.RentPrice), 2)
                : 0m,
            AveragePricePerSqm = totalArea > 0
                ? Math.Round(totalRent / totalArea, 2)
                : 0m
        };
    }

    public async Task<PropertyResponseDto> CreateAsync(PropertyCreateDto dto)
    {
        var property = new Property
        {
            Address = dto.Address.Trim(),
            Area = dto.Area,
            RentPrice = dto.RentPrice
        };

        await _propertyRepository.AddAsync(property);

        return PropertyResponseDto.FromProperty(property);
    }

    public async Task<PropertyResponseDto> UpdateAsync(int id, PropertyUpdateDto dto)
    {
        var property = await _propertyRepository.GetByIdTrackedAsync(id)
            ?? throw new NotFoundException($"Объект недвижимости с ID={id} не найден");

        property.Address = dto.Address.Trim();
        property.Area = dto.Area;
        property.RentPrice = dto.RentPrice;

        await _propertyRepository.UpdateAsync(property);

        // Перечитываем с арендаторами, чтобы ответ содержал актуальный состав.
        var updated = await _propertyRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Объект недвижимости с ID={id} не найден");

        return PropertyResponseDto.FromProperty(updated);
    }

    public async Task DeleteAsync(int id)
    {
        var property = await _propertyRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Объект недвижимости с ID={id} не найден");

        // Бизнес-правило: нельзя удалить объект, в котором ещё живут арендаторы.
        if (property.Tenants.Count > 0)
        {
            throw new BusinessRuleException(
                $"Нельзя удалить объект недвижимости с ID={id}: с ним связано арендаторов: {property.Tenants.Count}. " +
                "Сначала удалите арендаторов (DELETE /api/tenants/{id}) или переселите их.");
        }

        await _propertyRepository.DeleteAsync(id);
    }
}
