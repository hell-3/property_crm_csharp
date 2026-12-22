using Microsoft.AspNetCore.Mvc;
using PropertyCrmLab.DTOs;
using PropertyCrmLab.Services;

namespace PropertyCrmLab.Controllers;

/// <summary>
/// Объекты недвижимости: CRUD, фильтрация с пагинацией, статистика
/// и арендаторы конкретного объекта. Контроллер только переводит
/// HTTP-запросы в вызовы сервисов — вся бизнес-логика находится в сервисах.
/// </summary>
[ApiController]
[Route("api/properties")]
[Produces("application/json")]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyService _propertyService;
    private readonly ITenantService _tenantService;

    public PropertiesController(IPropertyService propertyService, ITenantService tenantService)
    {
        _propertyService = propertyService;
        _tenantService = tenantService;
    }

    /// <summary>Список объектов недвижимости с фильтрацией и пагинацией.</summary>
    /// <remarks>
    /// Пример: GET /api/properties?search=Ленина и minRentPrice=30000 page=1 pageSize=10.
    /// Параметры: search — подстрока адреса; minRentPrice/maxRentPrice — диапазон цены в рублях;
    /// minArea — минимальная площадь в м²; page и pageSize — пагинация (pageSize не больше 100).
    /// </remarks>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<PropertyResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResultDto<PropertyResponseDto>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] decimal? minRentPrice,
        [FromQuery] decimal? maxRentPrice,
        [FromQuery] decimal? minArea,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _propertyService.GetAllAsync(search, minRentPrice, maxRentPrice, minArea, page, pageSize);
        return Ok(result);
    }

    /// <summary>Сводная статистика: всего объектов, занятые и свободные, средняя цена за м².</summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(PropertyStatsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PropertyStatsDto>> GetStats()
    {
        var result = await _propertyService.GetStatsAsync();
        return Ok(result);
    }

    /// <summary>Объект недвижимости по Id вместе с его арендаторами.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PropertyResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PropertyResponseDto>> GetById(int id)
    {
        var result = await _propertyService.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>Создать объект недвижимости.</summary>
    /// <remarks>Тело запроса: адрес, площадь (м²) и цена аренды в рублях. Пример: {"address":"ул. Пушкина, д. 5, кв. 12","area":64.2,"rentPrice":38000}.</remarks>
    [HttpPost]
    [ProducesResponseType(typeof(PropertyResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PropertyResponseDto>> Create([FromBody] PropertyCreateDto dto)
    {
        var created = await _propertyService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Полностью заменить данные объекта недвижимости.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(PropertyResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PropertyResponseDto>> Update(int id, [FromBody] PropertyUpdateDto dto)
    {
        var result = await _propertyService.UpdateAsync(id, dto);
        return Ok(result);
    }

    /// <summary>
    /// Удалить объект недвижимости.
    /// Бизнес-правило: если у объекта есть арендаторы — вернётся 409; сначала удалите арендаторов.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        await _propertyService.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>Арендаторы конкретного объекта недвижимости.</summary>
    [HttpGet("{id:int}/tenants")]
    [ProducesResponseType(typeof(List<TenantResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<TenantResponseDto>>> GetTenants(int id)
    {
        var result = await _tenantService.GetByPropertyIdAsync(id);
        return Ok(result);
    }

    /// <summary>Создать арендатора для объекта недвижимости.</summary>
    /// <remarks>Id объекта берётся из адреса URL, в теле только ФИО и телефон. Пример: {"fullName":"Козлова Мария Дмитриевна","phone":"+7 (915) 777-89-01"}.</remarks>
    [HttpPost("{id:int}/tenants")]
    [ProducesResponseType(typeof(TenantResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TenantResponseDto>> CreateTenant(int id, [FromBody] TenantCreateDto dto)
    {
        var created = await _tenantService.CreateForPropertyAsync(id, dto);
        return CreatedAtAction(nameof(TenantsController.GetById), "Tenants", new { id = created.Id }, created);
    }
}
