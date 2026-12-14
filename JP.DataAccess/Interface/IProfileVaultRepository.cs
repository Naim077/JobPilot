using JP.Entities.Enums;
using JP.Entities.Profiles;

namespace JP.DataAccess.Interface;

/// <summary>
/// Module B (Profile & Vault): Manages user profile, structured CV sections, encrypted document metadata, and answer bank.
/// </summary>
public interface IProfileVaultRepository
{
    // Profile core
    Task<Profile?> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default);
    Task UpsertProfileAsync(Profile profile, CancellationToken cancellationToken = default);

    // Structured profile sections (used for LLM grounding & form mapping)
    Task<IReadOnlyList<ProfileEducation>> GetEducationsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProfileExperience>> GetExperiencesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProfileProject>> GetProjectsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProfileSkill>> GetSkillsAsync(Guid userId, CancellationToken cancellationToken = default);

    Task AddEducationAsync(ProfileEducation education, CancellationToken cancellationToken = default);
    void UpdateEducation(ProfileEducation education);
    void RemoveEducation(ProfileEducation education);

    Task AddExperienceAsync(ProfileExperience experience, CancellationToken cancellationToken = default);
    void UpdateExperience(ProfileExperience experience);
    void RemoveExperience(ProfileExperience experience);

    Task AddProjectAsync(ProfileProject project, CancellationToken cancellationToken = default);
    void UpdateProject(ProfileProject project);
    void RemoveProject(ProfileProject project);

    Task<ProfileSkill?> GetSkillByNameAsync(Guid userId, string skillName, CancellationToken cancellationToken = default);
    Task AddSkillAsync(ProfileSkill skill, CancellationToken cancellationToken = default);
    void UpdateSkill(ProfileSkill skill);
    void RemoveSkill(ProfileSkill skill);

    // Document vault (CV variants, cover letters, transcripts, certificates)
    Task<Document?> GetDocumentByIdAsync(Guid userId, Guid documentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Document>> GetDocumentsAsync(Guid userId, DocumentKind? kind = null, CancellationToken cancellationToken = default);
    Task<Document?> GetDefaultDocumentAsync(Guid userId, DocumentKind kind, CancellationToken cancellationToken = default);
    Task<Document?> FindDocumentByHashAsync(Guid userId, string sha256, CancellationToken cancellationToken = default);
    Task AddDocumentAsync(Document document, CancellationToken cancellationToken = default);

    /// <summary>
    /// Atomically unsets the previous default for the given kind and marks the target document as default.
    /// </summary>
    Task SetDefaultDocumentAsync(Guid userId, Guid documentId, DocumentKind kind, CancellationToken cancellationToken = default);
    Task SoftDeleteDocumentAsync(Guid userId, Guid documentId, DateTimeOffset deletedAt, CancellationToken cancellationToken = default);

    // Answer bank (common web-form questions)
    Task<IReadOnlyList<AnswerBankItem>> GetAnswerBankAsync(Guid userId, string? category = null, CancellationToken cancellationToken = default);
    Task<AnswerBankItem?> GetAnswerByKeyAsync(Guid userId, string questionKey, CancellationToken cancellationToken = default);
    Task UpsertAnswerBankItemAsync(AnswerBankItem item, CancellationToken cancellationToken = default);
    Task RemoveAnswerBankItemAsync(Guid userId, Guid itemId, CancellationToken cancellationToken = default);
}
