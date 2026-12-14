using JP.DataAccess.Interface;
using JP.Entities.Enums;
using JP.Entities.Profiles;
using JP.Facade.Common;
using JP.Facade.Interface;

namespace JP.Facade.Implementation;

public sealed class ProfileVaultFacade : IProfileVaultFacade
{
    private const long MaxDocumentBytes = 25 * 1024 * 1024; // 25 MB
    private readonly IUnitOfWork _uow;

    public ProfileVaultFacade(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<FacadeResult<Profile?>> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            return FacadeResult<Profile?>.Failure(FacadeErrorCode.ValidationFailed, "UserId is required.");

        var profile = await _uow.ProfileVault.GetProfileAsync(userId, cancellationToken);
        return FacadeResult<Profile?>.Success(profile);
    }

    public async Task<FacadeResult<Profile>> SaveProfileAsync(Profile profile, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(profile.UserId, nameof(profile.UserId))
            .Required(profile.FullName, nameof(profile.FullName), 200)
            .MaxLength(profile.Phone, nameof(profile.Phone), 50)
            .MaxLength(profile.City, nameof(profile.City), 120)
            .MaxLength(profile.Country, nameof(profile.Country), 120)
            .MaxLength(profile.Headline, nameof(profile.Headline), 300)
            .MaxLength(profile.WorkAuthorization, nameof(profile.WorkAuthorization), 200)
            .ValidHttpUrl(profile.Links?.Github, "Links.Github")
            .ValidHttpUrl(profile.Links?.Linkedin, "Links.Linkedin")
            .ValidHttpUrl(profile.Links?.Portfolio, "Links.Portfolio")
            .ValidHttpUrl(profile.Links?.Website, "Links.Website");

        if (v.HasErrors)
            return v.ToResult(profile);

        await _uow.ProfileVault.UpsertProfileAsync(profile, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<Profile>.Success(profile);
    }

    public async Task<FacadeResult<IReadOnlyList<ProfileEducation>>> GetEducationsAsync(Guid userId, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<ProfileEducation>>.Success(await _uow.ProfileVault.GetEducationsAsync(userId, cancellationToken));

    public async Task<FacadeResult<ProfileEducation>> AddEducationAsync(ProfileEducation education, CancellationToken cancellationToken = default)
    {
        var v = ValidateEducation(education);
        if (v.HasErrors)
            return v.ToResult(education);

        await _uow.ProfileVault.AddEducationAsync(education, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<ProfileEducation>.Success(education);
    }

    public async Task<FacadeResult<ProfileEducation>> UpdateEducationAsync(ProfileEducation education, CancellationToken cancellationToken = default)
    {
        var v = ValidateEducation(education).NotEmpty(education.Id, nameof(education.Id));
        if (v.HasErrors)
            return v.ToResult(education);

        var existing = (await _uow.ProfileVault.GetEducationsAsync(education.UserId, cancellationToken))
            .FirstOrDefault(e => e.Id == education.Id);
        if (existing is null)
            return FacadeResult<ProfileEducation>.Failure(FacadeErrorCode.NotFound, "Education record not found.");

        _uow.ProfileVault.UpdateEducation(education);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<ProfileEducation>.Success(education);
    }

    public async Task<FacadeResult> DeleteEducationAsync(Guid userId, Guid educationId, CancellationToken cancellationToken = default)
    {
        var existing = (await _uow.ProfileVault.GetEducationsAsync(userId, cancellationToken))
            .FirstOrDefault(e => e.Id == educationId);
        if (existing is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Education record not found.");

        _uow.ProfileVault.RemoveEducation(existing);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<IReadOnlyList<ProfileExperience>>> GetExperiencesAsync(Guid userId, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<ProfileExperience>>.Success(await _uow.ProfileVault.GetExperiencesAsync(userId, cancellationToken));

    public async Task<FacadeResult<ProfileExperience>> AddExperienceAsync(ProfileExperience experience, CancellationToken cancellationToken = default)
    {
        var v = ValidateExperience(experience);
        if (v.HasErrors)
            return v.ToResult(experience);

        await _uow.ProfileVault.AddExperienceAsync(experience, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<ProfileExperience>.Success(experience);
    }

    public async Task<FacadeResult<ProfileExperience>> UpdateExperienceAsync(ProfileExperience experience, CancellationToken cancellationToken = default)
    {
        var v = ValidateExperience(experience).NotEmpty(experience.Id, nameof(experience.Id));
        if (v.HasErrors)
            return v.ToResult(experience);

        var existing = (await _uow.ProfileVault.GetExperiencesAsync(experience.UserId, cancellationToken))
            .FirstOrDefault(e => e.Id == experience.Id);
        if (existing is null)
            return FacadeResult<ProfileExperience>.Failure(FacadeErrorCode.NotFound, "Experience record not found.");

        _uow.ProfileVault.UpdateExperience(experience);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<ProfileExperience>.Success(experience);
    }

    public async Task<FacadeResult> DeleteExperienceAsync(Guid userId, Guid experienceId, CancellationToken cancellationToken = default)
    {
        var existing = (await _uow.ProfileVault.GetExperiencesAsync(userId, cancellationToken))
            .FirstOrDefault(e => e.Id == experienceId);
        if (existing is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Experience record not found.");

        _uow.ProfileVault.RemoveExperience(existing);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<IReadOnlyList<ProfileProject>>> GetProjectsAsync(Guid userId, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<ProfileProject>>.Success(await _uow.ProfileVault.GetProjectsAsync(userId, cancellationToken));

    public async Task<FacadeResult<ProfileProject>> AddProjectAsync(ProfileProject project, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(project.UserId, nameof(project.UserId))
            .Required(project.Name, nameof(project.Name), 200)
            .ValidHttpUrl(project.Url, nameof(project.Url));

        if (v.HasErrors)
            return v.ToResult(project);

        await _uow.ProfileVault.AddProjectAsync(project, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<ProfileProject>.Success(project);
    }

    public async Task<FacadeResult<ProfileProject>> UpdateProjectAsync(ProfileProject project, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(project.Id, nameof(project.Id))
            .NotEmpty(project.UserId, nameof(project.UserId))
            .Required(project.Name, nameof(project.Name), 200)
            .ValidHttpUrl(project.Url, nameof(project.Url));

        if (v.HasErrors)
            return v.ToResult(project);

        var existing = (await _uow.ProfileVault.GetProjectsAsync(project.UserId, cancellationToken))
            .FirstOrDefault(p => p.Id == project.Id);
        if (existing is null)
            return FacadeResult<ProfileProject>.Failure(FacadeErrorCode.NotFound, "Project record not found.");

        _uow.ProfileVault.UpdateProject(project);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<ProfileProject>.Success(project);
    }

    public async Task<FacadeResult> DeleteProjectAsync(Guid userId, Guid projectId, CancellationToken cancellationToken = default)
    {
        var existing = (await _uow.ProfileVault.GetProjectsAsync(userId, cancellationToken))
            .FirstOrDefault(p => p.Id == projectId);
        if (existing is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Project record not found.");

        _uow.ProfileVault.RemoveProject(existing);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<IReadOnlyList<ProfileSkill>>> GetSkillsAsync(Guid userId, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<ProfileSkill>>.Success(await _uow.ProfileVault.GetSkillsAsync(userId, cancellationToken));

    public async Task<FacadeResult<ProfileSkill>> AddSkillAsync(ProfileSkill skill, CancellationToken cancellationToken = default)
    {
        var v = ValidateSkill(skill);
        if (v.HasErrors)
            return v.ToResult(skill);

        skill.Name = skill.Name.Trim();
        var duplicate = await _uow.ProfileVault.GetSkillByNameAsync(skill.UserId, skill.Name, cancellationToken);
        if (duplicate is not null)
            return FacadeResult<ProfileSkill>.Failure(FacadeErrorCode.Duplicate, $"Skill '{skill.Name}' already exists in your profile.");

        await _uow.ProfileVault.AddSkillAsync(skill, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<ProfileSkill>.Success(skill);
    }

    public async Task<FacadeResult<ProfileSkill>> UpdateSkillAsync(ProfileSkill skill, CancellationToken cancellationToken = default)
    {
        var v = ValidateSkill(skill).NotEmpty(skill.Id, nameof(skill.Id));
        if (v.HasErrors)
            return v.ToResult(skill);

        skill.Name = skill.Name.Trim();
        var duplicate = await _uow.ProfileVault.GetSkillByNameAsync(skill.UserId, skill.Name, cancellationToken);
        if (duplicate is not null && duplicate.Id != skill.Id)
            return FacadeResult<ProfileSkill>.Failure(FacadeErrorCode.Duplicate, $"Another skill named '{skill.Name}' already exists.");

        _uow.ProfileVault.UpdateSkill(skill);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<ProfileSkill>.Success(skill);
    }

    public async Task<FacadeResult> DeleteSkillAsync(Guid userId, Guid skillId, CancellationToken cancellationToken = default)
    {
        var existing = (await _uow.ProfileVault.GetSkillsAsync(userId, cancellationToken))
            .FirstOrDefault(s => s.Id == skillId);
        if (existing is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Skill record not found.");

        _uow.ProfileVault.RemoveSkill(existing);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<IReadOnlyList<Document>>> GetDocumentsAsync(Guid userId, DocumentKind? kind = null, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<Document>>.Success(await _uow.ProfileVault.GetDocumentsAsync(userId, kind, cancellationToken));

    public async Task<FacadeResult<Document>> RegisterDocumentAsync(Document document, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(document.UserId, nameof(document.UserId))
            .Required(document.Label, nameof(document.Label), 200)
            .Required(document.FileName, nameof(document.FileName), 255)
            .Required(document.ContentType, nameof(document.ContentType), 150)
            .Required(document.StorageKey, nameof(document.StorageKey), 512)
            .ValidSha256(document.Sha256, nameof(document.Sha256));

        if (document.SizeBytes <= 0 || document.SizeBytes > MaxDocumentBytes)
            v.AddError(nameof(document.SizeBytes), $"Document size must be between 1 byte and {MaxDocumentBytes} bytes.");

        if (v.HasErrors)
            return v.ToResult(document);

        document.Sha256 = document.Sha256.ToLowerInvariant();
        var duplicate = await _uow.ProfileVault.FindDocumentByHashAsync(document.UserId, document.Sha256, cancellationToken);
        if (duplicate is not null)
            return FacadeResult<Document>.Failure(FacadeErrorCode.Duplicate, $"An identical file ('{duplicate.Label}') is already stored in your vault.");

        var currentDefault = await _uow.ProfileVault.GetDefaultDocumentAsync(document.UserId, document.Kind, cancellationToken);
        var makeDefault = document.IsDefault || currentDefault is null;
        document.IsDefault = false;

        await _uow.ProfileVault.AddDocumentAsync(document, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        if (makeDefault)
        {
            await _uow.ProfileVault.SetDefaultDocumentAsync(document.UserId, document.Id, document.Kind, cancellationToken);
            document.IsDefault = true;
        }

        return FacadeResult<Document>.Success(document);
    }

    public async Task<FacadeResult> SetDefaultDocumentAsync(Guid userId, Guid documentId, CancellationToken cancellationToken = default)
    {
        var doc = await _uow.ProfileVault.GetDocumentByIdAsync(userId, documentId, cancellationToken);
        if (doc is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Document was not found.");

        await _uow.ProfileVault.SetDefaultDocumentAsync(userId, documentId, doc.Kind, cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult> DeleteDocumentAsync(Guid userId, Guid documentId, CancellationToken cancellationToken = default)
    {
        var doc = await _uow.ProfileVault.GetDocumentByIdAsync(userId, documentId, cancellationToken);
        if (doc is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Document was not found.");

        await _uow.ProfileVault.SoftDeleteDocumentAsync(userId, documentId, DateTimeOffset.UtcNow, cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<IReadOnlyList<AnswerBankItem>>> GetAnswerBankAsync(Guid userId, string? category = null, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<AnswerBankItem>>.Success(await _uow.ProfileVault.GetAnswerBankAsync(userId, category, cancellationToken));

    public async Task<FacadeResult<AnswerBankItem>> SaveAnswerBankItemAsync(AnswerBankItem item, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(item.UserId, nameof(item.UserId))
            .Required(item.QuestionKey, nameof(item.QuestionKey), 150)
            .Required(item.QuestionText, nameof(item.QuestionText))
            .Required(item.AnswerText, nameof(item.AnswerText))
            .MaxLength(item.Category, nameof(item.Category), 100);

        if (v.HasErrors)
            return v.ToResult(item);

        item.QuestionKey = item.QuestionKey.Trim().ToLowerInvariant();
        await _uow.ProfileVault.UpsertAnswerBankItemAsync(item, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<AnswerBankItem>.Success(item);
    }

    public async Task<FacadeResult> DeleteAnswerBankItemAsync(Guid userId, Guid itemId, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty || itemId == Guid.Empty)
            return FacadeResult.Failure(FacadeErrorCode.ValidationFailed, "UserId and ItemId are required.");

        await _uow.ProfileVault.RemoveAnswerBankItemAsync(userId, itemId, cancellationToken);
        return FacadeResult.Success();
    }

    private static ValidationCollector ValidateEducation(ProfileEducation edu)
    {
        var v = new ValidationCollector()
            .NotEmpty(edu.UserId, nameof(edu.UserId))
            .Required(edu.Institution, nameof(edu.Institution), 250)
            .Required(edu.Degree, nameof(edu.Degree), 200)
            .MaxLength(edu.FieldOfStudy, nameof(edu.FieldOfStudy), 200)
            .MaxLength(edu.Grade, nameof(edu.Grade), 50);

        if (edu.StartDate.HasValue && edu.EndDate.HasValue && edu.EndDate.Value < edu.StartDate.Value)
            v.AddError(nameof(edu.EndDate), "EndDate cannot be earlier than StartDate.");

        return v;
    }

    private static ValidationCollector ValidateExperience(ProfileExperience exp)
    {
        var v = new ValidationCollector()
            .NotEmpty(exp.UserId, nameof(exp.UserId))
            .Required(exp.Company, nameof(exp.Company), 250)
            .Required(exp.Title, nameof(exp.Title), 200);

        if (exp.StartDate.HasValue && exp.EndDate.HasValue && exp.EndDate.Value < exp.StartDate.Value)
            v.AddError(nameof(exp.EndDate), "EndDate cannot be earlier than StartDate.");

        if (exp.IsCurrent && exp.EndDate.HasValue)
            v.AddError(nameof(exp.EndDate), "Current experience cannot have an EndDate.");

        return v;
    }

    private static ValidationCollector ValidateSkill(ProfileSkill skill)
    {
        var v = new ValidationCollector()
            .NotEmpty(skill.UserId, nameof(skill.UserId))
            .Required(skill.Name, nameof(skill.Name), 120)
            .MaxLength(skill.Category, nameof(skill.Category), 100);

        if (skill.Level.HasValue)
            v.Range(skill.Level.Value, 1, 5, nameof(skill.Level));

        return v;
    }
}
