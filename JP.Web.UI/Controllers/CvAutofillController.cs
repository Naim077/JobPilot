using System.Globalization;
using JP.Entities.Enums;
using JP.Entities.Profiles;
using JP.Entities.ValueObjects;
using JP.Facade.Interface;
using JP.Web.UI.Infrastructure;
using JP.Web.UI.Models;
using JP.Web.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.UI.Controllers;

public sealed class CvAutofillController : AuthorizedControllerBase
{
    private const long MaxCvBytes = 25 * 1024 * 1024;
    private readonly IJobPilotFacade _facade;
    private readonly LocalDocumentStorageService _storage;
    private readonly CvParserClient _parser;

    public CvAutofillController(
        IJobPilotFacade facade,
        LocalDocumentStorageService storage,
        CvParserClient parser)
    {
        _facade = facade;
        _storage = storage;
        _parser = parser;
    }

    [HttpGet]
    public IActionResult Upload() => View(new CvUploadViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(26 * 1024 * 1024)]
    public async Task<IActionResult> Parse(CvUploadViewModel form, CancellationToken cancellationToken)
    {
        if (form.File is null || form.File.Length == 0)
        {
            ModelState.AddModelError(nameof(form.File), "Choose a non-empty PDF or DOCX CV.");
            return View("Upload", form);
        }

        if (form.File.Length > MaxCvBytes)
        {
            ModelState.AddModelError(nameof(form.File), "The CV must be 25 MB or smaller.");
            return View("Upload", form);
        }

        var extension = Path.GetExtension(form.File.FileName);
        if (!string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(extension, ".docx", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(form.File), "Only PDF and DOCX files are supported.");
            return View("Upload", form);
        }

        CvParserResponse extracted;
        try
        {
            extracted = await _parser.ParseAsync(form.File, cancellationToken);
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, "The CV parser service is unavailable. Start the FastAPI service and try again.");
            return View("Upload", form);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View("Upload", form);
        }

        // The CV is stored in the user's existing document vault only after parsing succeeds.
        var stored = await _storage.SaveAsync(CurrentUserId, form.File, cancellationToken);
        var existingDocuments = await _facade.ProfileVault.GetDocumentsAsync(
            CurrentUserId, DocumentKind.Cv, cancellationToken);

        var duplicate = existingDocuments.Value?.FirstOrDefault(
            d => string.Equals(d.Sha256, stored.Sha256Hex, StringComparison.OrdinalIgnoreCase));

        Guid documentId;
        if (duplicate is not null)
        {
            documentId = duplicate.Id;
            _storage.TryDelete(stored.StorageKey);
        }
        else
        {
            var document = new Document
            {
                Id = Guid.CreateVersion7(),
                UserId = CurrentUserId,
                Kind = DocumentKind.Cv,
                Label = Path.GetFileNameWithoutExtension(stored.FileName),
                FileName = stored.FileName,
                ContentType = stored.ContentType,
                SizeBytes = stored.SizeBytes,
                Sha256 = stored.Sha256Hex,
                StorageKey = stored.StorageKey,
                IsDefault = true
            };

            var registered = await _facade.ProfileVault.RegisterDocumentAsync(document, cancellationToken);
            if (!registered.IsSuccess)
            {
                _storage.TryDelete(stored.StorageKey);
                SetErrorToast(registered);
                return RedirectToAction(nameof(Upload));
            }

            documentId = document.Id;
        }

