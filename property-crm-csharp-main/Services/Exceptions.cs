namespace PropertyCrmLab.Services;

/// <summary>
/// Запрашиваемая сущность не найдена (сервис возвращает HTTP 404).
/// Бросается сервисами вместо возврата null, чтобы контроллеры оставались тонкими.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message)
        : base(message)
    {
    }
}

/// <summary>
/// Нарушено бизнес-правило предметной области (сервис возвращает HTTP 409):
/// например, создание арендатора для несуществующего объекта или
/// удаление объекта недвижимости, у которого ещё есть арендаторы.
/// </summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message)
        : base(message)
    {
    }
}
