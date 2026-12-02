namespace Vitalita.API.Monitoring.Domain.Model.Exceptions;

/// <summary>
///     Thrown when a medical exam is completed without a result summary.
/// </summary>
public class ResultSummaryRequiredException() : ArgumentException("A completed exam needs the result summary.");
