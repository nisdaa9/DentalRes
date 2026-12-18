using DentalRes.Model.SearchObjects;

namespace DentalRes.Services.Interfaces;

/// <summary>
/// Read and write operations for entities that are managed through the API.
/// </summary>
public interface ICRUDService<TModel, in TSearch, in TInsert, in TUpdate> : IService<TModel, TSearch>
    where TModel : class
    where TSearch : BaseSearchObject
{
    Task<TModel> InsertAsync(TInsert request, CancellationToken cancellationToken = default);

    Task<TModel> UpdateAsync(int id, TUpdate request, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
