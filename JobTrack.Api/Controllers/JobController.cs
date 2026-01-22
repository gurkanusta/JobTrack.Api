using System.Security.Claims;
using JobTrack.Api.Data;
using JobTrack.Api.DTOs;
using JobTrack.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] 
public class JobsController : ControllerBase
{
    private readonly AppDbContext _db;

    public JobsController(AppDbContext db)
    {
        _db = db;
    }

    
    private string GetUserId()
    {
        
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }

    
    [HttpGet]
    public async Task<IActionResult> GetMyJobs()
    {
        var userId = GetUserId();

        
        var jobs = await _db.JobApplications
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.ApplicationDate)
            .ToListAsync();

        return Ok(jobs);
    }

    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetMyJobById(int id)
    {
        var userId = GetUserId();

        var job = await _db.JobApplications
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

        if (job == null) return NotFound();

        return Ok(job);
    }

    
    [HttpPost]
    public async Task<IActionResult> Create(JobCreateDto dto)
    {
        var userId = GetUserId();

        var job = new JobApplication
        {
            CompanyName = dto.CompanyName,
            Position = dto.Position,
            Status = dto.Status,
            ApplicationDate = dto.ApplicationDate ?? DateTime.UtcNow,
            Notes = dto.Notes,
            UserId = userId 
        };

        _db.JobApplications.Add(job);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMyJobById), new { id = job.Id }, job);
    }

    
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, JobUpdateDto dto)
    {
        var userId = GetUserId();

        var job = await _db.JobApplications
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

        if (job == null) return NotFound();

        job.CompanyName = dto.CompanyName;
        job.Position = dto.Position;
        job.Status = dto.Status;
        job.ApplicationDate = dto.ApplicationDate;
        job.Notes = dto.Notes;

        await _db.SaveChangesAsync();
        return Ok(job);
    }

    
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();

        var job = await _db.JobApplications
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

        if (job == null) return NotFound();

        _db.JobApplications.Remove(job);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    
    [HttpGet("admin/all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllJobsForAdmin()
    {
        var jobs = await _db.JobApplications
            .OrderByDescending(x => x.ApplicationDate)
            .ToListAsync();

        return Ok(jobs);
    }

}
