using DentalRes.Model.Exceptions;
using DentalRes.Model.Responses;
using DentalRes.Model.SearchObjects;
using DentalRes.Services.Database;
using DentalRes.Services.Interfaces;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace DentalRes.Services.Base;

/// <summary>
/// Generic read logic: filtering, includes, ordering and paging are done in the database query.
/// Derived services override the virtual methods to add entity specific behaviour.
/// Must be registered as Scoped, because it uses the scoped DbContext.
/// </summary>
public abstract class BaseService<TModel, TSearch, TDbEntity>(DentalResDbContext context, IMapper mapper)
    : IService<TModel, TSearch>
    where TModel : class
    where TSearch : BaseSearchObject
    where TDbEntity : class, IEntity
{
    protected DentalResDbContext Context { get; } = context;
    protected IMapper Mapper { get; } = mapper;

    /// <summary>Message of the NotFoundException thrown when a record does not exist.</summary>
    protected virtual string NotFoundMessage => "Traženi zapis ne postoji.";

    public virtual async Task<PagedResult<TModel>> GetAsync(TSearch search, CancellationToken cancellationToken = default)
    {
        var query = Context.Set<TDbEntity>().AsNoTracking();
        query = ApplyIncludes(query, search);
        query = ApplyFilter(query, search);

        var totalCount = await query.CountAsync(cancellationToken);

        var entities = await ApplyOrdering(query, search)
            .Skip(search.Skip)
            .Take(search.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TModel>(entities.Select(MapToModel).ToList(), totalCount, search.Page, search.PageSize);
    }

    public virtual async Task<TModel> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var query = ApplyDetailIncludes(Context.Set<TDbEntity>().AsNoTracking());
        var entity = await query.FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            ?? throw new NotFoundException(NotFoundMessage);

        return MapToModel(entity);
    }

    /// <summary>Adds Where conditions for the search object's filters.</summary>
    protected virtual IQueryable<TDbEntity> ApplyFilter(IQueryable<TDbEntity> query, TSearch search) => query;

    /// <summary>Adds Include calls for related data shown in the list.</summary>
    protected virtual IQueryable<TDbEntity> ApplyIncludes(IQueryable<TDbEntity> query, TSearch search) => query;

    /// <summary>Adds Include calls for related data shown in the details; defaults to none.</summary>
    protected virtual IQueryable<TDbEntity> ApplyDetailIncludes(IQueryable<TDbEntity> query) => query;

    /// <summary>Paging needs a stable order; by default the newest record comes first.</summary>
    protected virtual IOrderedQueryable<TDbEntity> ApplyOrdering(IQueryable<TDbEntity> query, TSearch search) =>
        query.OrderByDescending(e => e.Id);

    protected virtual TModel MapToModel(TDbEntity entity) => Mapper.Map<TModel>(entity);
}
