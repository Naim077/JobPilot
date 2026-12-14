namespace JP.Facade.Common;

public enum FacadeErrorCode
{
    None = 0,
    ValidationFailed = 1,
    NotFound = 2,
    Duplicate = 3,
    Conflict = 4,
    Forbidden = 5,
    AutomationPaused = 6,
    DailyCapReached = 7,
    CompanyBlocked = 8,
    InvalidStateTransition = 9,
    UnverifiedClaims = 10
}

public sealed record FacadeValidationError(string Field, string Message);

public sealed record FacadeError(
    FacadeErrorCode Code,
    string Message,
    IReadOnlyList<FacadeValidationError>? ValidationErrors = null);

public class FacadeResult
{
    protected FacadeResult(bool isSuccess, FacadeError? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public FacadeError? Error { get; }

    public static FacadeResult Success() => new(true, null);

    public static FacadeResult Failure(
        FacadeErrorCode code,
        string message,
        IReadOnlyList<FacadeValidationError>? validationErrors = null)
        => new(false, new FacadeError(code, message, validationErrors));
}

public sealed class FacadeResult<T> : FacadeResult
{
    private FacadeResult(bool isSuccess, T? value, FacadeError? error)
        : base(isSuccess, error)
    {
        Value = value;
    }

    public T? Value { get; }

    public static FacadeResult<T> Success(T value) => new(true, value, null);

    public new static FacadeResult<T> Failure(
        FacadeErrorCode code,
        string message,
        IReadOnlyList<FacadeValidationError>? validationErrors = null)
        => new(false, default, new FacadeError(code, message, validationErrors));
}
