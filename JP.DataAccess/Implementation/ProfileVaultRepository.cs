using JP.DataAccess.Interface;
using JP.Entities.Enums;
using JP.Entities.Profiles;
using Microsoft.EntityFrameworkCore;

namespace JP.DataAccess.Implementation;

/// <summary>
/// EF Core 10 implementation for Module B (Profile &amp; Document Vault).
/// </summary>
public sealed class ProfileVaultRepository : IProfileVaultRepository
{
    private readonly ApplicationDbContext _context;

    public ProfileVaultRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Profile?> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.Profiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

    public async Task UpsertProfileAsync(Profile profile, CancellationToken cancellationToken = default)
    {
        var existing = await _context.Profiles
            .FirstOrDefaultAsync(p => p.UserId == profile.UserId, cancellationToken);

        profile.UpdatedAt = DateTimeOffset.UtcNow;

        if (existing is null)
        {
            await _context.Profiles.AddAsync(profile, cancellationToken);
            return;
        }

        existing.FullName = profile.FullName;
        existing.Phone = profile.Phone;
        existing.City = profile.City;
        existing.Country = profile.Country;
        existing.Headline = profile.Headline;
        existing.Summary = profile.Summary;
        existing.Links = profile.Links;
        existing.WorkAuthorization = profile.WorkAuthorization;
        existing.UpdatedAt = profile.UpdatedAt;
    }

