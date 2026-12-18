using DentalRes.Model.Exceptions;
using DentalRes.Model.SearchObjects;
using DentalRes.Services.Database;
using DentalRes.Services.Interfaces;
using MapsterMapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DentalRes.Services.Base;

/// <summary>
/// Generic insert, update and delete. Each operation runs in one transaction, so the changes made
/// by the before/after hooks are saved together with the record or not at all.
/// </summary>
public abstract class BaseCRUDService<TModel, TSearch, TDbEntity, TInsert, TUpdate>(DentalResDbContext context, IMapper mapper)
    : BaseService<TModel, TSearch, TDbEntity>(context, mapper), ICRUDService<TModel, TSearch, TInsert, TUpdate>
    where TModel : class
    where TSearch : BaseSearchObject
    where TDbEntity : class, IEntity
    where TInsert : class
    where TUpdate : class
{
    // SQL Server error number for a violated foreign key (REFERENCE constraint).
    private const int ForeignKeyViolationErrorNumber = 547;

    /// <summary>Shown when a record cannot be deleted because other records reference it.</summary>
    protected virtual string DeleteInUseMessage => "Zapis nije moguće obrisati jer ga koriste drugi podaci.";

    public virtual async Task<TModel> InsertAsync(TInsert request, CancellationToken cancellationToken = default)
    {
        var entity = Mapper.Map<TDbEntity>(request);

        await RunInTransactionAsync(async () =>
        {
            await BeforeInsertAsync(entity, request, cancellationToken);
            Context.Set<TDbEntity>().Add(entity);
            await Context.SaveChangesAsync(cancellationToken);
            await AfterInsertAsync(entity, request, cancellationToken);
        }, cancellationToken);

        return await GetByIdAsync(entity.Id, cancellationToken);
    }

    public virtual async Task<TModel> UpdateAsync(int id, TUpdate request, CancellationToken cancellationToken = default)
    {
        var entity = await Context.Set<TDbEntity>().FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            ?? throw new NotFoundException(NotFoundMessage);

        await RunInTransactionAsync(async () =>
        {
            // The hook runs before mapping, so it can still compare the old values with the request.
            await BeforeUpdateAsync(entity, request, cancellationToken);
            Mapper.Map(request, entity);
            await Context.SaveChangesAsync(cancellationToken);
            await AfterUpdateAsync(entity, request, cancellationToken);
        }, cancellationToken);

        return await GetByIdAsync(entity.Id, cancellationToken);
    }

    public virtual async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await Context.Set<TDbEntity>().FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            ?? throw new NotFoundException(NotFoundMessage);

        try
        {
            await RunInTransactionAsync(async () =>
            {
                await BeforeDeleteAsync(entity, cancellationToken);
                Context.Set<TDbEntity>().Remove(entity);
                await Context.SaveChangesAsync(cancellationToken);
                await AfterDeleteAsync(entity, cancellationToken);
            }, cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException { Number: ForeignKeyViolationErrorNumber })
        {
            // Safety net: derived services should check usage in BeforeDeleteAsync and give a more specific message.
            throw new BusinessException(DeleteInUseMessage);
        }
    }

    protected virtual Task BeforeInsertAsync(TDbEntity entity, TInsert request, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    protected virtual Task AfterInsertAsync(TDbEntity entity, TInsert request, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    protected virtual Task BeforeUpdateAsync(TDbEntity entity, TUpdate request, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    protected virtual Task AfterUpdateAsync(TDbEntity entity, TUpdate request, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    protected virtual Task BeforeDeleteAsync(TDbEntity entity, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    protected virtual Task AfterDeleteAsync(TDbEntity entity, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    /// <summary>
    /// Runs the operation in an explicit transaction. If a transaction is already open
    /// (the caller coordinates a larger operation), the operation joins it instead.
    /// </summary>
    protected async Task RunInTransactionAsync(Func<Task> operation, CancellationToken cancellationToken)
    {
        if (Context.Database.CurrentTransaction is not null)
        {
            await operation();
            return;
        }

        await using var transaction = await Context.Database.BeginTransactionAsync(cancellationToken);
        await operation();
        await transaction.CommitAsync(cancellationToken);
    }
}
