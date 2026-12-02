using System.ComponentModel.DataAnnotations;
using Vitalita.API.Planning.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Interfaces.REST.Resources;

/// <summary>
///     Body of <c>PUT /notifications/{id}</c>. Only <c>status</c> is used (the client can send the whole
///     notification; the other fields are ignored because the content never changes).
/// </summary>
/// <param name="Status">The current status, or <c>Read</c> to mark it as read (required).</param>
public record UpdateNotificationResource(
    [Required(ErrorMessage = "RequiredField")]
    [AllowedValues(nameof(NotificationStatus.Pending), nameof(NotificationStatus.Sent), nameof(NotificationStatus.Read),
        nameof(NotificationStatus.Failed), ErrorMessage = "InvalidNotificationStatus")]
    string Status);
