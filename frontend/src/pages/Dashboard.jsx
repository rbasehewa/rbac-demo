import { useState, useEffect } from 'react';
import { useAuth0 } from '@auth0/auth0-react';
import { getDashboard, setAuthToken } from '../services/api';

const Dashboard = () => {
  const { getAccessTokenSilently, user } = useAuth0();
  const [dashboardData, setDashboardData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const userRoles = user?.['https://rbac-demo-api/roles'] || [];
  const userRole = userRoles[0] || 'User';

  useEffect(() => {
    const fetchDashboard = async () => {
      try {
        const token = await getAccessTokenSilently();
        setAuthToken(token);
        const response = await getDashboard();
        setDashboardData(response.data);
        setLoading(false);
      } catch (err) {
        console.error('Error fetching dashboard:', err);
        setError(err.response?.data?.message || 'Failed to load dashboard');
        setLoading(false);
      }
    };

    fetchDashboard();
  }, [getAccessTokenSilently]);

  if (loading) {
    return (
      <div className="page-container">
        <div className="loading-container">
          <div className="spinner"></div>
          <p>Loading dashboard...</p>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="page-container">
        <div className="error-container">
          <h2>❌ Error</h2>
          <p>{error}</p>
        </div>
      </div>
    );
  }

  return (
    <div className="page-container">
      <div className="page-header">
        <h1>📊 Dashboard</h1>
        <p>Welcome back, {user?.name}!</p>
      </div>

      <div className="stats-grid">
        <div className="stat-card">
          <div className="stat-icon">👥</div>
          <div className="stat-content">
            <h3>Total Users</h3>
            <p className="stat-number">{dashboardData?.totalUsers}</p>
          </div>
        </div>

        <div className="stat-card">
          <div className="stat-icon">✅</div>
          <div className="stat-content">
            <h3>Active Sessions</h3>
            <p className="stat-number">{dashboardData?.activeSessions}</p>
          </div>
        </div>

        <div className="stat-card">
          <div className="stat-icon">📋</div>
          <div className="stat-content">
            <h3>Audit Logs</h3>
            <p className="stat-number">{dashboardData?.totalAuditLogs}</p>
          </div>
        </div>

        <div className="stat-card">
          <div className="stat-icon">🔑</div>
          <div className="stat-content">
            <h3>Your Role</h3>
            <p className={`stat-role role-${userRole.toLowerCase()}`}>{userRole}</p>
          </div>
        </div>
      </div>

      <div className="section">
        <h2>📈 Recent Activity</h2>
        <div className="activity-list">
          {dashboardData?.recentActivities?.map((activity, index) => (
            <div key={index} className="activity-item">
              <div className="activity-icon">
                {activity.action.includes('Login') ? '🔐' : 
                 activity.action.includes('Create') ? '➕' : 
                 activity.action.includes('View') ? '👁️' : '📝'}
              </div>
              <div className="activity-content">
                <p className="activity-action">{activity.action}</p>
                <p className="activity-user">{activity.user}</p>
                <p className="activity-time">
                  {new Date(activity.timestamp).toLocaleString()}
                </p>
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
};

export default Dashboard;