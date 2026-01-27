using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RbacDemo.API.Data;
using RbacDemo.API.Models;
using System.Security.Claims;

namespace RbacDemo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UsersController> _logger;

    public UsersController(ApplicationDbContext context, ILogger<UsersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetUsers()
    {
        try
        {
            var adminEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? "Unknown";
            _logger.LogInformation($"Admin {adminEmail} retrieved user list");

            var users = await _context.Users.ToListAsync();

            var auditLog = new AuditLog
            {
                UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "unknown",
                UserEmail = adminEmail,
                Action = "View All Users",
                Resource = "User Management",
                Timestamp = DateTime.UtcNow,
                Details = $"Retrieved list of {users.Count} users",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown"
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            return Ok(users);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving users");
            return StatusCode(500, new { message = "An error occurred while retrieving users" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetUser(int id)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user");
            return StatusCode(500, new { message = "An error occurred while retrieving user" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<User>> CreateUser(User user)
    {
        try
        {
            var adminEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? "Unknown";
            _logger.LogInformation($"Admin {adminEmail} creating new user: {user.Email}");

            user.CreatedAt = DateTime.UtcNow;
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var auditLog = new AuditLog
            {
                UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "unknown",
                UserEmail = adminEmail,
                Action = "Create User",
                Resource = "User Management",
                Timestamp = DateTime.UtcNow,
                Details = $"Created user: {user.Email} with role: {user.Role}",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown"
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            return StatusCode(500, new { message = "An error occurred while creating user" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, User user)
    {
        if (id != user.Id)
        {
            return BadRequest(new { message = "User ID mismatch" });
        }

        try
        {
            var adminEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? "Unknown";
            _logger.LogInformation($"Admin {adminEmail} updating user: {user.Email}");

            _context.Entry(user).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            var auditLog = new AuditLog
            {
                UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "unknown",
                UserEmail = adminEmail,
                Action = "Update User",
                Resource = "User Management",
                Timestamp = DateTime.UtcNow,
                Details = $"Updated user: {user.Email}",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown"
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await UserExists(id))
            {
                return NotFound(new { message = "User not found" });
            }
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user");
            return StatusCode(500, new { message = "An error occurred while updating user" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        try
        {
            var adminEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? "Unknown";
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            _logger.LogInformation($"Admin {adminEmail} deleting user: {user.Email}");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            var auditLog = new AuditLog
            {
                UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "unknown",
                UserEmail = adminEmail,
                Action = "Delete User",
                Resource = "User Management",
                Timestamp = DateTime.UtcNow,
                Details = $"Deleted user: {user.Email}",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown"
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user");
            return StatusCode(500, new { message = "An error occurred while deleting user" });
        }
    }

    private async Task<bool> UserExists(int id)
    {
        return await _context.Users.AnyAsync(e => e.Id == id);
    }
}