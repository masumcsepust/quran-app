namespace quranapp.API.Entities;

public sealed class ImamApplication
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public ImamHiringPost Post { get; set; } = null!;

    public string ApplicantName { get; set; } = string.Empty;
    public string ApplicantEmail { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string CoverLetter { get; set; } = string.Empty;
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
}

public enum ApplicationStatus { Pending, Reviewed, Shortlisted, Rejected }
