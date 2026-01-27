import { NavLink } from 'react-router-dom';
import { useAuth0 } from '@auth0/auth0-react';

const Sidebar = () => {
  const { user } = useAuth0();
  const userRoles = user?.['https://rbac-demo-api/roles'] || [];
  const isAdmin = userRoles.includes('Admin');

  return (
    <aside className="sidebar">
      <nav className="sidebar-nav">
        <NavLink to="/dashboard" className="nav-item">
          <span className="icon">📊</span>
          <span>Dashboard</span>
        </NavLink>

        <NavLink to="/audit-logs" className="nav-item">
          <span className="icon">📋</span>
          <span>Audit Logs</span>
        </NavLink>

        {isAdmin && (
          <>
            <NavLink to="/users" className="nav-item">
              <span className="icon">👥</span>
              <span>User Management</span>
            </NavLink>

            <NavLink to="/settings" className="nav-item">
              <span className="icon">⚙️</span>
              <span>Settings</span>
            </NavLink>
          </>
        )}
      </nav>

      <div className="sidebar-footer">
        <p className="role-info">
          {isAdmin ? '🔑 Admin Access' : '👤 HR Access'}
        </p>
      </div>
    </aside>
  );
};

export default Sidebar;