from pydantic import BaseModel, ConfigDict, Field


class PersonalInformation(BaseModel):
    model_config = ConfigDict(extra="ignore")

    full_name: str | None = Field(default=None, description="Full name exactly as written in the CV.")
    email: str | None = Field(default=None, description="Email address explicitly written in the CV.")
    phone: str | None = Field(default=None, description="Phone number exactly as written in the CV.")
    city: str | None = Field(default=None, description="City explicitly written in the CV.")
    country: str | None = Field(default=None, description="Country explicitly written in the CV.")
    headline: str | None = Field(default=None, description="Professional title or headline, only when present.")
    summary: str | None = Field(default=None, description="Professional summary/profile statement, only when present.")
    linkedin: str | None = Field(default=None, description="LinkedIn URL, only when present.")
    github: str | None = Field(default=None, description="GitHub URL, only when present.")
    portfolio: str | None = Field(default=None, description="Portfolio URL, only when present.")
    website: str | None = Field(default=None, description="Personal website URL, only when present.")


class EducationItem(BaseModel):
    model_config = ConfigDict(extra="ignore")

    institution: str | None = None
    degree: str | None = None
    field_of_study: str | None = None
    start_date: str | None = Field(default=None, description="Date as written, preferably YYYY-MM.")
    end_date: str | None = Field(default=None, description="Date as written, preferably YYYY-MM.")
    grade: str | None = None
    description: str | None = None


class ExperienceItem(BaseModel):
    model_config = ConfigDict(extra="ignore")

    company: str | None = None
    title: str | None = None
    start_date: str | None = Field(default=None, description="Date as written, preferably YYYY-MM.")
    end_date: str | None = Field(default=None, description="Date as written, preferably YYYY-MM; null for present/current.")
    is_current: bool = False
    description: str | None = None


class ProjectItem(BaseModel):
    model_config = ConfigDict(extra="ignore")

    name: str | None = None
    url: str | None = None
    description: str | None = None
    technologies: list[str] = Field(default_factory=list)


class SkillItem(BaseModel):
    model_config = ConfigDict(extra="ignore")

    name: str
    category: str | None = None


class CvExtraction(BaseModel):
    model_config = ConfigDict(extra="ignore")

    personal_information: PersonalInformation = Field(default_factory=PersonalInformation)
    education: list[EducationItem] = Field(default_factory=list)
    experience: list[ExperienceItem] = Field(default_factory=list)
    projects: list[ProjectItem] = Field(default_factory=list)
    skills: list[SkillItem] = Field(default_factory=list)
