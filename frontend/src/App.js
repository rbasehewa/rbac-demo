import { Routes, Route, Navigate } from 'react-router-dom';
import { useAuth0 } from '@auth0/auth0-react';
import Navbar from './components/Layout/Navbar';
import Sidebar from './components/Layout/Sidebar';
import ProtectedRoute from './components/ProtectedRoute';
import RoleBasedRoute from './components/RoleBasedRoute';
import Dashboard from './pages/Dashboard';
import AuditLogs from './pages/AuditLogs';
import UserManagement from './pages/UserManagement';
import Settings from './pages/Settings';
import './App.css';

function App() {
  const { isLoading, isAuthenticated, loginWithRedirect } = useAuth0();

  if (isLoading) {
    return (
      <div className="loading-screen">
        <div className="spinner"></div>
        <p>Loading RBAC Demo...</p>
      </div>
    );
  }

  if (!isAuthenticated) {
    return (
      <div className="login-screen">
        <div className="login-card">
          <h1>🔐 RBAC Demo</h1>
          <p>Role-Based Access Control with Auth0</p>
          <button 
            onClick={() => loginWithRedirect()}
            className="btn-login"
          >
            🚀 Login with Auth0
          </button>
          <div className="login-info">
            <h3>Test Accounts:</h3>
            <p>👤 HR User: ryanmaddumahewa+HR@outlook.com</p>
            <p>🔑 Admin User: ryanmaddumahewa+ADMIN@outlook.com</p>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="app">
      <Navbar />
      <div className="app-layout">
        <Sidebar />
        <main className="main-content">
          <Routes>
            <Route path="/" element={<Navigate to="/dashboard" replace />} />
            
            <Route 
              path="/dashboard" 
              element={
                <ProtectedRoute>
                  <Dashboard />
                </ProtectedRoute>
              } 
            />
            
            <Route 
              path="/audit-logs" 
              element={
                <ProtectedRoute>
                  <AuditLogs />
                </ProtectedRoute>
              } 
            />
            
            <Route 
              path="/users" 
              element={
                <ProtectedRoute>
                  <RoleBasedRoute allowedRoles={['Admin']}>
                    <UserManagement />
                  </RoleBasedRoute>
                </ProtectedRoute>
              } 
            />
            
            <Route 
              path="/settings" 
              element={
                <ProtectedRoute>
                  <RoleBasedRoute allowedRoles={['Admin']}>
                    <Settings />
                  </RoleBasedRoute>
                </ProtectedRoute>
              } 
            />
          </Routes>
        </main>
      </div>
    </div>
  );
}

export default App;