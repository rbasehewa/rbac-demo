import { Navigate } from 'react-router-dom';
import { useAuth0 } from '@auth0/auth0-react';

const RoleBasedRoute = ({ children, allowedRoles }) => {
  const { user, isLoading } = useAuth0();

  if (isLoading) {
    return (
      <div className="loading-container">
        <div className="spinner"></div>
        <p>Loading...</p>
      </div>
    );
  }

  // Get user roles from token
  const userRoles = user?.['https://rbac-demo-api/roles'] || [];

  // Check if user has any of the allowed roles
  const hasRequiredRole = allowedRoles.some(role => userRoles.includes(role));

  if (!hasRequiredRole) {
    return <Navigate to="/dashboard" replace />;
  }

  return children;
};

export default RoleBasedRoute;