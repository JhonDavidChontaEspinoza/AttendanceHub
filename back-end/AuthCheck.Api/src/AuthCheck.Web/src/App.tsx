import { BrowserRouter, Routes, Route, Navigate, Outlet } from 'react-router-dom'
import { AuthProvider, useAuth } from '@/src/shared/auth/auth-provider'
import { ThemeProvider } from '@/src/shared/ui/theme-provider'
import { Toaster } from '@/src/shared/ui/sonner'
import LoginPage from '@/src/modules/auth/pages/login-page'
import DashboardPage from '@/src/modules/dashboard/pages/dashboard-page'
import SettingsPage from '@/src/modules/settings/pages/settings-page'
import TenantsPage from '@/src/modules/tenants/pages/tenants-page'
import PermissionsPage from '@/src/modules/tenants/pages/permissions-page'
import DashboardShell from '@/src/shared/ui/layout/dashboard-shell'
import { Loader2 } from 'lucide-react'

function AppRoutes() {
  const { isAuthenticated, isLoading, user, permissions } = useAuth();

  if (isLoading) {
    return (
      <div className="flex min-h-screen items-center justify-center bg-zinc-50 dark:bg-zinc-950">
        <div className="flex flex-col items-center gap-3">
          <Loader2 className="size-8 animate-spin text-zinc-800 dark:text-zinc-200" />
          <span className="text-sm font-medium text-zinc-600 dark:text-zinc-400">Cargando aplicación...</span>
        </div>
      </div>
    );
  }

  // Fallback default permissions for demonstration if empty
  const activePermissions = permissions && permissions.length > 0
    ? permissions
    : [
        { id: 1, keyName: "Dashboard", icon: "layout-dashboard", path: "/dashboard", order: 1, parentId: null },
        { id: 2, keyName: "Administración", icon: "shield", path: "/admin", order: 2, parentId: null },
        { id: 3, keyName: "Tenants", icon: "layers", path: "/tenants", order: 1, parentId: 2 },
        { id: 4, keyName: "Usuarios", icon: "users", path: "/usuarios", order: 2, parentId: 2 },
        { id: 5, keyName: "Permisos", icon: "key", path: "/permisos", order: 3, parentId: 2 },
      ];

  return (
    <Routes>
      {/* Public Routes */}
      <Route
        path="/login"
        element={
          isAuthenticated ? <Navigate to="/dashboard" replace /> : <LoginPage />
        }
      />

      {/* Protected Routes */}
      <Route
        element={
          isAuthenticated ? (
            <DashboardShell currentUserName={user?.email} permissions={activePermissions}>
              <Outlet />
            </DashboardShell>
          ) : (
            <Navigate to="/login" replace />
          )
        }
      >
        <Route path="/dashboard" element={<DashboardPage />} />
        <Route path="/configuracion" element={<SettingsPage />} />
        <Route path="/tenants" element={<TenantsPage />} />
        <Route path="/permisos" element={<PermissionsPage />} />
        <Route path="/usuarios" element={
          <div className="space-y-4">
            <h1 className="text-3xl font-bold tracking-tight text-zinc-900 dark:text-zinc-50">Usuarios</h1>
            <p className="text-sm text-zinc-600 dark:text-zinc-400">Módulo de gestión de usuarios (próximamente).</p>
          </div>
        } />
      </Route>

      {/* Fallback route */}
      <Route
        path="*"
        element={<Navigate to={isAuthenticated ? "/dashboard" : "/login"} replace />}
      />
    </Routes>
  );
}

function App() {
  return (
    <ThemeProvider>
      <AuthProvider>
        <BrowserRouter>
          <AppRoutes />
        </BrowserRouter>
        <Toaster closeButton position="top-right" />
      </AuthProvider>
    </ThemeProvider>
  )
}

export default App
