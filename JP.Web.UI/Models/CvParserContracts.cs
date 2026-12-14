using System.Text.Json.Serialization;

namespace JP.Web.UI.Models;

public sealed class CvParserResponse
{
    [JsonPropertyName("personal_information")]
    public CvParserPersonalInformation PersonalInformation { get; set; } = new();

    [JsonPropertyName("education")]
    public List<CvParserEducation> Education { get; set; } = [];

    [JsonPropertyName("experience")]
    public List<CvParserExperience> Experience { get; set; } = [];

    [JsonPropertyName("projects")]
    public List<CvParserProject> Projects { get; set; } = [];

    [JsonPropertyName("skills")]
    public List<CvParserSkill> Skills { get; set; } = [];
}

public sealed class CvParserPersonalInformation
{
    [JsonPropertyName("full_name")] public string? FullName { get; set; }
    [JsonPropertyName("email")] public string? Email { get; set; }
    [JsonPropertyName("phone")] public string? Phone { get; set; }
    [JsonPropertyName("city")] public string? City { get; set; }
    [JsonPropertyName("country")] public string? Country { get; set; }
    [JsonPropertyName("headline")] public string? Headline { get; set; }
    [JsonPropertyName("summary")] public string? Summary { get; set; }
    [JsonPropertyName("linkedin")] public string? Linkedin { get; set; }
    [JsonPropertyName("github")] public string? Github { get; set; }
    [JsonPropertyName("portfolio")] public string? Portfolio { get; set; }
    [JsonPropertyName("website")] public string? Website { get; set; }
}

public sealed class CvParserEducation
{
    [JsonPropertyName("institution")] public string? Institution { get; set; }
    [JsonPropertyName("degree")] public string? Degree { get; set; }
    [JsonPropertyName("field_of_study")] public string? FieldOfStudy { get; set; }
    [JsonPropertyName("start_date")] public string? StartDate { get; set; }
    [JsonPropertyName("end_date")] public string? EndDate { get; set; }
    [JsonPropertyName("grade")] public string? Grade { get; set; }
    [JsonPropertyName("description")] public string? Description { get; set; }
}

public sealed class CvParserExperience
{
    [JsonPropertyName("company")] public string? Company { get; set; }
    [JsonPropertyName("title")] public string? Title { get; set; }
    [JsonPropertyName("start_date")] public string? StartDate { get; set; }
    [JsonPropertyName("end_date")] public string? EndDate { get; set; }
    [JsonPropertyName("is_current")] public bool IsCurrent { get; set; }
    [JsonPropertyName("description")] public string? Description { get; set; }
}

public sealed class CvParserProject
{
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("url")] public string? Url { get; set; }
    [JsonPropertyName("description")] public string? Description { get; set; }
    [JsonPropertyName("technologies")] public List<string> Technologies { get; set; } = [];
}

public sealed class CvParserSkill
{
    [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
    [JsonPropertyName("category")] public string? Category { get; set; }
}
