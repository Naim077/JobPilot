using System.Net.Mail;
using System.Text.RegularExpressions;

namespace JP.Facade.Common;

/// <summary>
/// Collects field-level and business-rule validation errors before hitting persistence.
/// </summary>
public sealed partial class ValidationCollector
{
    private readonly List<FacadeValidationError> _errors = [];

    public bool HasErrors => _errors.Count > 0;
    public IReadOnlyList<FacadeValidationError> Errors => _errors;

    public ValidationCollector AddError(string field, string message)
    {
        _errors.Add(new FacadeValidationError(field, message));
        return this;
    }

    public ValidationCollector NotEmpty(Guid value, string field, string? message = null)
    {
        if (value == Guid.Empty)
            _errors.Add(new FacadeValidationError(field, message ?? $"{field} is required."));
        return this;
    }

    public ValidationCollector Required(string? value, string field, int maxLength = 0)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            _errors.Add(new FacadeValidationError(field, $"{field} is required."));
            return this;
        }

        if (maxLength > 0 && value.Trim().Length > maxLength)
            _errors.Add(new FacadeValidationError(field, $"{field} cannot exceed {maxLength} characters."));

        return this;
    }

    public ValidationCollector MaxLength(string? value, string field, int maxLength)
    {
        if (!string.IsNullOrEmpty(value) && value.Length > maxLength)
            _errors.Add(new FacadeValidationError(field, $"{field} cannot exceed {maxLength} characters."));
        return this;
    }

    public ValidationCollector Range(int value, int min, int max, string field)
    {
        if (value < min || value > max)
            _errors.Add(new FacadeValidationError(field, $"{field} must be between {min} and {max}."));
        return this;
    }

    public ValidationCollector ValidEmail(string? email, string field, bool required = false)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            if (required)
                _errors.Add(new FacadeValidationError(field, $"{field} is required."));
            return this;
        }

        if (email.Length > 320 || !MailAddress.TryCreate(email.Trim(), out _))
            _errors.Add(new FacadeValidationError(field, $"{field} must be a valid email address."));

        return this;
    }

    public ValidationCollector ValidHttpUrl(string? url, string field, bool required = false)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            if (required)
                _errors.Add(new FacadeValidationError(field, $"{field} is required."));
            return this;
        }

        if (url.Length > 2048 ||
            !Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            _errors.Add(new FacadeValidationError(field, $"{field} must be a valid HTTP/HTTPS URL."));
        }

        return this;
    }

    public ValidationCollector ValidSha256(string? hash, string field)
    {
        if (string.IsNullOrWhiteSpace(hash) || !Sha256Regex().IsMatch(hash))
            _errors.Add(new FacadeValidationError(field, $"{field} must be a valid 64-character hexadecimal SHA-256 hash."));
        return this;
    }

    public FacadeResult ToResult(string summary = "Validation failed.")
        => HasErrors
            ? FacadeResult.Failure(FacadeErrorCode.ValidationFailed, summary, _errors)
            : FacadeResult.Success();

    public FacadeResult<T> ToResult<T>(T value, string summary = "Validation failed.")
        => HasErrors
            ? FacadeResult<T>.Failure(FacadeErrorCode.ValidationFailed, summary, _errors)
            : FacadeResult<T>.Success(value);

    [GeneratedRegex("^[0-9a-fA-F]{64}$")]
    private static partial Regex Sha256Regex();
}
