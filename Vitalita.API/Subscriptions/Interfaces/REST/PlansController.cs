using System.Net.Mime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vitalita.API.Resources;
using Vitalita.API.Subscriptions.Application.Services;
using Vitalita.API.Subscriptions.Domain.Model.Queries;
using Vitalita.API.Subscriptions.Interfaces.REST.Resources;
using Vitalita.API.Subscriptions.Interfaces.REST.Transform;

namespace Vitalita.API.Subscriptions.Interfaces.REST;

/// <summary>
///     Plan catalog (public, read only).
/// </summary>
/// <param name="queryService">The plan query service.</param>
/// <param name="localizer">String localizer for response messages.</param>
[ApiController]
[AllowAnonymous]
[Route("api/v1/[controller]")]
[Tags("Plans")]
public class PlansController(IPlanQueryService queryService, IStringLocalizer<SharedResource> localizer)
    : ControllerBase
{
    /// <summary>
    ///     Lists the plans.
    /// </summary>
    /// <param name="active">Optional filter: <c>true</c> returns only the plans that can be contracted.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The plans, ordered by identifier.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PlanResource>), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetPlans([FromQuery] bool? active, CancellationToken cancellationToken)
    {
        var plans = await queryService.Handle(new GetAllPlansQuery(active), cancellationToken);
        return Ok(plans.Select(PlanResourceFromEntityAssembler.ToResourceFromEntity));
    }

    /// <summary>
    ///     Gets a plan by identifier.
    /// </summary>
    /// <param name="id">Plan identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The plan.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PlanResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetPlanById(int id, CancellationToken cancellationToken)
    {
        var plan = await queryService.Handle(new GetPlanByIdQuery(id), cancellationToken);
        return plan is null
            ? Problem(statusCode: StatusCodes.Status404NotFound, title: localizer["PlanNotFound"].Value)
            : Ok(PlanResourceFromEntityAssembler.ToResourceFromEntity(plan));
    }
}
