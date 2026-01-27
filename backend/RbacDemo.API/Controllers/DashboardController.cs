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
public class DashboardController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(ApplicationDbContext context, ILogger<DashboardController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<DashboardData>> GetDashboardData()
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? "Unknown";
            var userRoles = User.FindAll("https://rbac-demo-api/roles").Select(c => c.Value).ToList();
            var userRole = userRoles.FirstOrDefault() ?? "Unknown";

            _logger.LogInformation($"Dashboard accessed by: {userEmail} with role: {userRole}");

            var recentActivities = await _context.AuditLogs
                .OrderByDescending(a => a.Timestamp)
                .Take(5)
                .Select(a => new RecentActivity
                {
                    Action = a.Action,
                    Timestamp = a.Timestamp,
                    User = a.UserEmail
                })
                .ToListAsync();

            var dashboardData = new DashboardData
            {
                TotalUsers = await _context.Users.CountAsync(),
                ActiveSessions = await _context.Users.Where(u => u.IsActive).CountAsync(),
                TotalAuditLogs = await _context.AuditLogs.CountAsync(),
                UserRole = userRole,
                WelcomeMessage = $"Welcome back! You are logged in as {userRole}.",
                RecentActivities = recentActivities
            };

            var auditLog = new AuditLog
            {
                UserId = userId ?? "unknown",
                UserEmail = userEmail,
                Action = "View Dashboard",
                Resource = "Dashboard",
                Timestamp = DateTime.UtcNow,
                Details = "Accessed dashboard data",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown"
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            return Ok(dashboardData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving dashboard data");
            return StatusCode(500, new { message = "An error occurred while retrieving dashboard data" });
        }
    }
}
