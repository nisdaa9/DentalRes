using DentalRes.Model.SearchObjects;
using DentalRes.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DentalRes.WebAPI.Controllers;

/// <summary>
/// Adds insert, update and delete endpoints to <see cref="BaseController{TModel,TSearch}"/>.
/// Write endpoints inherit [Authorize]; derived controllers add role restrictions (e.g. Admin only).
/// </summary>
public abstract class BaseCRUDController<TModel, TSearch, TInsert, TUpdate>(
    ICRUDService<TModel, TSearch, TInsert, TUpdate> service)
    : BaseController<TModel, TSearch>(service)
    where TModel : class
    where TSearch : BaseSearchObject
{
    [HttpPost]
    public virtual async Task<ActionResult<TModel>> Insert(
        [FromBody] TInsert request, CancellationToken cancellationToken) =>
        Ok(await service.InsertAsync(request, cancellationToken));

    [HttpPut("{id:int}")]
    public virtual async Task<ActionResult<TModel>> Update(
        int id, [FromBody] TUpdate request, CancellationToken cancellationToken) =>
        Ok(await service.UpdateAsync(id, request, cancellationToken));

    [HttpDelete("{id:int}")]
    public virtual async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
