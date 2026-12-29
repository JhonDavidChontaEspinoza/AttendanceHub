import { useState } from "react";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { zodResolver } from "@hookform/resolvers/zod";
import { toast } from "sonner";
import { Shield, Eye, EyeOff, Loader2 } from "lucide-react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "@/src/shared/auth/auth-provider";
import { Card, CardHeader, CardTitle, CardDescription, CardContent, CardFooter } from "@/src/shared/ui/card";
import { Input } from "@/src/shared/ui/input";
import { Label } from "@/src/shared/ui/label";
import { Button } from "@/src/shared/ui/button";

const loginSchema = z.object({
  username: z.string().min(3, "El usuario debe tener al menos 3 caracteres"),
  password: z.string().min(4, "La contraseña debe tener al menos 4 caracteres"),
});

type LoginFormValues = z.infer<typeof loginSchema>;

export default function LoginPage() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const [showPassword, setShowPassword] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<LoginFormValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      username: "",
      password: "",
    },
  });

  const onSubmit = async (values: LoginFormValues) => {
    setIsSubmitting(true);
    try {
      await login(values.username, values.password);
      toast.success("¡Inicio de sesión correcto!", {
        description: "Bienvenido al panel de control.",
      });
      navigate("/dashboard");
    } catch (error: any) {
      toast.error("Error de autenticación", {
        description: error.message || "Credenciales inválidas, intente nuevamente.",
      });
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div className="relative flex min-h-screen flex-col items-center justify-center overflow-hidden bg-radial from-zinc-100 to-zinc-200 p-4 dark:from-zinc-900 dark:to-zinc-950">
      {/* Decorative background grid and shapes */}
      <div className="absolute inset-0 z-0 bg-[linear-gradient(to_right,#8080800a_1px,transparent_1px),linear-gradient(to_bottom,#8080800a_1px,transparent_1px)] bg-[size:14px_24px] [mask-image:radial-gradient(ellipse_60%_50%_at_50%_0%,#000_70%,transparent_100%)]" />
      
      <div className="absolute top-[-10%] left-[-10%] h-[30rem] w-[30rem] rounded-full bg-violet-400/20 blur-[120px] dark:bg-violet-600/10" />
      <div className="absolute bottom-[-10%] right-[-10%] h-[30rem] w-[30rem] rounded-full bg-indigo-400/20 blur-[120px] dark:bg-indigo-600/10" />

      <div className="relative z-10 w-full max-w-[420px] transition-all duration-300">
        {/* Brand header */}
        <div className="mb-6 flex flex-col items-center gap-2 text-center">
          <div className="flex size-12 items-center justify-center rounded-2xl bg-zinc-900 text-zinc-50 shadow-md ring-1 ring-zinc-800/10 dark:bg-zinc-50 dark:text-zinc-900 dark:ring-white/10">
            <Shield className="size-6" />
          </div>
          <h1 className="text-3xl font-extrabold tracking-tight text-zinc-900 dark:text-zinc-50">
            AuthCheck
          </h1>
          <p className="text-sm text-zinc-600 dark:text-zinc-400">
            Servicio de Control de Acceso y Gestión de Tenants
          </p>
        </div>

        <Card className="border border-zinc-200/50 bg-white/70 backdrop-blur-md dark:border-zinc-800/50 dark:bg-zinc-900/70 shadow-2xl">
          <CardHeader className="space-y-1">
            <CardTitle className="text-xl font-bold tracking-tight">
              Iniciar Sesión
            </CardTitle>
            <CardDescription>
              Ingresa tus credenciales para acceder a la administración.
            </CardDescription>
          </CardHeader>
          
          <form onSubmit={handleSubmit(onSubmit)}>
            <CardContent className="space-y-4">
              <div className="space-y-2">
                <Label htmlFor="username">Usuario</Label>
                <Input
                  id="username"
                  type="text"
                  placeholder="Administrador o correo"
                  autoComplete="username"
                  aria-invalid={!!errors.username}
                  className="rounded-xl border-zinc-200/80 bg-white/50 focus-visible:ring-violet-500/30 dark:border-zinc-800/80 dark:bg-zinc-950/50"
                  {...register("username")}
                />
                {errors.username && (
                  <p className="text-xs font-medium text-red-500 dark:text-red-400">
                    {errors.username.message}
                  </p>
                )}
              </div>

              <div className="space-y-2">
                <div className="flex items-center justify-between">
                  <Label htmlFor="password">Contraseña</Label>
                  <a
                    href="#recovery"
                    onClick={(e) => {
                      e.preventDefault();
                      toast.info("Recuperación de contraseña", {
                        description: "Contacta al administrador del sistema.",
                      });
                    }}
                    className="text-xs text-violet-600 hover:underline dark:text-violet-400"
                  >
                    ¿Olvidaste tu contraseña?
                  </a>
                </div>
                <div className="relative">
                  <Input
                    id="password"
                    type={showPassword ? "text" : "password"}
                    placeholder="••••••••"
                    autoComplete="current-password"
                    aria-invalid={!!errors.password}
                    className="rounded-xl border-zinc-200/80 bg-white/50 pr-10 focus-visible:ring-violet-500/30 dark:border-zinc-800/80 dark:bg-zinc-950/50"
                    {...register("password")}
                  />
                  <button
                    type="button"
                    onClick={() => setShowPassword(!showPassword)}
                    className="absolute right-3 top-1/2 -translate-y-1/2 text-zinc-500 hover:text-zinc-700 dark:text-zinc-400 dark:hover:text-zinc-200"
                    aria-label={showPassword ? "Ocultar contraseña" : "Mostrar contraseña"}
                  >
                    {showPassword ? <EyeOff className="size-4" /> : <Eye className="size-4" />}
                  </button>
                </div>
                {errors.password && (
                  <p className="text-xs font-medium text-red-500 dark:text-red-400">
                    {errors.password.message}
                  </p>
                )}
              </div>
            </CardContent>

            <CardFooter className="flex flex-col gap-2">
              <Button
                type="submit"
                disabled={isSubmitting}
                className="w-full cursor-pointer rounded-xl bg-zinc-900 hover:bg-zinc-800 text-zinc-50 dark:bg-zinc-50 dark:hover:bg-zinc-100 dark:text-zinc-900 transition-colors py-2 flex items-center justify-center gap-2 shadow-md"
              >
                {isSubmitting ? (
                  <>
                    <Loader2 className="size-4 animate-spin" />
                    Autenticando...
                  </>
                ) : (
                  "Ingresar"
                )}
              </Button>
            </CardFooter>
          </form>
        </Card>
        
        {/* Footer info */}
        <div className="mt-8 text-center text-xs text-zinc-500 dark:text-zinc-400">
          <span>&copy; {new Date().getFullYear()} AuthCheck Corporation. Todos los derechos reservados.</span>
        </div>
      </div>
    </div>
  );
}