    public async Task<IReadOnlyList<ProfileEducation>> GetEducationsAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.ProfileEducations
            .AsNoTracking()
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.EndDate ?? DateOnly.MaxValue)
            .ThenByDescending(e => e.StartDate)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ProfileExperience>> GetExperiencesAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.ProfileExperiences
            .AsNoTracking()
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.IsCurrent)
            .ThenByDescending(e => e.EndDate ?? DateOnly.MaxValue)
            .ThenByDescending(e => e.StartDate)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ProfileProject>> GetProjectsAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.ProfileProjects
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ProfileSkill>> GetSkillsAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.ProfileSkills
            .AsNoTracking()
            .Where(s => s.UserId == userId)
            .OrderBy(s => s.Category)
            .ThenBy(s => s.Name)
            .ToListAsync(cancellationToken);

    public async Task AddEducationAsync(ProfileEducation education, CancellationToken cancellationToken = default)
        => await _context.ProfileEducations.AddAsync(education, cancellationToken);

    public void UpdateEducation(ProfileEducation education)
        => _context.ProfileEducations.Update(education);

    public void RemoveEducation(ProfileEducation education)
        => _context.ProfileEducations.Remove(education);

    public async Task AddExperienceAsync(ProfileExperience experience, CancellationToken cancellationToken = default)
        => await _context.ProfileExperiences.AddAsync(experience, cancellationToken);

    public void UpdateExperience(ProfileExperience experience)
        => _context.ProfileExperiences.Update(experience);

    public void RemoveExperience(ProfileExperience experience)
        => _context.ProfileExperiences.Remove(experience);

    public async Task AddProjectAsync(ProfileProject project, CancellationToken cancellationToken = default)
        => await _context.ProfileProjects.AddAsync(project, cancellationToken);

    public void UpdateProject(ProfileProject project)
        => _context.ProfileProjects.Update(project);

    public void RemoveProject(ProfileProject project)
        => _context.ProfileProjects.Remove(project);

    public async Task<ProfileSkill?> GetSkillByNameAsync(Guid userId, string skillName, CancellationToken cancellationToken = default)
    {
        var normalized = skillName.Trim().ToLowerInvariant();
        return await _context.ProfileSkills
            .FirstOrDefaultAsync(s => s.UserId == userId && s.Name.ToLower() == normalized, cancellationToken);
    }

    public async Task AddSkillAsync(ProfileSkill skill, CancellationToken cancellationToken = default)
        => await _context.ProfileSkills.AddAsync(skill, cancellationToken);

    public void UpdateSkill(ProfileSkill skill)
        => _context.ProfileSkills.Update(skill);

    public void RemoveSkill(ProfileSkill skill)
        => _context.ProfileSkills.Remove(skill);

    public async Task<Document?> GetDocumentByIdAsync(Guid userId, Guid documentId, CancellationToken cancellationToken = default)
        => await _context.Documents
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.UserId == userId && d.Id == documentId && d.DeletedAt == null, cancellationToken);

    public async Task<IReadOnlyList<Document>> GetDocumentsAsync(Guid userId, DocumentKind? kind = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Documents
            .AsNoTracking()
            .Where(d => d.UserId == userId && d.DeletedAt == null);

        if (kind.HasValue)
        {
            query = query.Where(d => d.Kind == kind.Value);
        }

        return await query
            .OrderByDescending(d => d.IsDefault)
            .ThenByDescending(d => d.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Document?> GetDefaultDocumentAsync(Guid userId, DocumentKind kind, CancellationToken cancellationToken = default)
        => await _context.Documents
            .AsNoTracking()
            .FirstOrDefaultAsync(
                d => d.UserId == userId && d.Kind == kind && d.IsDefault && d.DeletedAt == null,
                cancellationToken);

    public async Task<Document?> FindDocumentByHashAsync(Guid userId, string sha256, CancellationToken cancellationToken = default)
        => await _context.Documents
            .AsNoTracking()
            .FirstOrDefaultAsync(
                d => d.UserId == userId && d.Sha256 == sha256 && d.DeletedAt == null,
                cancellationToken);

    public async Task AddDocumentAsync(Document document, CancellationToken cancellationToken = default)
        => await _context.Documents.AddAsync(document, cancellationToken);

    public async Task SetDefaultDocumentAsync(Guid userId, Guid documentId, DocumentKind kind, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = _context.Database.CurrentTransaction is null;
        await using var transaction = ownsTransaction
            ? await _context.Database.BeginTransactionAsync(cancellationToken)
            : null;

        await _context.Documents
            .Where(d => d.UserId == userId && d.Kind == kind && d.IsDefault && d.DeletedAt == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(d => d.IsDefault, false),
                cancellationToken);

        await _context.Documents
            .Where(d => d.UserId == userId && d.Id == documentId && d.Kind == kind && d.DeletedAt == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(d => d.IsDefault, true),
                cancellationToken);

        if (transaction is not null)
        {
            await transaction.CommitAsync(cancellationToken);
        }
    }

    public async Task SoftDeleteDocumentAsync(Guid userId, Guid documentId, DateTimeOffset deletedAt, CancellationToken cancellationToken = default)
    {
        await _context.Documents
            .Where(d => d.UserId == userId && d.Id == documentId && d.DeletedAt == null)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(d => d.IsDefault, false)
                    .SetProperty(d => d.DeletedAt, deletedAt),
                cancellationToken);
    }

    public async Task<IReadOnlyList<AnswerBankItem>> GetAnswerBankAsync(Guid userId, string? category = null, CancellationToken cancellationToken = default)
    {
        var query = _context.AnswerBankItems
            .AsNoTracking()
            .Where(a => a.UserId == userId);

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(a => a.Category == category);
        }

        return await query
            .OrderBy(a => a.Category)
            .ThenBy(a => a.QuestionKey)
            .ToListAsync(cancellationToken);
    }

    public async Task<AnswerBankItem?> GetAnswerByKeyAsync(Guid userId, string questionKey, CancellationToken cancellationToken = default)
        => await _context.AnswerBankItems
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.UserId == userId && a.QuestionKey == questionKey, cancellationToken);

    public async Task UpsertAnswerBankItemAsync(AnswerBankItem item, CancellationToken cancellationToken = default)
    {
        var existing = await _context.AnswerBankItems
            .FirstOrDefaultAsync(a => a.UserId == item.UserId && a.QuestionKey == item.QuestionKey, cancellationToken);

        item.UpdatedAt = DateTimeOffset.UtcNow;

        if (existing is null)
        {
            await _context.AnswerBankItems.AddAsync(item, cancellationToken);
            return;
        }

        existing.QuestionText = item.QuestionText;
        existing.AnswerText = item.AnswerText;
        existing.Category = item.Category;
        existing.UpdatedAt = item.UpdatedAt;
    }

    public async Task RemoveAnswerBankItemAsync(Guid userId, Guid itemId, CancellationToken cancellationToken = default)
    {
        await _context.AnswerBankItems
            .Where(a => a.UserId == userId && a.Id == itemId)
            .ExecuteDeleteAsync(cancellationToken);
    }
}
