using JP.Entities.Enums;
using JP.Entities.Profiles;
using JP.Facade.Common;

namespace JP.Facade.Interface;

public interface IProfileVaultFacade
{
    Task<FacadeResult<Profile?>> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult<Profile>> SaveProfileAsync(Profile profile, CancellationToken cancellationToken = default);

    Task<FacadeResult<IReadOnlyList<ProfileEducation>>> GetEducationsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult<ProfileEducation>> AddEducationAsync(ProfileEducation education, CancellationToken cancellationToken = default);
    Task<FacadeResult<ProfileEducation>> UpdateEducationAsync(ProfileEducation education, CancellationToken cancellationToken = default);
    Task<FacadeResult> DeleteEducationAsync(Guid userId, Guid educationId, CancellationToken cancellationToken = default);

    Task<FacadeResult<IReadOnlyList<ProfileExperience>>> GetExperiencesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult<ProfileExperience>> AddExperienceAsync(ProfileExperience experience, CancellationToken cancellationToken = default);
    Task<FacadeResult<ProfileExperience>> UpdateExperienceAsync(ProfileExperience experience, CancellationToken cancellationToken = default);
    Task<FacadeResult> DeleteExperienceAsync(Guid userId, Guid experienceId, CancellationToken cancellationToken = default);

    Task<FacadeResult<IReadOnlyList<ProfileProject>>> GetProjectsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult<ProfileProject>> AddProjectAsync(ProfileProject project, CancellationToken cancellationToken = default);
    Task<FacadeResult<ProfileProject>> UpdateProjectAsync(ProfileProject project, CancellationToken cancellationToken = default);
    Task<FacadeResult> DeleteProjectAsync(Guid userId, Guid projectId, CancellationToken cancellationToken = default);

    Task<FacadeResult<IReadOnlyList<ProfileSkill>>> GetSkillsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult<ProfileSkill>> AddSkillAsync(ProfileSkill skill, CancellationToken cancellationToken = default);
    Task<FacadeResult<ProfileSkill>> UpdateSkillAsync(ProfileSkill skill, CancellationToken cancellationToken = default);
    Task<FacadeResult> DeleteSkillAsync(Guid userId, Guid skillId, CancellationToken cancellationToken = default);

    Task<FacadeResult<IReadOnlyList<Document>>> GetDocumentsAsync(Guid userId, DocumentKind? kind = null, CancellationToken cancellationToken = default);
    Task<FacadeResult<Document>> RegisterDocumentAsync(Document document, CancellationToken cancellationToken = default);
    Task<FacadeResult> SetDefaultDocumentAsync(Guid userId, Guid documentId, CancellationToken cancellationToken = default);
    Task<FacadeResult> DeleteDocumentAsync(Guid userId, Guid documentId, CancellationToken cancellationToken = default);

    Task<FacadeResult<IReadOnlyList<AnswerBankItem>>> GetAnswerBankAsync(Guid userId, string? category = null, CancellationToken cancellationToken = default);
    Task<FacadeResult<AnswerBankItem>> SaveAnswerBankItemAsync(AnswerBankItem item, CancellationToken cancellationToken = default);
    Task<FacadeResult> DeleteAnswerBankItemAsync(Guid userId, Guid itemId, CancellationToken cancellationToken = default);
}
