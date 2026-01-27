namespace RbacDemo.API.Models;

public class DashboardData
{
    public int TotalUsers { get; set; }
    public int ActiveSessions { get; set; }
    public int TotalAuditLogs { get; set; }
    public string UserRole { get; set; } = string.Empty;
    public string WelcomeMessage { get; set; } = string.Empty;
    public List<RecentActivity> RecentActivities { get; set; } = new();
}

public class RecentActivity
{
    public string Action { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string User { get; set; } = string.Empty;
}