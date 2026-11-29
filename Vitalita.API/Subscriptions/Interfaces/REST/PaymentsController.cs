using System.Net.Mime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vitalita.API.Resources;
using Vitalita.API.Shared.Infrastructure.Interfaces.ASP.Security;
using Vitalita.API.Subscriptions.Application.Services;
using Vitalita.API.Subscriptions.Domain.Model.Commands;
using Vitalita.API.Subscriptions.Domain.Model.Exceptions;
using Vitalita.API.Subscriptions.Domain.Model.Queries;
using Vitalita.API.Subscriptions.Interfaces.REST.Resources;
using Vitalita.API.Subscriptions.Interfaces.REST.Transform;

namespace Vitalita.API.Subscriptions.Interfaces.REST;

/// <summary>
///     Payments of the subscriptions, charged through Culqi.
/// </summary>
/// <remarks>
///     A user only pays and reads the payments of their own subscriptions (<c>403</c> otherwise). Payments are
///     immutable: there is no <c>PUT</c> or <c>DELETE</c>.
/// </remarks>
/// <param name="commandService">The payment command service.</param>
/// <param name="queryService">The payment query service.</param>
/// <param name="localizer">String localizer for response messages.</param>
[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
[Tags("Payments")]
public class PaymentsController(
    IPaymentCommandService commandService,
    IPaymentQueryService queryService,
    IStringLocalizer<SharedResource> localizer)
    : ControllerBase
{
    private const string NotFoundKey = "PaymentNotFound";

    /// <summary>
    ///     Lists the payments of subscriptions of the authenticated user, newest first.
    /// </summary>
    /// <param name="subscriptionId">
    ///     Subscriptions to read; repeat it for several (<c>?subscriptionId=1&amp;subscriptionId=2</c>). Without it,
    ///     the payments of every subscription of the user.
    /// </param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The payments (a plain array; empty when there are none).</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PaymentResource>), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetPayments([FromQuery] int[]? subscriptionId, CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var query = new GetPaymentsBySubscriptionIdsQuery(requester, subscriptionId ?? []);
        var result = await queryService.Handle(query, cancellationToken);
        return result.Fold<ActionResult>(
            records => Ok(records.Select(PaymentResourceFromEntityAssembler.ToResourceFromEntity)),
            error => ActionResultFromSubscriptionsErrorAssembler.ToActionResult(error, NotFoundKey, this, localizer));
    }

    /// <summary>
    ///     Gets a payment of the authenticated user.
    /// </summary>
    /// <param name="id">Payment identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The payment.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PaymentResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetPaymentById(int id, CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var result = await queryService.Handle(new GetPaymentByIdQuery(requester, id), cancellationToken);
        return result.Fold<ActionResult>(
            record => Ok(PaymentResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromSubscriptionsErrorAssembler.ToActionResult(error, NotFoundKey, this, localizer));
    }

    /// <summary>
    ///     Pays a subscription of the authenticated user with a Culqi token.
    /// </summary>
    /// <param name="resource">The subscription, the payment method and the Culqi token.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The approved payment, with its location.</returns>
    [HttpPost]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(PaymentResource), StatusCodes.Status201Created, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status402PaymentRequired,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status502BadGateway,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> CreatePayment([FromBody] CreatePaymentResource resource,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        CreatePaymentCommand command;
        try
        {
            command = CreatePaymentCommandFromResourceAssembler.ToCommandFromResource(requester, resource);
        }
        catch (PaymentMethodMismatchException)
        {
            return ActionResultFromSubscriptionsErrorAssembler.PaymentMethodMismatch(this, localizer);
        }

        var result = await commandService.Handle(command, cancellationToken);
        return result.Fold<ActionResult>(
            record => CreatedAtAction(nameof(GetPaymentById), new { id = record.Id },
                PaymentResourceFromEntityAssembler.ToResourceFromEntity(record)),
            failure => ActionResultFromSubscriptionsErrorAssembler.ToActionResult(failure, this, localizer));
    }
}
