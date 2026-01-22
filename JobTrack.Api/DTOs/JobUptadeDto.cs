using JobTrack.Api.Models;

namespace JobTrack.Api.DTOs;

public class JobUpdateDto
{
    public string CompanyName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public ApplicationStatus Status { get; set; }
    public DateTime ApplicationDate { get; set; }
    public string? Notes { get; set; }
}
