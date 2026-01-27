import { useState, useEffect } from 'react';
import { useAuth0 } from '@auth0/auth0-react';
import { getSettings, updateSettings, setAuthToken } from '../services/api';

const Settings = () => {
  const { getAccessTokenSilently } = useAuth0();
  const [settings, setSettings] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    fetchSettings();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  const fetchSettings = async () => {
    try {
      const token = await getAccessTokenSilently();
      setAuthToken(token);
      const response = await getSettings();
      setSettings(response.data);
      setLoading(false);
    } catch (err) {
      console.error('Error fetching settings:', err);
      setError(err.response?.data?.message || 'Failed to load settings');
      setLoading(false);
    }
  };

  const handleSave = async () => {
    setSaving(true);
    try {
      const token = await getAccessTokenSilently();
      setAuthToken(token);
      await updateSettings(settings);
      alert('Settings saved successfully!');
      setSaving(false);
    } catch (err) {
      alert(err.response?.data?.message || 'Failed to save settings');
      setSaving(false);
    }
  };

  if (loading) {
    return (
      <div className="page-container">
        <div className="loading-container">
          <div className="spinner"></div>
          <p>Loading settings...</p>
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
        <div>
          <h1>⚙️ System Settings</h1>
          <p>Configure application settings</p>
        </div>
        <button 
          className="btn-primary"
          onClick={handleSave}
          disabled={saving}
        >
          {saving ? '💾 Saving...' : '💾 Save Changes'}
        </button>
      </div>

      <div className="settings-grid">
        <div className="settings-card">
          <h3>🏢 Application Info</h3>
          <div className="settings-item">
            <label>App Name</label>
            <p>{settings?.appName}</p>
          </div>
          <div className="settings-item">
            <label>Version</label>
            <p>{settings?.version}</p>
          </div>
        </div>

        <div className="settings-card">
          <h3>🔒 Security Settings</h3>
          <div className="settings-item">
            <label>Max Login Attempts</label>
            <p>{settings?.maxLoginAttempts}</p>
          </div>
          <div className="settings-item">
            <label>Session Timeout (minutes)</label>
            <p>{settings?.sessionTimeout}</p>
          </div>
        </div>

        <div className="settings-card">
          <h3>📋 Audit Settings</h3>
          <div className="settings-item">
            <label>Enable Audit Logging</label>
            <p>{settings?.enableAuditLogging ? '✅ Enabled' : '❌ Disabled'}</p>
          </div>
        </div>

        <div className="settings-card">
          <h3>🌐 Allowed Domains</h3>
          <div className="settings-item">
            {settings?.allowedDomains?.map((domain, index) => (
              <span key={index} className="badge">
                {domain}
              </span>
            ))}
          </div>
        </div>

        <div className="settings-card">
          <h3>🎛️ Features</h3>
          <div className="settings-item">
            <label>User Management</label>
            <p>{settings?.features?.userManagement ? '✅ Enabled' : '❌ Disabled'}</p>
          </div>
          <div className="settings-item">
            <label>Audit Logs</label>
            <p>{settings?.features?.auditLogs ? '✅ Enabled' : '❌ Disabled'}</p>
          </div>
          <div className="settings-item">
            <label>Reports</label>
            <p>{settings?.features?.reports ? '✅ Enabled' : '❌ Disabled'}</p>
          </div>
          <div className="settings-item">
            <label>Notifications</label>
            <p>{settings?.features?.notifications ? '✅ Enabled' : '❌ Disabled'}</p>
          </div>
        </div>

        <div className="settings-card">
          <h3>🛠️ Maintenance</h3>
          <div className="settings-item">
            <label>Maintenance Mode</label>
            <p>{settings?.maintenanceMode ? '⚠️ Active' : '✅ Operational'}</p>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Settings;