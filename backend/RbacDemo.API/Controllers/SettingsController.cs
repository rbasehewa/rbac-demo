using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RbacDemo.API.Data;
using RbacDemo.API.Models;
using System.Security.Claims;

namespace RbacDemo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class SettingsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<SettingsController> _logger;

    public SettingsController(ApplicationDbContext context, ILogger<SettingsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<object>> GetSettings()
    {
        try
        {
            var adminEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? "Unknown";
            _logger.LogInformation($"Admin {adminEmail} retrieved system settings");

            var settings = new
            {
                AppName = "RBAC Demo",
                Version = "1.0.0",
                MaintenanceMode = false,
                MaxLoginAttempts = 5,
                SessionTimeout = 30,
                EnableAuditLogging = true,
                AllowedDomains = new[] { "outlook.com", "gmail.com" },
                Features = new
                {
                    UserManagement = true,
                    AuditLogs = true,
                    Reports = true,
                    Notifications = false
                }
            };

            var auditLog = new AuditLog
            {
                UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "unknown",
                UserEmail = adminEmail,
                Action = "View Settings",
                Resource = "System Settings",
                Timestamp = DateTime.UtcNow,
                Details = "Retrieved system settings",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown"
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            return Ok(settings);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving settings");
            return StatusCode(500, new { message = "An error occurred while retrieving settings" });
        }
    }

    [HttpPut]
    public async Task<ActionResult> UpdateSettings([FromBody] object settings)
    {
        try
        {
            var adminEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? "Unknown";
            _logger.LogInformation($"Admin {adminEmail} updated system settings");

            var auditLog = new AuditLog
            {
                UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "unknown",
                UserEmail = adminEmail,
                Action = "Update Settings",
                Resource = "System Settings",
                Timestamp = DateTime.UtcNow,
                Details = "Updated system settings",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown"
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Settings updated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating settings");
            return StatusCode(500, new { message = "An error occurred while updating settings" });
        }
    }
}