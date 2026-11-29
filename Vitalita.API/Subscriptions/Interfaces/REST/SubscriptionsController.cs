using System.Net.Mime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vitalita.API.Resources;
using Vitalita.API.Shared.Infrastructure.Interfaces.ASP.Security;
using Vitalita.API.Subscriptions.Application.Services;
using Vitalita.API.Subscriptions.Domain.Model.Queries;
using Vitalita.API.Subscriptions.Interfaces.REST.Resources;
using Vitalita.API.Subscriptions.Interfaces.REST.Transform;

namespace Vitalita.API.Subscriptions.Interfaces.REST;

/// <summary>
///     Subscriptions of the authenticated user to the plans.
/// </summary>
/// <remarks>
///     A user only reads and changes their own subscriptions (<c>403</c> otherwise). The free plan is active at once;
///     a paid plan is <c>Pending</c> until <c>POST /payments</c> approves a charge. There is no <c>DELETE</c>: a
///     subscription is cancelled with <c>PUT</c> and <c>status: "Cancelled"</c>.
/// </remarks>
/// <param name="commandService">The subscription command service.</param>
/// <param name="queryService">The subscription query service.</param>
/// <param name="localizer">String localizer for response messages.</param>
[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
[Tags("Subscriptions")]
public class SubscriptionsController(
    ISubscriptionCommandService commandService,
    ISubscriptionQueryService queryService,
    IStringLocalizer<SharedResource> localizer)
    : ControllerBase
{
    private const string NotFoundKey = "SubscriptionNotFound";

    /// <summary>
    ///     Lists the subscriptions of the authenticated user.
    /// </summary>
    /// <param name="userId">Optional; it must be the authenticated user (<c>403</c> otherwise).</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The subscriptions ordered by identifier (the latest is the last one).</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SubscriptionResource>), StatusCodes.Status200OK,
        MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetSubscriptions([FromQuery] int? userId, CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var result = await queryService.Handle(new GetSubscriptionsByUserIdQuery(requester, userId), cancellationToken);
        return result.Fold<ActionResult>(
            records => Ok(records.Select(SubscriptionResourceFromEntityAssembler.ToResourceFromEntity)),
            error => ActionResultFromSubscriptionsErrorAssembler.ToActionResult(error, NotFoundKey, this, localizer));
    }

    /// <summary>
    ///     Gets a subscription of the authenticated user.
    /// </summary>
    /// <param name="id">Subscription identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The subscription.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SubscriptionResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetSubscriptionById(int id, CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var result = await queryService.Handle(new GetSubscriptionByIdQuery(requester, id), cancellationToken);
        return result.Fold<ActionResult>(
            record => Ok(SubscriptionResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromSubscriptionsErrorAssembler.ToActionResult(error, NotFoundKey, this, localizer));
    }

    /// <summary>
    ///     Subscribes the authenticated user to a plan.
    /// </summary>
    /// <param name="resource">The plan to contract.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created subscription, with its location.</returns>
    [HttpPost]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(SubscriptionResource), StatusCodes.Status201Created, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> CreateSubscription([FromBody] CreateSubscriptionResource resource,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var command = CreateSubscriptionCommandFromResourceAssembler.ToCommandFromResource(requester, resource);
        var result = await commandService.Handle(command, cancellationToken);
        return result.Fold<ActionResult>(
            record => CreatedAtAction(nameof(GetSubscriptionById), new { id = record.Id },
                SubscriptionResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromSubscriptionsErrorAssembler.ToActionResult(error, this, localizer));
    }

    /// <summary>
    ///     Changes the status of a subscription of the authenticated user (to cancel it).
    /// </summary>
    /// <param name="id">Subscription identifier.</param>
    /// <param name="resource">The new status.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The updated subscription.</returns>
    [HttpPut("{id:int}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(SubscriptionResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> UpdateSubscription(int id, [FromBody] UpdateSubscriptionResource resource,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var command = UpdateSubscriptionStatusCommandFromResourceAssembler.ToCommandFromResource(id, requester, resource);
        var result = await commandService.Handle(command, cancellationToken);
        return result.Fold<ActionResult>(
            record => Ok(SubscriptionResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromSubscriptionsErrorAssembler.ToActionResult(error, this, localizer));
    }
}
