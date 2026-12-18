namespace DentalRes.Model.Responses;

/// <summary>
/// One page of a list endpoint together with the information the client needs to show paging.
/// </summary>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize)
{
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;
}
