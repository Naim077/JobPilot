using System.Text.RegularExpressions;
using JP.Entities.Enums;

namespace JP.Web.Service.Email;

/// <summary>
/// Conservative second-stage filter: only likely recruitment/application messages are ingested.
/// The Gmail query already narrows candidates; this classifier rejects generic inbox mail,
/// unrelated notifications, and most newsletters before they reach the database.
/// </summary>
public sealed class JobRelatedEmailClassifier
{
    private static readonly string[] StrongSignals =
    [
        "thank you for applying",
        "thanks for applying",
        "we received your application",
        "your application has been received",
        "application received",
        "application update",
        "update on your application",
        "application for",
        "your application",
        "regarding your application",
        "your candidacy",
        "candidate for the",
        "hiring team",
        "talent acquisition",
        "interview invitation",
        "invite you to interview",
        "schedule an interview",
        "interview process",
        "technical interview",
        "coding challenge",
        "technical assessment",
        "online assessment",
        "assessment invitation",
        "job offer",
        "offer letter",
        "employment offer",
        "not moving forward",
        "not selected for",
        "not been selected",
        "application was unsuccessful",
        "shortlisted",
        "resume received",
        "cv received",
        "recruitment process",
        "recruiter"
    ];

    private static readonly string[] JobContextSignals =
    [
        "job application", "application for", "position", "vacancy", "career opportunity",
        "job opportunity", "job opening", "hiring", "recruitment", "employment",
        "candidate", "applicant", "interview", "job alert", "new jobs matching"
    ];

    private static readonly string[] NewsletterSignals =
    [
        "weekly newsletter", "daily newsletter", "weekly digest", "daily digest",
        "marketing newsletter", "unsubscribe from this newsletter", "promotional email"
    ];

    public JobRelatedClassification Classify(string? subject, string? content)
    {
        var normalizedSubject = Normalize(subject);
        var normalizedContent = Normalize(content);
        var combined = $"{normalizedSubject} {normalizedContent}".Trim();

        if (combined.Length == 0)
            return JobRelatedClassification.NotRelevant;

        var hasStrongSignal = StrongSignals.Any(signal => combined.Contains(signal, StringComparison.Ordinal));
        var hasSubjectSignal = JobContextSignals.Any(signal => normalizedSubject.Contains(signal, StringComparison.Ordinal));
        var hasContextSignal = JobContextSignals.Any(signal => combined.Contains(signal, StringComparison.Ordinal));

        var looksLikeNewsletter = NewsletterSignals.Any(signal => combined.Contains(signal, StringComparison.Ordinal))
                                  || (combined.Contains("unsubscribe", StringComparison.Ordinal)
                                      && (combined.Contains("newsletter", StringComparison.Ordinal)
                                          || combined.Contains("digest", StringComparison.Ordinal)));

        // Exclude newsletter/digest content unless it contains direct application/interview evidence.
        if (looksLikeNewsletter && !hasStrongSignal)
            return JobRelatedClassification.NotRelevant;

        var score = 0;
        if (hasStrongSignal) score += 3;
        if (hasSubjectSignal) score += 2;
        if (hasContextSignal) score += 1;

        var hasJobAlert = normalizedSubject.Contains("job alert", StringComparison.Ordinal)
                          || normalizedSubject.Contains("new jobs matching", StringComparison.Ordinal);

        if (score < 3 && !hasJobAlert)
            return JobRelatedClassification.NotRelevant;

        var classification = ClassifyType(combined);
        var confidence = hasStrongSignal
            ? 0.96m
            : hasJobAlert
                ? 0.86m
                : Math.Min(0.90m, 0.70m + (score * 0.05m));

        return new JobRelatedClassification(true, classification, confidence);
    }

    private static EmailClassification ClassifyType(string value)
    {
        if (ContainsAny(value, "job offer", "offer letter", "employment offer", "pleased to offer", "offer of employment"))
            return EmailClassification.Offer;

        if (ContainsAny(value, "not moving forward", "not selected", "not been selected", "application was unsuccessful",
                "unfortunately", "regret to inform", "will not be proceeding", "position has been filled"))
            return EmailClassification.Rejection;

        if (ContainsAny(value, "assessment", "coding challenge", "coding test", "technical test", "take-home assignment",
                "technical challenge"))
            return EmailClassification.AssessmentInvite;

        if (ContainsAny(value, "interview", "screening call", "interview invitation", "invite you to interview"))
            return EmailClassification.InterviewInvite;

        if (ContainsAny(value, "schedule a call", "phone call", "quick call", "call to discuss"))
            return EmailClassification.CallRequest;

        if (ContainsAny(value, "provide additional information", "additional documents", "references", "work authorization",
                "right to work", "confirm your details"))
            return EmailClassification.InfoRequest;

        if (ContainsAny(value, "thank you for applying", "thanks for applying", "application received",
                "we received your application", "resume received", "cv received"))
            return EmailClassification.Acknowledgment;

        if (ContainsAny(value, "application submitted", "successfully submitted your application", "submission confirmation"))
            return EmailClassification.Confirmation;

        return EmailClassification.OtherJobRelated;
    }

    private static bool ContainsAny(string value, params string[] terms)
        => terms.Any(term => value.Contains(term, StringComparison.Ordinal));

    private static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        return Regex.Replace(value, @"\s+", " ").Trim().ToLowerInvariant();
    }
}

public sealed record JobRelatedClassification(
    bool IsRelevant,
    EmailClassification? Classification = null,
    decimal Confidence = 0m)
{
    public static JobRelatedClassification NotRelevant { get; } = new(false);
}
