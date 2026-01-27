using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RbacDemo.API.Data;
using RbacDemo.API.Models;
using System.Security.Claims;

namespace RbacDemo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AuditLogsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AuditLogsController> _logger;

    public AuditLogsController(ApplicationDbContext context, ILogger<AuditLogsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuditLog>>> GetAuditLogs()
    {
        try
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? "Unknown";
            var userRoles = User.FindAll("https://rbac-demo-api/roles").Select(c => c.Value).ToList();
            var isAdmin = userRoles.Contains("Admin");

            _logger.LogInformation($"Audit logs accessed by: {userEmail}, IsAdmin: {isAdmin}");

            IQueryable<AuditLog> query = _context.AuditLogs;

            if (!isAdmin)
            {
                query = query.Where(a => a.UserEmail == userEmail);
            }

            var logs = await query
                .OrderByDescending(a => a.Timestamp)
                .Take(100)
                .ToListAsync();

            return Ok(logs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving audit logs");
            return StatusCode(500, new { message = "An error occurred while retrieving audit logs" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AuditLog>> GetAuditLog(int id)
    {
        try
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? "Unknown";
            var userRoles = User.FindAll("https://rbac-demo-api/roles").Select(c => c.Value).ToList();
            var isAdmin = userRoles.Contains("Admin");

            var auditLog = await _context.AuditLogs.FindAsync(id);

            if (auditLog == null)
            {
                return NotFound(new { message = "Audit log not found" });
            }

            if (!isAdmin && auditLog.UserEmail != userEmail)
            {
                return Forbid();
            }

            return Ok(auditLog);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving audit log");
            return StatusCode(500, new { message = "An error occurred while retrieving audit log" });
        }
    }
}
