using System.ComponentModel.DataAnnotations;

namespace JobTrack.Api.Models;


public enum ApplicationStatus
{
    Applied=0,
    Interview=1,
    Rejected=2,
    Accepted=3
}


public class JobApplication
{
    public int Id { get; set; }


    [Required,MaxLength(120)]
    public string CompanyName { get; set; }= string.Empty;

    [Required,MaxLength(120)]
    public string Position {  get; set; }=string.Empty;

    public ApplicationStatus Status { get; set; }= ApplicationStatus.Applied;

    public DateTime ApplicationDate {  get; set; }= DateTime.UtcNow;


    [MaxLength(1000)]
    public string? Notes {  get; set; }



    [Required]
    public string UserId { get; set; }= string.Empty ;
}