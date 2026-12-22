namespace PropertyCrmLab.DTOs;

/// <summary>Страница списка: элементы и метаданные пагинации.</summary>
/// <typeparam name="T">Тип элементов страницы.</typeparam>
public class PagedResultDto<T>
{
    public List<T> Items { get; set; } = new();

    /// <summary>Общее количество элементов без учёта пагинации.</summary>
    public int TotalCount { get; set; }

    public int Page { get; set; }

    public int PageSize { get; set; }

    /// <summary>Общее число страниц (вычисляется из TotalCount и PageSize).</summary>
    public int TotalPages => PageSize > 0
        ? (int)Math.Ceiling(TotalCount / (double)PageSize)
        : 0;
}
