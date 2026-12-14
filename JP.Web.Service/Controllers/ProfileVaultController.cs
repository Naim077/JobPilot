using JP.Entities.Enums;
using JP.Entities.Identity;
using JP.Entities.Profiles;
using JP.Facade.Interface;
using JP.Web.Service.Contracts;
using JP.Web.Service.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.Service.Controllers;

[Route("api/v1/profile-vault")]
public sealed class ProfileVaultController : ApiControllerBase
{
    private readonly IJobPilotFacade _facade;
    private readonly UserManager<AppUser> _userManager;

    public ProfileVaultController(IJobPilotFacade facade, UserManager<AppUser> userManager)
    {
        _facade = facade;
        _userManager = userManager;
    }

    [HttpGet("profile")]
    public async Task<ActionResult<Profile?>> GetProfile(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.ProfileVault.GetProfileAsync(CurrentUserId, cancellationToken));

    [HttpPut("profile")]
    public async Task<ActionResult<Profile>> SaveProfile([FromBody] Profile profile, CancellationToken cancellationToken)
    {
        profile.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.ProfileVault.SaveProfileAsync(profile, cancellationToken));
    }

    [HttpGet("educations")]
    public async Task<ActionResult<IReadOnlyList<ProfileEducation>>> GetEducations(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.ProfileVault.GetEducationsAsync(CurrentUserId, cancellationToken));

    [HttpPost("educations")]
    public async Task<ActionResult<ProfileEducation>> AddEducation([FromBody] ProfileEducation education, CancellationToken cancellationToken)
    {
        education.Id = education.Id == Guid.Empty ? Guid.CreateVersion7() : education.Id;
        education.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.ProfileVault.AddEducationAsync(education, cancellationToken));
    }

    [HttpPut("educations/{id:guid}")]
    public async Task<ActionResult<ProfileEducation>> UpdateEducation(Guid id, [FromBody] ProfileEducation education, CancellationToken cancellationToken)
    {
        education.Id = id;
        education.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.ProfileVault.UpdateEducationAsync(education, cancellationToken));
    }

    [HttpDelete("educations/{id:guid}")]
    public async Task<IActionResult> DeleteEducation(Guid id, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.ProfileVault.DeleteEducationAsync(CurrentUserId, id, cancellationToken));

    [HttpGet("experiences")]
    public async Task<ActionResult<IReadOnlyList<ProfileExperience>>> GetExperiences(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.ProfileVault.GetExperiencesAsync(CurrentUserId, cancellationToken));

    [HttpPost("experiences")]
    public async Task<ActionResult<ProfileExperience>> AddExperience([FromBody] ProfileExperience experience, CancellationToken cancellationToken)
    {
        experience.Id = experience.Id == Guid.Empty ? Guid.CreateVersion7() : experience.Id;
        experience.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.ProfileVault.AddExperienceAsync(experience, cancellationToken));
    }

    [HttpPut("experiences/{id:guid}")]
    public async Task<ActionResult<ProfileExperience>> UpdateExperience(Guid id, [FromBody] ProfileExperience experience, CancellationToken cancellationToken)
    {
        experience.Id = id;
        experience.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.ProfileVault.UpdateExperienceAsync(experience, cancellationToken));
    }

    [HttpDelete("experiences/{id:guid}")]
    public async Task<IActionResult> DeleteExperience(Guid id, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.ProfileVault.DeleteExperienceAsync(CurrentUserId, id, cancellationToken));

    [HttpGet("projects")]
    public async Task<ActionResult<IReadOnlyList<ProfileProject>>> GetProjects(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.ProfileVault.GetProjectsAsync(CurrentUserId, cancellationToken));

    [HttpPost("projects")]
    public async Task<ActionResult<ProfileProject>> AddProject([FromBody] ProfileProject project, CancellationToken cancellationToken)
    {
        project.Id = project.Id == Guid.Empty ? Guid.CreateVersion7() : project.Id;
        project.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.ProfileVault.AddProjectAsync(project, cancellationToken));
    }

    [HttpPut("projects/{id:guid}")]
    public async Task<ActionResult<ProfileProject>> UpdateProject(Guid id, [FromBody] ProfileProject project, CancellationToken cancellationToken)
    {
        project.Id = id;
        project.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.ProfileVault.UpdateProjectAsync(project, cancellationToken));
    }

    [HttpDelete("projects/{id:guid}")]
    public async Task<IActionResult> DeleteProject(Guid id, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.ProfileVault.DeleteProjectAsync(CurrentUserId, id, cancellationToken));

    [HttpGet("skills")]
    public async Task<ActionResult<IReadOnlyList<ProfileSkill>>> GetSkills(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.ProfileVault.GetSkillsAsync(CurrentUserId, cancellationToken));

    [HttpPost("skills")]
    public async Task<ActionResult<ProfileSkill>> AddSkill([FromBody] ProfileSkill skill, CancellationToken cancellationToken)
    {
        skill.Id = skill.Id == Guid.Empty ? Guid.CreateVersion7() : skill.Id;
        skill.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.ProfileVault.AddSkillAsync(skill, cancellationToken));
    }

    [HttpPut("skills/{id:guid}")]
    public async Task<ActionResult<ProfileSkill>> UpdateSkill(Guid id, [FromBody] ProfileSkill skill, CancellationToken cancellationToken)
    {
        skill.Id = id;
        skill.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.ProfileVault.UpdateSkillAsync(skill, cancellationToken));
    }

    [HttpDelete("skills/{id:guid}")]
    public async Task<IActionResult> DeleteSkill(Guid id, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.ProfileVault.DeleteSkillAsync(CurrentUserId, id, cancellationToken));

    [HttpGet("documents")]
    public async Task<ActionResult<IReadOnlyList<Document>>> GetDocuments([FromQuery] DocumentKind? kind, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.ProfileVault.GetDocumentsAsync(CurrentUserId, kind, cancellationToken));

    [HttpPost("documents")]
    public async Task<ActionResult<Document>> RegisterDocument([FromBody] Document document, CancellationToken cancellationToken)
    {
        document.Id = document.Id == Guid.Empty ? Guid.CreateVersion7() : document.Id;
        document.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.ProfileVault.RegisterDocumentAsync(document, cancellationToken));
    }

    [HttpPut("documents/{id:guid}/default")]
    public async Task<IActionResult> SetDefaultDocument(Guid id, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.ProfileVault.SetDefaultDocumentAsync(CurrentUserId, id, cancellationToken));

    [HttpDelete("documents/{id:guid}")]
    public async Task<IActionResult> DeleteDocument(Guid id, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.ProfileVault.DeleteDocumentAsync(CurrentUserId, id, cancellationToken));

    [HttpGet("answer-bank")]
    public async Task<ActionResult<IReadOnlyList<AnswerBankItem>>> GetAnswerBank([FromQuery] string? category, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.ProfileVault.GetAnswerBankAsync(CurrentUserId, category, cancellationToken));

    [HttpPut("answer-bank")]
    public async Task<ActionResult<AnswerBankItem>> SaveAnswerBankItem([FromBody] AnswerBankItem item, CancellationToken cancellationToken)
    {
        item.Id = item.Id == Guid.Empty ? Guid.CreateVersion7() : item.Id;
        item.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.ProfileVault.SaveAnswerBankItemAsync(item, cancellationToken));
    }

    [HttpDelete("answer-bank/{id:guid}")]
    public async Task<IActionResult> DeleteAnswerBankItem(Guid id, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.ProfileVault.DeleteAnswerBankItemAsync(CurrentUserId, id, cancellationToken));
    /// <summary>
    /// Supplies verified profile values to the JobPilot form-filling worker.
    /// It never uses an email address parsed from a CV; email comes from Identity.
    /// </summary>
    [HttpGet("autofill")]
    public async Task<ActionResult<ProfileAutofillResponse>> GetAutofillData(CancellationToken cancellationToken)
    {
        var profile = (await _facade.ProfileVault.GetProfileAsync(CurrentUserId, cancellationToken)).Value;
        var educations = (await _facade.ProfileVault.GetEducationsAsync(CurrentUserId, cancellationToken)).Value ?? [];
        var experiences = (await _facade.ProfileVault.GetExperiencesAsync(CurrentUserId, cancellationToken)).Value ?? [];
        var projects = (await _facade.ProfileVault.GetProjectsAsync(CurrentUserId, cancellationToken)).Value ?? [];
        var skills = (await _facade.ProfileVault.GetSkillsAsync(CurrentUserId, cancellationToken)).Value ?? [];
        var answers = (await _facade.ProfileVault.GetAnswerBankAsync(CurrentUserId, cancellationToken: cancellationToken)).Value ?? [];
        var identityUser = await _userManager.FindByIdAsync(CurrentUserId.ToString());

        var nameParts = (profile?.FullName ?? identityUser?.DisplayName ?? string.Empty)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var fullName = profile?.FullName ?? identityUser?.DisplayName;
        var fields = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
        {
            ["full_name"] = fullName,
            ["first_name"] = nameParts.FirstOrDefault(),
            ["last_name"] = nameParts.Length > 1 ? string.Join(' ', nameParts.Skip(1)) : null,
            ["email"] = identityUser?.Email,
            ["phone"] = profile?.Phone,
            ["city"] = profile?.City,
            ["country"] = profile?.Country,
            ["location"] = string.Join(", ", new[] { profile?.City, profile?.Country }.Where(x => !string.IsNullOrWhiteSpace(x))),
            ["headline"] = profile?.Headline,
            ["summary"] = profile?.Summary,
            ["linkedin"] = profile?.Links?.Linkedin,
            ["github"] = profile?.Links?.Github,
            ["portfolio"] = profile?.Links?.Portfolio,
            ["website"] = profile?.Links?.Website,
            ["skills"] = string.Join(", ", skills.Select(x => x.Name)),
            ["education"] = string.Join("; ", educations.Select(x =>
                string.Join(" - ", new[] { x.Degree, x.FieldOfStudy, x.Institution }.Where(v => !string.IsNullOrWhiteSpace(v))))),
            ["experience"] = string.Join("; ", experiences.Select(x =>
                string.Join(" - ", new[] { x.Title, x.Company }.Where(v => !string.IsNullOrWhiteSpace(v))))),
            ["projects"] = string.Join("; ", projects.Select(x => x.Name))
        };

        var answerBank = answers
            .GroupBy(x => x.QuestionKey, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Last().AnswerText, StringComparer.OrdinalIgnoreCase);

        return Ok(new ProfileAutofillResponse(fields, answerBank, skills.Select(x => x.Name).ToArray()));
    }

}
