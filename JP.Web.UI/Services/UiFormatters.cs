using System.Text.Json;
using System.Text.RegularExpressions;
using JP.Entities.Enums;

namespace JP.Web.UI.Services;

public static partial class UiFormatters
{
    private static readonly JsonSerializerOptions PrettyJson = new()
    {
        WriteIndented = true
    };

    public static string HumanizeEnum(Enum value)
    {
        var raw = value.ToString();
        return PascalSplitRegex().Replace(raw, " $1");
    }

    public static string StatusBadgeClass(ApplicationStatus status) => status switch
    {
        ApplicationStatus.Draft => "badge-soft-secondary",
        ApplicationStatus.NeedsApproval => "badge-soft-warning",
        ApplicationStatus.NeedsUserAction => "badge-soft-danger",
        ApplicationStatus.Applied => "badge-soft-primary",
        ApplicationStatus.Acknowledged => "badge-soft-info",
        ApplicationStatus.UnderReview => "badge-soft-info",
        ApplicationStatus.InterviewScheduled => "badge-soft-purple",
        ApplicationStatus.Interviewed => "badge-soft-purple",
        ApplicationStatus.Offer => "badge-soft-success",
        ApplicationStatus.Rejected => "badge-soft-danger",
        ApplicationStatus.Withdrawn => "badge-soft-secondary",
        ApplicationStatus.NoResponse => "badge-soft-secondary",
        _ => "badge-soft-secondary"
    };

    public static string PostingStateBadgeClass(JobPostingState state) => state switch
    {
        JobPostingState.New => "badge-soft-primary",
        JobPostingState.Saved => "badge-soft-info",
        JobPostingState.Applied => "badge-soft-success",
        JobPostingState.Dismissed => "badge-soft-secondary",
        JobPostingState.Expired => "badge-soft-danger",
        _ => "badge-soft-secondary"
    };

    public static string DraftStatusBadgeClass(DraftStatus status) => status switch
    {
        DraftStatus.Draft => "badge-soft-secondary",
        DraftStatus.NeedsApproval => "badge-soft-warning",
        DraftStatus.Approved => "badge-soft-info",
        DraftStatus.Sending => "badge-soft-primary",
        DraftStatus.Sent => "badge-soft-success",
        DraftStatus.Failed => "badge-soft-danger",
        DraftStatus.Rejected => "badge-soft-danger",
        _ => "badge-soft-secondary"
    };

    public static string InterviewStatusBadgeClass(InterviewStatus status) => status switch
    {
        InterviewStatus.Proposed => "badge-soft-warning",
        InterviewStatus.Confirmed => "badge-soft-primary",
        InterviewStatus.Done => "badge-soft-success",
        InterviewStatus.Cancelled => "badge-soft-secondary",
        _ => "badge-soft-secondary"
    };

    public static string FormRunStatusBadgeClass(FormRunStatus status) => status switch
    {
        FormRunStatus.Queued => "badge-soft-secondary",
        FormRunStatus.Running => "badge-soft-primary",
        FormRunStatus.AwaitingApproval => "badge-soft-warning",
        FormRunStatus.Submitting => "badge-soft-info",
        FormRunStatus.Submitted => "badge-soft-success",
        FormRunStatus.NeedsUserAction => "badge-soft-danger",
        FormRunStatus.Failed => "badge-soft-danger",
        _ => "badge-soft-secondary"
    };

    public static string MatchScoreColorClass(short? score) => score switch
    {
        >= 80 => "text-success",
        >= 60 => "text-primary",
        >= 40 => "text-warning",
        _ => "text-secondary"
    };

    public static string FormatBytes(long bytes)
    {
        string[] sizes = ["B", "KB", "MB", "GB"];
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len /= 1024;
        }
        return $"{len:0.#} {sizes[order]}";
    }

    public static List<string> SplitCsv(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return [];

        return input
            .Split([',', ';', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static string ToPrettyJson(object? value) =>
        value is null ? "{}" : JsonSerializer.Serialize(value, PrettyJson);

    [GeneratedRegex("(?<!^)([A-Z0-9])")]
    private static partial Regex PascalSplitRegex();
}
