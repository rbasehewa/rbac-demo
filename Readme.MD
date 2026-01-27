# 🔐 RBAC Demo - Role-Based Access Control System

A full-stack demonstration of Role-Based Access Control (RBAC) using Auth0, .NET 8 Web API, and React.

![.NET](https://github.com/rbasehewa/rbac-demo/blob/8b3f87bdd006622d8d269698c467957e1a2254dc/media/Swagger.png)
![React]((https://github.com/rbasehewa/rbac-demo/blob/8b3f87bdd006622d8d269698c467957e1a2254dc/media/React.png))
<!-- ![Auth0](https://img.shields.io/badge/Auth0-EB5424?style=flat&logo=auth0) -->

## 📋 What We Built

This project demonstrates enterprise-level **Role-Based Access Control** with:
- **JWT Authentication** via Auth0
- **2 User Roles**: HR (limited access) and Admin (full access)
- **.NET 8 Web API** backend with role-based endpoints
- **React 18** frontend with dynamic UI based on roles
- **Complete CRUD operations** for user management
- **Audit logging** for all admin actions

---

## ✨ Key Features

- ✅ JWT token validation with Auth0
- ✅ Role-based API authorization (`[Authorize(Roles = "Admin")]`)
- ✅ Protected routes in React
- ✅ Dynamic sidebar navigation (shows/hides based on role)
- ✅ Dashboard with real-time statistics
- ✅ Audit logs (HR sees own, Admin sees all)
- ✅ User management (Admin only)
- ✅ System settings (Admin only)
- ✅ SQLite database with Entity Framework Core
- ✅ Swagger API documentation

---

## 🏗️ Architecture

```
React Frontend → Auth0 (JWT) → .NET API → SQLite Database
  (Port 3000)                  (Port 5246)
```

### Access Control Matrix

| Feature | HR User | Admin User |
|---------|---------|------------|
| Dashboard | ✅ | ✅ |
| Audit Logs | ✅ (own only) | ✅ (all) |
| User Management | ❌ | ✅ |
| Settings | ❌ | ✅ |

---

## 🚀 Tech Stack

**Backend:**
- .NET 8 Web API
- Entity Framework Core 9
- Auth0 JWT Bearer authentication
- Swagger/OpenAPI
- SQLite database

**Frontend:**
- React 18
- Auth0 React SDK
- React Router v6
- Axios for API calls
- CSS3 with custom styling

---

## 📦 Installation

### Prerequisites
- .NET 8 SDK
- Node.js 18+
- Auth0 account (free tier)

### Backend Setup
```bash
cd backend/RbacDemo.API
dotnet restore
dotnet run
# API runs on http://localhost:5246
# Swagger: http://localhost:5246/swagger
```

### Frontend Setup
```bash
cd frontend
npm install
npm start
# App runs on http://localhost:3000
```

### Environment Variables

**Backend (`appsettings.json`):**
```json
{
  "Auth0": {
    "Domain": "your-tenant.auth0.com",
    "Audience": "https://rbac-demo-api"
  }
}
```

**Frontend (`.env`):**
```env
REACT_APP_AUTH0_DOMAIN=your-tenant.auth0.com
REACT_APP_AUTH0_CLIENT_ID=your-client-id
REACT_APP_AUTH0_AUDIENCE=https://rbac-demo-api
REACT_APP_API_URL=http://localhost:5246/api
```

---

## 📡 API Endpoints

### Authenticated (HR & Admin)
- `GET /api/dashboard` - Dashboard data
- `GET /api/auditlogs` - Audit logs

### Admin Only
- `GET /api/users` - List users
- `POST /api/users` - Create user
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user
- `GET /api/settings` - System settings
- `PUT /api/settings` - Update settings

---

## 🔒 Security Implementation

### Backend
```csharp
// Any authenticated user
[Authorize]
public class DashboardController : ControllerBase { }

// Admin only
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase { }
```

### Frontend
```jsx
// Protected route
<ProtectedRoute>
  <Dashboard />
</ProtectedRoute>

// Role-based route
<RoleBasedRoute allowedRoles={['Admin']}>
  <UserManagement />
</RoleBasedRoute>
```

---

## 🎯 Project Status

### ✅ Completed
- [x] .NET 8 Web API with 4 controllers
- [x] Auth0 JWT authentication setup
- [x] Role-based authorization
- [x] Entity Framework Core with SQLite
- [x] Swagger documentation
- [x] Complete React application
- [x] Protected and role-based routes
- [x] Professional UI with CSS
- [x] API integration
- [x] Comprehensive README
- [x] Architecture diagram

### ⚠️ In Progress
- [ ] Auth0 login flow (configuration issues)

### 🔮 Future Enhancements
- [ ] Fix Auth0 configuration
- [ ] Add refresh token support
- [ ] Email notifications
- [ ] Multi-factor authentication
- [ ] Advanced filtering in audit logs
- [ ] Export functionality (CSV/PDF)
- [ ] Docker containerization
- [ ] CI/CD pipeline

---

## 🧪 Testing

**Test Accounts (seeded in database):**
- **HR User**: ryanmaddumahewa+HR@outlook.com
- **Admin User**: ryanmaddumahewa+ADMIN@outlook.com

**API Testing:**
1. Run backend: `dotnet run`
2. Open Swagger: `http://localhost:5246/swagger`
3. Get JWT token from Auth0
4. Click "Authorize" → Enter `Bearer {token}`
5. Test endpoints with different roles

---

## 👤 Author

**Ryan Maddumahewa**
- Full Stack Software Engineer
- 6+ years experience
- Perth, Western Australia

**Portfolio**: [ryanmaddumahewa.dev](https://ryanmaddumahewa.dev)

---

## 📝 Development Notes

**Built on**: January 27, 2026  
**Duration**: Single 8-hour session  
**Purpose**: Portfolio demonstration of RBAC concepts

### Technical Decisions
- **.NET 8**: Latest LTS with best performance
- **React**: Industry standard for SPAs
- **SQLite**: Zero-config, perfect for demos
- **Auth0**: Enterprise-grade auth platform

---

## 📚 Learning Resources

- [.NET Documentation](https://learn.microsoft.com/en-us/dotnet/)
- [React Documentation](https://react.dev/)
- [Auth0 Documentation](https://auth0.com/docs)
- [JWT.io](https://jwt.io/)

---

## 📄 License

MIT License - Open source and available for learning purposes.

---

*This project demonstrates full-stack development skills with modern authentication and authorization practices.*