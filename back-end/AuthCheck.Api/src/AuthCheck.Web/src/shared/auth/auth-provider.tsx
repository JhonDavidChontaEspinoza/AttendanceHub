import React, { createContext, useContext, useState, useEffect, useCallback, useRef } from "react";

declare const process: {
  env: {
    API_AUTH_CHECK_TENANT_CODE?: string;
  };
};

interface UserProfile {
  email: string;
  name: string;
  roles: string[];
}

interface AuthContextType {
  isAuthenticated: boolean;
  user: UserProfile | null;
  permissions: any[];
  accessToken: string | null;
  isLoading: boolean;
  login: (username: string, password: string) => Promise<void>;
  logout: () => Promise<void>;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [accessToken, setAccessToken] = useState<string | null>(null);
  const [user, setUser] = useState<UserProfile | null>(null);
  const [permissions, setPermissions] = useState<any[]>([]);
  const [isLoading, setIsLoading] = useState<boolean>(true);

  const refreshPromiseRef = useRef<Promise<string | null> | null>(null);

  // Helper to store/load some session data locally to avoid flashes on reload
  const getSessionFromStorage = () => {
    try {
      const savedUser = localStorage.getItem("auth_user");
      const savedPerms = localStorage.getItem("auth_permissions");
      if (savedUser && savedPerms) {
        return {
          user: JSON.parse(savedUser) as UserProfile,
          permissions: JSON.parse(savedPerms) as any[],
        };
      }
    } catch {
      // Ignore errors
    }
    return null;
  };

  const saveSessionToStorage = (userProfile: UserProfile, perms: any[]) => {
    try {
      localStorage.setItem("auth_user", JSON.stringify(userProfile));
      localStorage.setItem("auth_permissions", JSON.stringify(perms));
    } catch {
      // Ignore errors
    }
  };

  const clearSessionStorage = () => {
    try {
      localStorage.removeItem("auth_user");
      localStorage.removeItem("auth_permissions");
    } catch {
      // Ignore errors
    }
  };

  // Attempt to refresh token silently using HttpOnly cookie session
  const refreshSession = useCallback(async () => {
    if (refreshPromiseRef.current) {
      return refreshPromiseRef.current;
    }

    const promise = (async () => {
      try {
        const response = await fetch("/api/Auth/refresh", {
          method: "POST",
          credentials: "same-origin",
          headers: {
            "Content-Type": "application/json",
            "X-Tenant-Code": process.env.API_AUTH_CHECK_TENANT_CODE || ""
          },
        });

        if (response.ok) {
          const data = await response.json();
          setAccessToken(data.accessToken);

          const profile: UserProfile = {
            email: data.email || "",
            name: data.email ? data.email.split("@")[0] : "Usuario",
            roles: data.roles || [],
          };
          setUser(profile);

          // Permissions might be directly inside login response, or fetched via /api/Me/permissions
          const perms = data.permissions || [];
          setPermissions(perms);
          saveSessionToStorage(profile, perms);
          return data.accessToken as string;
        } else {
          throw new Error("Session expired or invalid");
        }
      } catch (error) {
        setAccessToken(null);
        setUser(null);
        setPermissions([]);
        clearSessionStorage();
        return null;
      } finally {
        refreshPromiseRef.current = null;
      }
    })();

    refreshPromiseRef.current = promise;
    return promise;
  }, []);

  // Initialize: load cached local storage then refresh token
  useEffect(() => {
    const initAuth = async () => {
      const saved = getSessionFromStorage();
      if (saved) {
        setUser(saved.user);
        setPermissions(saved.permissions);
      }

      await refreshSession();
      setIsLoading(false);
    };

    initAuth();
  }, [refreshSession]);

  // Login handler
  const login = async (username: string, password: string) => {
    setIsLoading(true);
    try {
      const response = await fetch("/api/Auth/login", {
        method: "POST",
        credentials: "same-origin",
        headers: {
          "Content-Type": "application/json",
          "X-Tenant-Code": process.env.API_AUTH_CHECK_TENANT_CODE || ""
        },
        body: JSON.stringify({ userName: username, password }),
      });

      if (!response.ok) {
        const errData = await response.json().catch(() => ({}));
        throw new Error(errData.message || "Usuario o contraseña incorrectos.");
      }

      const data = await response.json();
      setAccessToken(data.accessToken);

      const profile: UserProfile = {
        email: data.email || "",
        name: data.email ? data.email.split("@")[0] : username,
        roles: data.roles || [],
      };
      setUser(profile);

      const perms = data.permissions || [];
      setPermissions(perms);
      saveSessionToStorage(profile, perms);
    } catch (error) {
      setAccessToken(null);
      setUser(null);
      setPermissions([]);
      clearSessionStorage();
      throw error;
    } finally {
      setIsLoading(false);
    }
  };

  // Logout handler
  const logout = async () => {
    setIsLoading(true);
    try {
      await fetch("/api/Auth/logout", {
        method: "POST",
        credentials: "same-origin",
      });
    } catch (error) {
      console.error("Failed to invalidate session on backend:", error);
    } finally {
      setAccessToken(null);
      setUser(null);
      setPermissions([]);
      clearSessionStorage();
      setIsLoading(false);
      window.location.href = "/login";
    }
  };

  return (
    <AuthContext.Provider
      value={{
        isAuthenticated: !!accessToken,
        user,
        permissions,
        accessToken,
        isLoading,
        login,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error("useAuth must be used within an AuthProvider");
  }
  return context;
}
