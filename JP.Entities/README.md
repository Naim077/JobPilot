# JP.Entities (.NET 10 / PostgreSQL 16+)

Complete entity layer for the JobPilot database design (35 tables across 9 modules), ported directly into the `JP.Entities` project and `JP.Entities.*` namespaces.

## Contents

- `JP.Entities.csproj` — targets `net10.0` with `Microsoft.EntityFrameworkCore.Abstractions`, `Microsoft.Extensions.Identity.Stores`, and `Npgsql`.
- `Common/` — `IUserOwnedEntity`, `ISoftDeletable` (2 files).
- `Enums/` — 34 PostgreSQL `CHECK`-backed domain enums annotated with `[EnumMember(Value = "...")]`.
- `ValueObjects/` — 14 typed JSONB records (`ProfileLinks`, `MatchExplanation`, `RuleConditions`, `DraftGrounding`, `ExtractedEmailEntities`, etc.).
- Entity modules (35 entity classes):
  - `Identity/` (`AppUser`, `UserSettings`)
  - `Profiles/` (`Profile`, `ProfileEducation`, `ProfileExperience`, `ProfileProject`, `ProfileSkill`, `Document`, `AnswerBankItem`)
  - `Discovery/` (`Company`, `CompanyBlocklistEntry`, `JobSource`, `SearchProfile`, `JobPosting`)
  - `Automation/` (`AutomationRule`)
  - `Applications/` (`Application`, `ApplicationDraft`, `ApplicationEvent`, `Contact`, `Interview`, `Reminder`)
  - `Email/` (`ConnectedAccount`, `EmailThread`, `EmailMessage`, `EmailMatchCandidate`, `ImportJob`)
  - `Forms/` (`FormTemplate`, `FormRun`, `FormRunStep`)
  - `Notifications/` (`NotificationChannel`, `NotificationPreference`, `Notification`, `NotificationDelivery`)
  - `Operations/` (`UsageCounter`, `AuditLog`)

## How to Use

1. Delete the placeholder `Class1.cs` inside your `JP/JP.Entities/` folder.
2. Extract this archive into your `JP/` solution root (merging into `JP/JP.Entities/`).
3. Run `dotnet build` from the solution root.

> **Note:** The `Profiles/` folder and `JP.Entities.Profiles` namespace are intentionally pluralized to avoid a C# namespace/type name collision with the `Profile` entity class.
