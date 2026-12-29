import { Card, CardHeader, CardTitle, CardDescription, CardContent } from "@/src/shared/ui/card";
import { ShieldAlert, BellRing, Database } from "lucide-react";
import { toast } from "sonner";
import { Button } from "@/src/shared/ui/button";

export default function SettingsPage() {
  const handleSave = () => {
    toast.success("Configuraciones guardadas", {
      description: "Los cambios se aplicaron correctamente a la aplicación.",
    });
  };

  const sections = [
    {
      title: "Seguridad y Accesos",
      description: "Políticas de contraseñas, caducidad de tokens y sesiones simultáneas.",
      icon: ShieldAlert,
      items: ["Múltiples inicios de sesión", "Exigir MFA para administradores", "Caducidad de JWT (30 minutos)"],
    },
    {
      title: "Notificaciones del Sistema",
      description: "Alertas críticas, notificaciones de auditoría e integración con webhook.",
      icon: BellRing,
      items: ["Alertas de login sospechosos", "Reportes semanales por correo", "Notificación de creación de Tenants"],
    },
    {
      title: "Conexiones de Bases de Datos",
      description: "Configuración de Pools de conexión y estrategias de replicación.",
      icon: Database,
      items: ["Habilitar caché distribuido", "Replicación asíncrona de lectura", "Verificación periódica de salud (Health Check)"],
    },
  ];

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-1">
        <h1 className="text-3xl font-bold tracking-tight text-zinc-900 dark:text-zinc-50">
          Configuración
        </h1>
        <p className="text-sm text-zinc-600 dark:text-zinc-400">
          Administra las opciones globales y preferencias del sistema AuthCheck.
        </p>
      </div>

      <div className="grid gap-6 md:grid-cols-3">
        {sections.map((section, idx) => {
          const Icon = section.icon;
          return (
            <Card key={idx} className="border border-zinc-200/50 bg-white dark:border-zinc-800/50 dark:bg-zinc-900/50">
              <CardHeader>
                <div className="flex items-center gap-3">
                  <div className="rounded-xl bg-violet-100 p-2 text-violet-600 dark:bg-violet-900/20 dark:text-violet-400">
                    <Icon className="size-5" />
                  </div>
                  <div>
                    <CardTitle className="text-base font-semibold">{section.title}</CardTitle>
                  </div>
                </div>
                <CardDescription className="mt-2 text-xs">
                  {section.description}
                </CardDescription>
              </CardHeader>
              <CardContent className="space-y-4">
                <div className="space-y-2">
                  {section.items.map((item, id) => (
                    <div key={id} className="flex items-center justify-between border-b border-zinc-50 py-1.5 last:border-0 dark:border-zinc-800/50">
                      <span className="text-xs text-zinc-600 dark:text-zinc-400">{item}</span>
                      <span className="inline-flex size-2 rounded-full bg-emerald-500" />
                    </div>
                  ))}
                </div>
              </CardContent>
            </Card>
          );
        })}
      </div>

      <div className="flex justify-end gap-3 rounded-xl border border-dashed border-zinc-200 p-4 dark:border-zinc-800">
        <Button variant="outline" className="rounded-xl">Cancelar</Button>
        <Button onClick={handleSave} className="rounded-xl bg-zinc-900 text-zinc-50 hover:bg-zinc-800 dark:bg-zinc-50 dark:text-zinc-900 dark:hover:bg-zinc-100">
          Guardar Cambios
        </Button>
      </div>
    </div>
  );
}
