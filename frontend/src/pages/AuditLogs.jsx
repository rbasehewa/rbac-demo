import { useState, useEffect } from 'react';
import { useAuth0 } from '@auth0/auth0-react';
import { getAuditLogs, setAuthToken } from '../services/api';

const AuditLogs = () => {
  const { getAccessTokenSilently, user } = useAuth0();
  const [logs, setLogs] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const userRoles = user?.['https://rbac-demo-api/roles'] || [];
  const isAdmin = userRoles.includes('Admin');

  useEffect(() => {
    const fetchLogs = async () => {
      try {
        const token = await getAccessTokenSilently();
        setAuthToken(token);
        const response = await getAuditLogs();
        setLogs(response.data);
        setLoading(false);
      } catch (err) {
        console.error('Error fetching audit logs:', err);
        setError(err.response?.data?.message || 'Failed to load audit logs');
        setLoading(false);
      }
    };

    fetchLogs();
  }, [getAccessTokenSilently]);

  if (loading) {
    return (
      <div className="page-container">
        <div className="loading-container">
          <div className="spinner"></div>
          <p>Loading audit logs...</p>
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
        <h1>📋 Audit Logs</h1>
        <p>{isAdmin ? 'Viewing all audit logs' : 'Viewing your audit logs'}</p>
      </div>

      <div className="table-container">
        <table className="data-table">
          <thead>
            <tr>
              <th>User</th>
              <th>Action</th>
              <th>Resource</th>
              <th>Details</th>
              <th>IP Address</th>
              <th>Timestamp</th>
            </tr>
          </thead>
          <tbody>
            {logs.map((log) => (
              <tr key={log.id}>
                <td>{log.userEmail}</td>
                <td>
                  <span className={`badge badge-${log.action.toLowerCase().replace(' ', '-')}`}>
                    {log.action}
                  </span>
                </td>
                <td>{log.resource}</td>
                <td>{log.details}</td>
                <td>{log.ipAddress}</td>
                <td>{new Date(log.timestamp).toLocaleString()}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default AuditLogs;