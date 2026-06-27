namespace E_Commerce.Application.DTOs;

/// <summary>
/// Standard paginated response returned by the API.
/// </summary>
public class PaginationDto<T>
{
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public IEnumerable<T> Data { get; set; } = [];

    public PaginationDto(int pageIndex, int pageSize, int totalCount, IEnumerable<T> data)
    {
        PageIndex  = pageIndex;
        PageSize   = pageSize;
        TotalCount = totalCount;
        Data       = data;
    }
}
