using Microsoft.EntityFrameworkCore;
using PropertyCrmLab.Data;
using PropertyCrmLab.Models;

namespace PropertyCrmLab.Repositories;

/// <summary>Реализация репозитория объектов недвижимости на EF Core.</summary>
public class PropertyRepository : IPropertyRepository
{
    private readonly AppDbContext _context;

    public PropertyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(List<Property> Items, int TotalCount)> GetAllAsync(
        string? search,
        decimal? minRentPrice,
        decimal? maxRentPrice,
        decimal? minArea,
        int page,
        int pageSize)
    {
        var query = _context.Properties
            .AsNoTracking()
            .Include(p => p.Tenants)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.Address.Contains(search.Trim()));
        }

        if (minRentPrice.HasValue)
        {
            query = query.Where(p => p.RentPrice >= minRentPrice.Value);
        }

        if (maxRentPrice.HasValue)
        {
            query = query.Where(p => p.RentPrice <= maxRentPrice.Value);
        }

        if (minArea.HasValue)
        {
            query = query.Where(p => p.Area >= minArea.Value);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<List<Property>> GetAllUnpagedAsync()
    {
        return await _context.Properties
            .AsNoTracking()
            .Include(p => p.Tenants)
            .OrderBy(p => p.Id)
            .ToListAsync();
    }

    public async Task<Property?> GetByIdAsync(int id)
    {
        return await _context.Properties
            .AsNoTracking()
            .Include(p => p.Tenants)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Property?> GetByIdTrackedAsync(int id)
    {
        // Без AsNoTracking и без Include(Tenants): сущность отслеживается,
        // сервис меняет только скалярные поля (адрес, площадь, цену).
        return await _context.Properties
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Properties.AnyAsync(p => p.Id == id);
    }

    public async Task<Property> AddAsync(Property property)
    {
        await _context.Properties.AddAsync(property);
        await _context.SaveChangesAsync();
        return property;
    }

    public async Task UpdateAsync(Property property)
    {
        _context.Properties.Update(property);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var property = await _context.Properties.FindAsync(id);
        if (property != null)
        {
            _context.Properties.Remove(property);
            await _context.SaveChangesAsync();
        }
    }
}
