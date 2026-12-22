using Microsoft.EntityFrameworkCore;
using PropertyCrmLab.Data;
using PropertyCrmLab.Models;

namespace PropertyCrmLab.Repositories;

/// <summary>Реализация репозитория арендаторов на EF Core.</summary>
public class TenantRepository : ITenantRepository
{
    private readonly AppDbContext _context;

    public TenantRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Tenant>> GetAllAsync(int? propertyId)
    {
        var query = _context.Tenants
            .AsNoTracking()
            .Include(t => t.Property)
            .AsQueryable();

        if (propertyId.HasValue)
        {
            query = query.Where(t => t.PropertyId == propertyId.Value);
        }

        return await query.OrderBy(t => t.Id).ToListAsync();
    }

    public async Task<Tenant?> GetByIdAsync(int id)
    {
        return await _context.Tenants
            .AsNoTracking()
            .Include(t => t.Property)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Tenant?> GetByIdTrackedAsync(int id)
    {
        // Без AsNoTracking и без Include(Property): сущность отслеживается,
        // сервис меняет только скалярные поля арендатора.
        return await _context.Tenants
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Tenant> AddAsync(Tenant tenant)
    {
        await _context.Tenants.AddAsync(tenant);
        await _context.SaveChangesAsync();
        return tenant;
    }

    public async Task UpdateAsync(Tenant tenant)
    {
        _context.Tenants.Update(tenant);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var tenant = await _context.Tenants.FindAsync(id);
        if (tenant != null)
        {
            _context.Tenants.Remove(tenant);
            await _context.SaveChangesAsync();
        }
    }
}