        return View("Review", ToReviewModel(extracted, documentId));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(2 * 1024 * 1024)]
    public async Task<IActionResult> Save(CvImportReviewViewModel form, CancellationToken cancellationToken)
    {
        var documents = await _facade.ProfileVault.GetDocumentsAsync(
            CurrentUserId, DocumentKind.Cv, cancellationToken);

        if (form.DocumentId == Guid.Empty ||
            documents.Value?.All(d => d.Id != form.DocumentId) != false)
        {
            return NotFound();
        }

        var fullName = Clean(form.PersonalInformation.FullName);
        var currentProfile = (await _facade.ProfileVault.GetProfileAsync(CurrentUserId, cancellationToken)).Value;

        if (fullName is null && string.IsNullOrWhiteSpace(currentProfile?.FullName))
        {
            ModelState.AddModelError("PersonalInformation.FullName", "A full name is required before saving the CV import.");
            return View("Review", form);
        }

        var importedProfile = new Profile
        {
            UserId = CurrentUserId,
            FullName = fullName ?? currentProfile!.FullName,
            Phone = Clean(form.PersonalInformation.Phone) ?? currentProfile?.Phone,
            City = Clean(form.PersonalInformation.City) ?? currentProfile?.City,
            Country = Clean(form.PersonalInformation.Country) ?? currentProfile?.Country,
            Headline = Clean(form.PersonalInformation.Headline) ?? currentProfile?.Headline,
            Summary = Clean(form.PersonalInformation.Summary) ?? currentProfile?.Summary,
            WorkAuthorization = currentProfile?.WorkAuthorization,
            Links = new ProfileLinks
            {
                Github = NormalizeHttpUrl(Clean(form.PersonalInformation.Github) ?? currentProfile?.Links?.Github),
                Linkedin = NormalizeHttpUrl(Clean(form.PersonalInformation.Linkedin) ?? currentProfile?.Links?.Linkedin),
                Portfolio = NormalizeHttpUrl(Clean(form.PersonalInformation.Portfolio) ?? currentProfile?.Links?.Portfolio),
                Website = NormalizeHttpUrl(Clean(form.PersonalInformation.Website) ?? currentProfile?.Links?.Website)
            }
        };

        var profileResult = await _facade.ProfileVault.SaveProfileAsync(importedProfile, cancellationToken);
        if (!profileResult.IsSuccess)
        {
            SetErrorToast(profileResult);
            return View("Review", form);
        }

        // Add only new rows. Existing profile records are not deleted or silently overwritten.
        var educations = (await _facade.ProfileVault.GetEducationsAsync(CurrentUserId, cancellationToken)).Value ?? [];
        foreach (var item in form.Education)
        {
            var institution = Clean(item.Institution);
            var degree = Clean(item.Degree);
            if (institution is null || degree is null)
                continue;

            var duplicate = educations.Any(x =>
                Same(x.Institution, institution) &&
                Same(x.Degree, degree) &&
                x.StartDate == ParseCvDate(item.StartDate));

            if (duplicate)
                continue;

            var result = await _facade.ProfileVault.AddEducationAsync(new ProfileEducation
            {
                UserId = CurrentUserId,
                Institution = institution,
                Degree = degree,
                FieldOfStudy = Clean(item.FieldOfStudy),
                StartDate = ParseCvDate(item.StartDate),
                EndDate = ParseCvDate(item.EndDate),
                Grade = Clean(item.Grade),
                Description = Clean(item.Description)
            }, cancellationToken);

            if (!result.IsSuccess)
            {
                SetErrorToast(result);
                return RedirectToAction("Index", "ProfileVault");
            }

            educations = educations.Append(result.Value!).ToList();
        }

        var experiences = (await _facade.ProfileVault.GetExperiencesAsync(CurrentUserId, cancellationToken)).Value ?? [];
        foreach (var item in form.Experience)
        {
            var company = Clean(item.Company);
            var title = Clean(item.Title);
            if (company is null || title is null)
                continue;

            var startDate = ParseCvDate(item.StartDate);
            var duplicate = experiences.Any(x =>
                Same(x.Company, company) &&
                Same(x.Title, title) &&
                x.StartDate == startDate);

            if (duplicate)
                continue;

            var result = await _facade.ProfileVault.AddExperienceAsync(new ProfileExperience
            {
                UserId = CurrentUserId,
                Company = company,
                Title = title,
                StartDate = startDate,
                EndDate = item.IsCurrent ? null : ParseCvDate(item.EndDate),
                IsCurrent = item.IsCurrent,
                Description = Clean(item.Description)
            }, cancellationToken);

            if (!result.IsSuccess)
            {
                SetErrorToast(result);
                return RedirectToAction("Index", "ProfileVault");
            }

            experiences = experiences.Append(result.Value!).ToList();
        }

        var projects = (await _facade.ProfileVault.GetProjectsAsync(CurrentUserId, cancellationToken)).Value ?? [];
        foreach (var item in form.Projects)
        {
            var name = Clean(item.Name);
            if (name is null || projects.Any(x => Same(x.Name, name)))
                continue;

            var result = await _facade.ProfileVault.AddProjectAsync(new ProfileProject
            {
                UserId = CurrentUserId,
                Name = name,
                Url = NormalizeHttpUrl(item.Url),
                Description = Clean(item.Description),
                Technologies = SplitCsv(item.TechnologiesCsv)
            }, cancellationToken);

            if (!result.IsSuccess)
            {
                SetErrorToast(result);
                return RedirectToAction("Index", "ProfileVault");
            }

            projects = projects.Append(result.Value!).ToList();
        }

        var skills = (await _facade.ProfileVault.GetSkillsAsync(CurrentUserId, cancellationToken)).Value ?? [];
        foreach (var item in form.Skills)
        {
            var name = Clean(item.Name);
            if (name is null || skills.Any(x => Same(x.Name, name)))
                continue;

            var result = await _facade.ProfileVault.AddSkillAsync(new ProfileSkill
            {
                UserId = CurrentUserId,
                Name = name,
                Category = Clean(item.Category)
            }, cancellationToken);

            if (!result.IsSuccess)
            {
                SetErrorToast(result);
                return RedirectToAction("Index", "ProfileVault");
            }

            skills = skills.Append(result.Value!).ToList();
        }

        SetSuccessToast("CV information reviewed and imported into your Profile Vault.");
        return RedirectToAction("Index", "ProfileVault");
    }

    private static CvImportReviewViewModel ToReviewModel(CvParserResponse source, Guid documentId)
        => new()
        {
            DocumentId = documentId,
            PersonalInformation = new CvPersonalInformationReview
            {
                FullName = source.PersonalInformation.FullName,
                CvEmail = source.PersonalInformation.Email,
                Phone = source.PersonalInformation.Phone,
                City = source.PersonalInformation.City,
                Country = source.PersonalInformation.Country,
                Headline = source.PersonalInformation.Headline,
                Summary = source.PersonalInformation.Summary,
                Linkedin = source.PersonalInformation.Linkedin,
                Github = source.PersonalInformation.Github,
                Portfolio = source.PersonalInformation.Portfolio,
                Website = source.PersonalInformation.Website
            },
            Education = source.Education.Select(x => new CvEducationReview
            {
                Institution = x.Institution,
                Degree = x.Degree,
                FieldOfStudy = x.FieldOfStudy,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                Grade = x.Grade,
                Description = x.Description
            }).ToList(),
            Experience = source.Experience.Select(x => new CvExperienceReview
            {
                Company = x.Company,
                Title = x.Title,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                IsCurrent = x.IsCurrent,
                Description = x.Description
            }).ToList(),
            Projects = source.Projects.Select(x => new CvProjectReview
            {
                Name = x.Name,
                Url = x.Url,
                Description = x.Description,
                TechnologiesCsv = string.Join(", ", x.Technologies)
            }).ToList(),
            Skills = source.Skills.Select(x => new CvSkillReview
            {
                Name = x.Name,
                Category = x.Category
            }).ToList()
        };

    private static string? Clean(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static bool Same(string? left, string? right)
        => string.Equals(left?.Trim(), right?.Trim(), StringComparison.OrdinalIgnoreCase);

    private static List<string> SplitCsv(string? csv)
        => (csv ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    private static string? NormalizeHttpUrl(string? value)
    {
        var candidate = Clean(value);
        if (candidate is null)
            return null;

        if (!candidate.Contains("://", StringComparison.Ordinal))
            candidate = "https://" + candidate.TrimStart('/');

        return Uri.TryCreate(candidate, UriKind.Absolute, out var uri) &&
               (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
            ? uri.ToString()
            : null;
    }

    private static DateOnly? ParseCvDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var input = value.Trim();
        var parts = input.Split('-', StringSplitOptions.TrimEntries);

        if (parts.Length == 2 &&
            int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var yearPart) &&
            int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var monthPart) &&
            yearPart is >= 1900 and <= 2200 &&
            monthPart is >= 1 and <= 12)
        {
            // The profile schema stores DateOnly. For month-only CV dates, day 1 is a storage convention.
            return new DateOnly(yearPart, monthPart, 1);
        }

        if (parts.Length == 1 &&
            int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var yearOnly) &&
            yearOnly is >= 1900 and <= 2200)
        {
            // Year-only CV dates are stored as January 1; the user saw the original year on the review screen.
            return new DateOnly(yearOnly, 1, 1);
        }

        return DateOnly.TryParse(input, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : null;
    }
}
