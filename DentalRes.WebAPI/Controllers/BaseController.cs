using DentalRes.Model.Responses;
using DentalRes.Model.SearchObjects;
using DentalRes.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalRes.WebAPI.Controllers;

/// <summary>
/// Read endpoints shared by all controllers. Only delegates to the service layer:
/// no business logic and no DbContext access here.
/// Requires an authenticated user by default; derived controllers narrow it down with roles.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public abstract class BaseController<TModel, TSearch>(IService<TModel, TSearch> service) : ControllerBase
    where TModel : class
    where TSearch : BaseSearchObject
{
    [HttpGet]
    public virtual async Task<ActionResult<PagedResult<TModel>>> Get(
        [FromQuery] TSearch search, CancellationToken cancellationToken) =>
        Ok(await service.GetAsync(search, cancellationToken));

    [HttpGet("{id:int}")]
    public virtual async Task<ActionResult<TModel>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await service.GetByIdAsync(id, cancellationToken));
}
