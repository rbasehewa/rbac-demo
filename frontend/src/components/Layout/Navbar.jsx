import { useAuth0 } from '@auth0/auth0-react';

const Navbar = () => {
  const { user, logout } = useAuth0();
  const userRoles = user?.['https://rbac-demo-api/roles'] || [];
  const userRole = userRoles[0] || 'User';

  return (
    <nav className="navbar">
      <div className="navbar-brand">
        <h2>🔐 RBAC Demo</h2>
      </div>
      <div className="navbar-user">
        <div className="user-info">
          <img 
            src={user?.picture || 'https://via.placeholder.com/40'} 
            alt="User" 
            className="user-avatar"
          />
          <div className="user-details">
            <span className="user-name">{user?.name}</span>
            <span className={`user-role role-${userRole.toLowerCase()}`}>
              {userRole}
            </span>
          </div>
        </div>
        <button 
          onClick={() => logout({ returnTo: window.location.origin })}
          className="btn-logout"
        >
          Logout
        </button>
      </div>
    </nav>
  );
};

export default Navbar;