namespace Portfolio.Lukas.Web.Models;

public record PortfolioProfile(
    string Name,
    string RoleTitle,
    string Tagline,
    string AboutSummary,
    string WorkingStyle,
    string Direction,
    string Email,
    string Location,
    string? GitHubUrl,
    string? LinkedInUrl,
    string? PhotoPath
);

public record ExperienceItem(
    string Company,
    string Role,
    string Period,
    string Location,
    string Summary,
    IReadOnlyList<string> Highlights,
    IReadOnlyList<string> Technologies
);

public enum SkillLevel
{
    Berufserfahrung,
    PraktischeAnwendung,
    Lernbereich
}

public record SkillItem(
    string Name,
    SkillLevel Level,
    string Context
);

public record SkillCategory(
    string Title,
    IReadOnlyList<SkillItem> Skills
);

public record ProjectItem(
    string Title,
    string Subtitle,
    string Status,
    string ContextAndGoal,
    string MyRole,
    string Architecture,
    string ChallengesAndDecisions,
    string Result,
    IReadOnlyList<string> Technologies,
    string? RepositoryUrl,
    string? LiveUrl
);

public record EducationItem(
    string Institution,
    string Program,
    string Period,
    string Details
);

public record DocumentItem(
    string Title,
    string Description,
    string FilePath,
    bool IsAvailable
);

