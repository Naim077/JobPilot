using System.ComponentModel.DataAnnotations;
using JP.Entities.Enums;
using JP.Entities.Profiles;

namespace JP.Web.UI.Models;

public sealed class ProfileVaultIndexViewModel
{
    public ProfileFormModel ProfileForm { get; set; } = new();
    public IReadOnlyList<ProfileEducation> Educations { get; set; } = [];
    public IReadOnlyList<ProfileExperience> Experiences { get; set; } = [];
    public IReadOnlyList<ProfileProject> Projects { get; set; } = [];
    public IReadOnlyList<ProfileSkill> Skills { get; set; } = [];
    public IReadOnlyList<Document> Documents { get; set; } = [];
    public IReadOnlyList<AnswerBankItem> AnswerBank { get; set; } = [];
}

public sealed class ProfileFormModel
{
    [Required, StringLength(200)]
    public string FullName { get; set; } = string.Empty;
    [StringLength(50)]
    public string? Phone { get; set; }
    [StringLength(120)]
    public string? City { get; set; }
    [StringLength(120)]
    public string? Country { get; set; }
    [StringLength(300)]
    public string? Headline { get; set; }
    public string? Summary { get; set; }
    [StringLength(200)]
    public string? WorkAuthorization { get; set; }
    [Url]
    public string? Github { get; set; }
    [Url]
    public string? Linkedin { get; set; }
    [Url]
    public string? Portfolio { get; set; }
    [Url]
    public string? Website { get; set; }
}

public sealed class EducationFormModel
{
    public Guid? Id { get; set; }
    [Required, StringLength(250)]
    public string Institution { get; set; } = string.Empty;
    [Required, StringLength(200)]
    public string Degree { get; set; } = string.Empty;
    [StringLength(200)]
    public string? FieldOfStudy { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [StringLength(50)]
    public string? Grade { get; set; }
    public string? Description { get; set; }
}

public sealed class ExperienceFormModel
{
    public Guid? Id { get; set; }
    [Required, StringLength(250)]
    public string Company { get; set; } = string.Empty;
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool IsCurrent { get; set; }
    public string? Description { get; set; }
}

public sealed class ProjectFormModel
{
    public Guid? Id { get; set; }
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;
    [Url]
    public string? Url { get; set; }
    public string? Description { get; set; }
    public string? TechnologiesCsv { get; set; }
}

public sealed class SkillFormModel
{
    public Guid? Id { get; set; }
    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;
    [StringLength(100)]
    public string? Category { get; set; }
    [Range(1, 5)]
    public short? Level { get; set; }
}

public sealed class DocumentUploadFormModel
{
    [Required]
    public DocumentKind Kind { get; set; } = DocumentKind.Cv;
    [Required, StringLength(200)]
    public string Label { get; set; } = string.Empty;
    public string? TagsCsv { get; set; }
    public bool IsDefault { get; set; }
    [Required]
    public IFormFile? File { get; set; }
}

public sealed class AnswerBankFormModel
{
    [Required, StringLength(150)]
    public string QuestionKey { get; set; } = string.Empty;
    [Required]
    public string QuestionText { get; set; } = string.Empty;
    [Required]
    public string AnswerText { get; set; } = string.Empty;
    [StringLength(100)]
    public string? Category { get; set; }
}
