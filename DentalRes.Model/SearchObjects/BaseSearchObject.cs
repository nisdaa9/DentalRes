using System.ComponentModel.DataAnnotations;

namespace DentalRes.Model.SearchObjects;

/// <summary>
/// Paging parameters shared by every list endpoint. Entity specific search objects inherit from it
/// and add their own filters. Every list is paged, so a client can never load a whole table at once.
/// </summary>
public class BaseSearchObject
{
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 100;

    // Upper bound keeps Skip within int range, so a huge page number cannot overflow the query.
    public const int MaxPage = int.MaxValue / MaxPageSize;

    /// <summary>Page number, starting from 1.</summary>
    [Range(1, MaxPage, ErrorMessage = "Broj stranice mora biti cijeli broj od 1 do 21474836.")]
    public int Page { get; set; } = 1;

    /// <summary>Number of records per page, at most <see cref="MaxPageSize"/>.</summary>
    [Range(1, MaxPageSize, ErrorMessage = "Broj zapisa po stranici mora biti cijeli broj od 1 do 100.")]
    public int PageSize { get; set; } = DefaultPageSize;

    /// <summary>Number of records to skip in the query for the requested page.</summary>
    public int Skip => (Page - 1) * PageSize;
}
