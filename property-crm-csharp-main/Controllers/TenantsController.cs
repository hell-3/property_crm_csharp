using Microsoft.AspNetCore.Mvc;
using PropertyCrmLab.DTOs;
using PropertyCrmLab.Services;

namespace PropertyCrmLab.Controllers;

/// <summary>
/// Арендаторы: CRUD. Арендатор всегда привязан к существующему объекту
/// недвижимости — это бизнес-правило проверяет сервис арендаторов.
/// </summary>
[ApiController]
[Route("api/tenants")]
[Produces("application/json")]
public class TenantsController : ControllerBase
{
    private readonly ITenantService _tenantService;

    public TenantsController(ITenantService tenantService)
    {
        _tenantService = tenantService;
    }

    /// <summary>Список арендаторов; параметр propertyId ограничивает выборку одним объектом.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<TenantResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TenantResponseDto>>> GetAll([FromQuery] int? propertyId)
    {
        var result = await _tenantService.GetAllAsync(propertyId);
        return Ok(result);
    }

    /// <summary>Арендатор по Id (в ответе есть адрес его объекта недвижимости).</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TenantResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TenantResponseDto>> GetById(int id)
    {
        var result = await _tenantService.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>Создать арендатора для существующего объекта недвижимости (Id объекта — в теле запроса).</summary>
    /// <remarks>Пример тела: {"fullName":"Смирнов Алексей Викторович","phone":"+7 (903) 555-12-34","propertyId":2}. Если объекта с таким Id нет — 409.</remarks>
    [HttpPost]
    [ProducesResponseType(typeof(TenantResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TenantResponseDto>> Create([FromBody] TenantCreateWithPropertyDto dto)
    {
        var created = await _tenantService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Обновить арендатора. Также можно «переселить» арендатора,
    /// изменив propertyId на Id другого существующего объекта.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TenantResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TenantResponseDto>> Update(int id, [FromBody] TenantUpdateDto dto)
    {
        var result = await _tenantService.UpdateAsync(id, dto);
        return Ok(result);
    }

    /// <summary>Удалить арендатора.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await _tenantService.DeleteAsync(id);
        return NoContent();
    }
}
