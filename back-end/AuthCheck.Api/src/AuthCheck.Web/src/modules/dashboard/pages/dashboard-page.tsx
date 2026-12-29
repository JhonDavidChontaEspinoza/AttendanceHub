import { useAuth } from "@/src/shared/auth/auth-provider";
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from "@/src/shared/ui/card";
import { Shield, Users, Layers, Activity, Key, CheckCircle2 } from "lucide-react";

export default function DashboardPage() {
  const { user, permissions } = useAuth();

  const stats = [
    {
      title: "Tenants Activos",
      value: "12",
      description: "Tenants registrados en la plataforma",
      icon: Layers,
      color: "text-blue-600 dark:text-blue-400",
    },
    {
      title: "Usuarios Totales",
      value: "148",
      description: "Usuarios de control de acceso creados",
      icon: Users,
      color: "text-violet-600 dark:text-violet-400",
    },
    {
      title: "Roles del Sistema",
      value: user?.roles?.length || 0,
      description: "Tus roles asignados actualmente",
      icon: Shield,
      color: "text-amber-600 dark:text-amber-400",
    },
    {
      title: "Estado del Servidor",
      value: "Online",
      description: "API de autenticación operativa",
      icon: Activity,
      color: "text-emerald-600 dark:text-emerald-400",
    },
  ];

  return (
    <div className="space-y-6">
      {/* Welcome header */}
      <div className="flex flex-col gap-1">
        <h1 className="text-3xl font-bold tracking-tight text-zinc-900 dark:text-zinc-50">
          Panel de Control
        </h1>
        <p className="text-sm text-zinc-600 dark:text-zinc-400">
          Hola, <strong className="text-zinc-900 dark:text-zinc-50">{user?.name}</strong>. Has ingresado al centro de control de AuthCheck.
        </p>
      </div>

      {/* Grid of stats */}
      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        {stats.map((stat, i) => {
          const Icon = stat.icon;
          return (
            <Card key={i} className="border border-zinc-200/50 bg-white dark:border-zinc-800/50 dark:bg-zinc-900/50">
              <CardHeader className="flex flex-row items-center justify-between pb-2">
                <CardTitle className="text-sm font-medium text-zinc-600 dark:text-zinc-400">
                  {stat.title}
                </CardTitle>
                <Icon className={`size-5 ${stat.color}`} />
              </CardHeader>
              <CardContent>
                <div className="text-2xl font-bold tracking-tight text-zinc-900 dark:text-zinc-50">
                  {stat.value}
                </div>
                <p className="mt-1 text-xs text-zinc-600 dark:text-zinc-400">
                  {stat.description}
                </p>
              </CardContent>
            </Card>
          );
        })}
      </div>

      {/* Main dashboard content */}
      <div className="grid gap-6 md:grid-cols-2">
        {/* Profile Card */}
        <Card className="border border-zinc-200/50 bg-white dark:border-zinc-800/50 dark:bg-zinc-900/50">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Shield className="size-5 text-violet-500" />
              Detalles de tu Perfil
            </CardTitle>
            <CardDescription>
              Información de tu cuenta y roles administrativos activos.
            </CardDescription>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="flex flex-col gap-1 border-b border-zinc-100 pb-3 dark:border-zinc-800">
              <span className="text-xs font-semibold text-zinc-600 dark:text-zinc-400">Email</span>
              <span className="text-sm font-medium text-zinc-900 dark:text-zinc-50">{user?.email}</span>
            </div>
            
            <div className="flex flex-col gap-2">
              <span className="text-xs font-semibold text-zinc-600 dark:text-zinc-400">Roles Asignados</span>
              <div className="flex flex-wrap gap-1.5">
                {user?.roles && user.roles.length > 0 ? (
                  user.roles.map((role, idx) => (
                    <span
                      key={idx}
                      className="inline-flex items-center rounded-full bg-violet-50 px-2 py-0.5 text-xs font-semibold text-violet-700 ring-1 ring-violet-700/10 dark:bg-violet-900/30 dark:text-violet-300 dark:ring-violet-300/20"
                    >
                      {role}
                    </span>
                  ))
                ) : (
                  <span className="text-sm italic text-zinc-500">Ningún rol explícito asignado</span>
                )}
              </div>
            </div>
          </CardContent>
        </Card>

        {/* Permissions list card */}
        <Card className="border border-zinc-200/50 bg-white dark:border-zinc-800/50 dark:bg-zinc-900/50">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Key className="size-5 text-emerald-500" />
              Permisos Concedidos
            </CardTitle>
            <CardDescription>
              Permisos funcionales cargados desde la API de autenticación.
            </CardDescription>
          </CardHeader>
          <CardContent>
            <div className="no-scrollbar max-h-60 overflow-y-auto space-y-2 pr-1">
              {permissions && permissions.length > 0 ? (
                permissions.map((perm, idx) => (
                  <div
                    key={idx}
                    className="flex items-center gap-2 rounded-xl border border-zinc-100 bg-zinc-50/50 p-2.5 dark:border-zinc-800 dark:bg-zinc-900/30"
                  >
                    <CheckCircle2 className="size-4 shrink-0 text-emerald-500" />
                    <div className="flex flex-col">
                      <span className="text-xs font-semibold text-zinc-950 dark:text-zinc-50">
                        {perm.keyName || perm.name || perm.Title || "Permiso"}
                      </span>
                      <span className="text-[10px] text-zinc-600 dark:text-zinc-400">
                        Ruta: {perm.path || "/"}
                      </span>
                    </div>
                  </div>
                ))
              ) : (
                <div className="py-6 text-center text-sm italic text-zinc-600 dark:text-zinc-400">
                  No se encontraron permisos de sesión asignados.
                </div>
              )}
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
