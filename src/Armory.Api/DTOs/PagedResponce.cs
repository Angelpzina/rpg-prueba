namespace Armory.Api.DTOs;

//totalCount is matching records before pagination
public record PagedResponse<T>(
    List<T> Items,
    int Page,
    int PageSize,
    int TotalCount
);