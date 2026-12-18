using DentalRes.Model.Responses;
using DentalRes.Model.SearchObjects;

namespace DentalRes.Services.Interfaces;

/// <summary>
/// Read operations shared by all services: a paged, filtered list and a single record.
/// </summary>
public interface IService<TModel, in TSearch>
    where TModel : class
    where TSearch : BaseSearchObject
{
    Task<PagedResult<TModel>> GetAsync(TSearch search, CancellationToken cancellationToken = default);

    Task<TModel> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
