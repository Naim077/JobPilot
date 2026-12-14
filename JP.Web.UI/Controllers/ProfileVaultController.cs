using JP.Entities.Profiles;
using JP.Entities.ValueObjects;
using JP.Facade.Interface;
using JP.Web.UI.Infrastructure;
using JP.Web.UI.Models;
using JP.Web.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.UI.Controllers;

public sealed class ProfileVaultController : AuthorizedControllerBase
{
    private readonly IJobPilotFacade _facade;
    private readonly LocalDocumentStorageService _storage;

    public ProfileVaultController(IJobPilotFacade facade, LocalDocumentStorageService storage)
    {
        _facade = facade;
        _storage = storage;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = CurrentUserId;
        var profileRes = await _facade.ProfileVault.GetProfileAsync(userId, cancellationToken);
        var eduRes = await _facade.ProfileVault.GetEducationsAsync(userId, cancellationToken);
        var expRes = await _facade.ProfileVault.GetExperiencesAsync(userId, cancellationToken);
        var projRes = await _facade.ProfileVault.GetProjectsAsync(userId, cancellationToken);
        var skillRes = await _facade.ProfileVault.GetSkillsAsync(userId, cancellationToken);
        var docRes = await _facade.ProfileVault.GetDocumentsAsync(userId, cancellationToken: cancellationToken);
        var ansRes = await _facade.ProfileVault.GetAnswerBankAsync(userId, cancellationToken: cancellationToken);

        var p = profileRes.Value;
        var vm = new ProfileVaultIndexViewModel
        {
            ProfileForm = new ProfileFormModel
            {
                FullName = p?.FullName ?? string.Empty,
                Phone = p?.Phone,
                City = p?.City,
                Country = p?.Country,
                Headline = p?.Headline,
                Summary = p?.Summary,
                WorkAuthorization = p?.WorkAuthorization,
                Github = p?.Links?.Github,
                Linkedin = p?.Links?.Linkedin,
                Portfolio = p?.Links?.Portfolio,
                Website = p?.Links?.Website
            },
            Educations = eduRes.Value ?? [],
            Experiences = expRes.Value ?? [],
            Projects = projRes.Value ?? [],
            Skills = skillRes.Value ?? [],
            Documents = docRes.Value ?? [],
            AnswerBank = ansRes.Value ?? []
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveProfile(ProfileFormModel form, CancellationToken cancellationToken)
    {
        var profile = new Profile
        {
            UserId = CurrentUserId,
            FullName = form.FullName,
            Phone = form.Phone,
            City = form.City,
            Country = form.Country,
            Headline = form.Headline,
            Summary = form.Summary,
            WorkAuthorization = form.WorkAuthorization,
            Links = new ProfileLinks
            {
                Github = form.Github,
                Linkedin = form.Linkedin,
                Portfolio = form.Portfolio,
                Website = form.Website
            }
        };

        var res = await _facade.ProfileVault.SaveProfileAsync(profile, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Profile saved.");
        else SetErrorToast(res);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddEducation(EducationFormModel form, CancellationToken cancellationToken)
    {
        var entity = new ProfileEducation
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            Institution = form.Institution,
            Degree = form.Degree,
            FieldOfStudy = form.FieldOfStudy,
            StartDate = form.StartDate,
            EndDate = form.EndDate,
            Grade = form.Grade,
            Description = form.Description
        };

        var res = await _facade.ProfileVault.AddEducationAsync(entity, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Education added.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteEducation(Guid id, CancellationToken cancellationToken)
    {
        var res = await _facade.ProfileVault.DeleteEducationAsync(CurrentUserId, id, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Education removed.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddExperience(ExperienceFormModel form, CancellationToken cancellationToken)
    {
        var entity = new ProfileExperience
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            Company = form.Company,
            Title = form.Title,
            StartDate = form.StartDate,
            EndDate = form.EndDate,
            IsCurrent = form.IsCurrent,
            Description = form.Description
        };

        var res = await _facade.ProfileVault.AddExperienceAsync(entity, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Experience added.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteExperience(Guid id, CancellationToken cancellationToken)
    {
        var res = await _facade.ProfileVault.DeleteExperienceAsync(CurrentUserId, id, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Experience removed.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddProject(ProjectFormModel form, CancellationToken cancellationToken)
    {
        var entity = new ProfileProject
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            Name = form.Name,
            Url = form.Url,
            Description = form.Description,
            Technologies = UiFormatters.SplitCsv(form.TechnologiesCsv)
        };

        var res = await _facade.ProfileVault.AddProjectAsync(entity, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Project added.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProject(Guid id, CancellationToken cancellationToken)
    {
        var res = await _facade.ProfileVault.DeleteProjectAsync(CurrentUserId, id, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Project removed.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSkill(SkillFormModel form, CancellationToken cancellationToken)
    {
        var entity = new ProfileSkill
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            Name = form.Name,
            Category = form.Category,
            Level = form.Level
        };

        var res = await _facade.ProfileVault.AddSkillAsync(entity, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Skill added.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSkill(Guid id, CancellationToken cancellationToken)
    {
        var res = await _facade.ProfileVault.DeleteSkillAsync(CurrentUserId, id, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Skill removed.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadDocument(DocumentUploadFormModel form, CancellationToken cancellationToken)
    {
        if (form.File is null || form.File.Length == 0)
        {
            SetErrorToast("Please choose a non-empty file to upload.");
            return RedirectToAction(nameof(Index));
        }

        var stored = await _storage.SaveAsync(CurrentUserId, form.File, cancellationToken);
        var doc = new Document
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            Kind = form.Kind,
            Label = form.Label,
            Tags = UiFormatters.SplitCsv(form.TagsCsv),
            FileName = stored.FileName,
            ContentType = stored.ContentType,
            SizeBytes = stored.SizeBytes,
            Sha256 = stored.Sha256Hex,
            StorageKey = stored.StorageKey,
            IsDefault = form.IsDefault
        };

        var res = await _facade.ProfileVault.RegisterDocumentAsync(doc, cancellationToken);
        if (res.IsSuccess)
        {
            SetSuccessToast($"Document '{doc.Label}' uploaded to vault.");
        }
        else
        {
            _storage.TryDelete(stored.StorageKey);
            SetErrorToast(res);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetDefaultDocument(Guid id, CancellationToken cancellationToken)
    {
        var res = await _facade.ProfileVault.SetDefaultDocumentAsync(CurrentUserId, id, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Default document updated.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDocument(Guid id, CancellationToken cancellationToken)
    {
        var res = await _facade.ProfileVault.DeleteDocumentAsync(CurrentUserId, id, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Document archived.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> DownloadDocument(Guid id, CancellationToken cancellationToken)
    {
        var docs = await _facade.ProfileVault.GetDocumentsAsync(CurrentUserId, cancellationToken: cancellationToken);
        var doc = docs.Value?.FirstOrDefault(d => d.Id == id);
        if (doc is null) return NotFound();

        var path = _storage.ResolvePhysicalPath(doc.StorageKey);
        if (path is null) return NotFound();

        return PhysicalFile(path, doc.ContentType, doc.FileName);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveAnswer(AnswerBankFormModel form, CancellationToken cancellationToken)
    {
        var item = new AnswerBankItem
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            QuestionKey = form.QuestionKey,
            QuestionText = form.QuestionText,
            AnswerText = form.AnswerText,
            Category = form.Category
        };

        var res = await _facade.ProfileVault.SaveAnswerBankItemAsync(item, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Answer bank item saved.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAnswer(Guid id, CancellationToken cancellationToken)
    {
        var res = await _facade.ProfileVault.DeleteAnswerBankItemAsync(CurrentUserId, id, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Answer bank item deleted.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }
}
