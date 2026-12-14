using System.ComponentModel.DataAnnotations;

namespace JP.Web.UI.Models;

public sealed class CvUploadViewModel
{
    [Required]
    public IFormFile? File { get; set; }
}

public sealed class CvImportReviewViewModel
{
    public Guid DocumentId { get; set; }
    public CvPersonalInformationReview PersonalInformation { get; set; } = new();
    public List<CvEducationReview> Education { get; set; } = [];
    public List<CvExperienceReview> Experience { get; set; } = [];
    public List<CvProjectReview> Projects { get; set; } = [];
    public List<CvSkillReview> Skills { get; set; } = [];
}

public sealed class CvPersonalInformationReview
{
    public string? FullName { get; set; }
    public string? CvEmail { get; set; }
    public string? Phone { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? Headline { get; set; }
    public string? Summary { get; set; }
    public string? Linkedin { get; set; }
    public string? Github { get; set; }
    public string? Portfolio { get; set; }
    public string? Website { get; set; }
}

public sealed class CvEducationReview
{
    public string? Institution { get; set; }
    public string? Degree { get; set; }
    public string? FieldOfStudy { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public string? Grade { get; set; }
    public string? Description { get; set; }
}

public sealed class CvExperienceReview
{
    public string? Company { get; set; }
    public string? Title { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public bool IsCurrent { get; set; }
    public string? Description { get; set; }
}

public sealed class CvProjectReview
{
    public string? Name { get; set; }
    public string? Url { get; set; }
    public string? Description { get; set; }
    public string? TechnologiesCsv { get; set; }
}

public sealed class CvSkillReview
{
    public string? Name { get; set; }
    public string? Category { get; set; }
}
