namespace JP.Web.Service.Contracts;

/// <summary>
/// Canonical profile and reusable answers consumed by the JobPilot form-filling worker.
/// Values come only from the authenticated user's Profile Vault and Identity account.
/// </summary>
public sealed record ProfileAutofillResponse(
    IReadOnlyDictionary<string, string?> Fields,
    IReadOnlyDictionary<string, string> AnswerBank,
    IReadOnlyList<string> Skills);
