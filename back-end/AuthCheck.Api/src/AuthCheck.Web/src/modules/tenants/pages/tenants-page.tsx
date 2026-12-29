import React, { useState, useEffect } from "react";
import { useAuth } from "@/src/shared/auth/auth-provider";
import { toast } from "sonner";
import { Button } from "@/src/shared/ui/button";
import { Input } from "@/src/shared/ui/input";
import { Label } from "@/src/shared/ui/label";
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from "@/src/shared/ui/card";
import {
  Table,
  TableHeader,
  TableBody,
  TableRow,
  TableHead,
  TableCell,
} from "@/src/shared/ui/table";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/src/shared/ui/dialog";
import { ShieldAlert, Plus, Search, Loader2, Globe, Hash, Building2, UserPlus, KeyRound } from "lucide-react";

const MASTER_TENANT_ID = "4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11";

interface Tenant {
  id: string;
  name: string;
  code: string;
  domain: string;
  createdAt: string;
}

function getTenantIdFromToken(token: string | null): string | null {
  if (!token) return null;
  try {
    const base64Url = token.split(".")[1];
    if (!base64Url) return null;
    const base64 = base64Url.replace(/-/g, "+").replace(/_/g, "/");
    const jsonPayload = decodeURIComponent(
      window.atob(base64)
        .split("")
        .map((c) => "%" + ("00" + c.charCodeAt(0).toString(16)).slice(-2))
        .join("")
    );
    const payload = JSON.parse(jsonPayload);
    return payload.tenant_id || payload.TenantId || null;
  } catch (e) {
    console.error("Error decoding JWT token:", e);
    return null;
  }
}

export default function TenantsPage() {
  const { accessToken, isLoading: authLoading } = useAuth();
  const [tenants, setTenants] = useState<Tenant[]>([]);
  const [loading, setLoading] = useState(true);
  const [searchTerm, setSearchTerm] = useState("");
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [submitting, setSubmitting] = useState(false);

  const [form, setForm] = useState({
    name: "",
    code: "",
    domain: "",
    adminEmail: "",
    adminPassword: "",
  });

  const tenantId = getTenantIdFromToken(accessToken);
  const isAuthorized = tenantId?.toLowerCase() === MASTER_TENANT_ID.toLowerCase();

  const fetchTenants = async () => {
    if (!accessToken) return;
    setLoading(true);
    try {
      const response = await fetch("/api/tenants", {
        headers: {
          "Authorization": `Bearer ${accessToken}`,
        },
      });
      if (!response.ok) {
        if (response.status === 403) {
          toast.error("No autorizado para ver la lista de clientes.");
        } else {
          toast.error("Error al cargar la lista de clientes.");
        }
        return;
      }
      const data = await response.json();
      setTenants(data);
    } catch (error) {
      console.error("Error fetching tenants:", error);
      toast.error("Ocurrió un error al conectar con el servidor.");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    if (isAuthorized) {
      fetchTenants();
    }
  }, [isAuthorized, accessToken]);

  const handleCodeChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const val = e.target.value.toUpperCase().replace(/[^A-Z0-9]/g, "");
    setForm((prev) => ({ ...prev, code: val }));
  };

  const handleCreateTenant = async (e: React.FormEvent) => {
    e.preventDefault();

    if (
      !form.name.trim() ||
      !form.code.trim() ||
      !form.domain.trim() ||
      !form.adminEmail.trim() ||
      !form.adminPassword.trim()
    ) {
      toast.warning("Por favor, completa todos los campos.");
      return;
    }

    if (form.code.length < 3) {
      toast.warning("El código del tenant debe tener al menos 3 caracteres.");
      return;
    }

    if (form.adminPassword.length < 6) {
      toast.warning("La contraseña del administrador debe tener al menos 6 caracteres.");
      return;
    }

    setSubmitting(true);
    try {
      const response = await fetch("/api/tenants", {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          "Authorization": `Bearer ${accessToken}`,
        },
        body: JSON.stringify(form),
      });

      if (response.ok) {
        toast.success("¡Cliente registrado exitosamente!");
        setIsCreateOpen(false);
        setForm({ name: "", code: "", domain: "", adminEmail: "", adminPassword: "" });
        fetchTenants();
      } else {
        const errData = await response.json().catch(() => ({}));
        toast.error(errData.message || "Error al registrar el cliente.");
      }
    } catch (error) {
      console.error("Error creating tenant:", error);
      toast.error("Ocurrió un error al registrar el cliente.");
    } finally {
      setSubmitting(false);
    }
  };

  if (authLoading) {
    return (
      <div className="flex h-[50vh] items-center justify-center">
        <div className="flex flex-col items-center gap-2">
          <Loader2 className="h-8 w-8 animate-spin text-zinc-500" />
          <p className="text-sm text-zinc-500">Verificando credenciales...</p>
        </div>
      </div>
    );
  }

  if (!isAuthorized) {
    return (
      <div className="flex flex-col items-center justify-center min-h-[60vh] p-6 text-center">
        <Card className="max-w-md border border-red-200/50 bg-white/80 dark:border-red-950/50 dark:bg-zinc-900/50 backdrop-blur-md rounded-2xl shadow-xl">
          <CardHeader className="flex flex-col items-center gap-2 pb-4">
            <div className="p-3 bg-red-100 dark:bg-red-900/30 rounded-full text-red-600 dark:text-red-400">
              <ShieldAlert className="size-10" />
            </div>
            <CardTitle className="text-xl font-bold text-zinc-900 dark:text-zinc-50">
              Acceso Restringido
            </CardTitle>
            <CardDescription className="text-sm text-zinc-600 dark:text-zinc-400">
              Solo los administradores de la plataforma (Master Tenant) tienen permisos para ver y administrar los clientes.
            </CardDescription>
          </CardHeader>
          <CardContent className="pt-2">
            <Button
              onClick={() => (window.location.href = "/dashboard")}
              className="w-full bg-zinc-900 text-white hover:bg-zinc-800 dark:bg-zinc-50 dark:text-zinc-900 dark:hover:bg-zinc-200 rounded-3xl"
            >
              Volver al Panel de Control
            </Button>
          </CardContent>
        </Card>
      </div>
    );
  }

  const filteredTenants = tenants.filter(
    (t) =>
      t.name.toLowerCase().includes(searchTerm.toLowerCase()) ||
      t.code.toLowerCase().includes(searchTerm.toLowerCase()) ||
      t.domain.toLowerCase().includes(searchTerm.toLowerCase())
  );

  return (
    <div className="space-y-6">
      {/* Header section */}
      <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-3xl font-bold tracking-tight text-zinc-900 dark:text-zinc-50 font-heading">
            Clientes y Tenants
          </h1>
          <p className="text-sm text-zinc-600 dark:text-zinc-400 mt-1">
            Administra los entornos aislados de cada organización cliente en la plataforma ERP.
          </p>
        </div>
        <Button
          onClick={() => setIsCreateOpen(true)}
          className="bg-zinc-900 hover:bg-zinc-800 text-white dark:bg-zinc-50 dark:text-zinc-950 dark:hover:bg-zinc-200 rounded-3xl shadow-sm flex items-center gap-2 px-4 py-2 text-sm font-medium transition-transform active:scale-95"
        >
          <Plus className="size-4" />
          Registrar Cliente
        </Button>
      </div>

      {/* Search & Statistics Bar */}
      <div className="flex items-center gap-3 bg-white dark:bg-zinc-900 border border-zinc-200/50 dark:border-zinc-800/50 rounded-2xl p-4 shadow-sm">
        <div className="relative flex-1 max-w-md">
          <Search className="absolute left-3 top-2.5 h-4.5 w-4.5 text-zinc-400 dark:text-zinc-500" />
          <Input
            placeholder="Buscar por nombre, código o dominio..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
            className="pl-10 pr-4 rounded-3xl border-zinc-200 dark:border-zinc-800 bg-zinc-50/50 dark:bg-zinc-950/50 focus-visible:ring-zinc-500/20"
          />
        </div>
        <div className="hidden sm:flex items-center gap-2 text-xs text-zinc-600 dark:text-zinc-400">
          <span className="font-semibold text-zinc-900 dark:text-zinc-100">Total:</span>
          <span>{filteredTenants.length} de {tenants.length} tenants</span>
        </div>
      </div>

      {/* Main Table view */}
      <Card className="border border-zinc-200/50 bg-white dark:border-zinc-800/50 dark:bg-zinc-900/50 rounded-2xl overflow-hidden shadow-sm">
        <CardContent className="p-0">
          {loading ? (
            <div className="p-12 text-center flex flex-col items-center justify-center gap-3">
              <Loader2 className="h-8 w-8 animate-spin text-zinc-400 dark:text-zinc-600" />
              <p className="text-sm text-zinc-500">Cargando base de datos de tenants...</p>
            </div>
          ) : filteredTenants.length > 0 ? (
            <Table>
              <TableHeader className="bg-zinc-50/70 dark:bg-zinc-950/20 border-b border-zinc-200/50 dark:border-zinc-800/50">
                <TableRow>
                  <TableHead className="font-semibold">Cliente / Empresa</TableHead>
                  <TableHead className="font-semibold">Código</TableHead>
                  <TableHead className="font-semibold">Dominio</TableHead>
                  <TableHead className="font-semibold">Fecha de Registro</TableHead>
                  <TableHead className="font-semibold">Estado</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {filteredTenants.map((t) => (
                  <TableRow key={t.id} className="hover:bg-zinc-50/50 dark:hover:bg-zinc-850/50 transition-colors border-b border-zinc-100 dark:border-zinc-800/50">
                    <TableCell className="font-medium text-zinc-900 dark:text-zinc-50 flex items-center gap-2 py-4">
                      <div className="flex h-8 w-8 items-center justify-center rounded-lg bg-zinc-100 dark:bg-zinc-800 text-zinc-800 dark:text-zinc-200 font-bold text-xs uppercase">
                        {t.name.substring(0, 2)}
                      </div>
                      {t.name}
                    </TableCell>
                    <TableCell>
                      <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-zinc-100 dark:bg-zinc-800 text-zinc-800 dark:text-zinc-200">
                        {t.code}
                      </span>
                    </TableCell>
                    <TableCell className="text-zinc-600 dark:text-zinc-400">{t.domain}</TableCell>
                    <TableCell className="text-zinc-650 dark:text-zinc-450">
                      {new Date(t.createdAt).toLocaleDateString("es-ES", {
                        year: "numeric",
                        month: "long",
                        day: "numeric",
                      })}
                    </TableCell>
                    <TableCell>
                      <span className="inline-flex items-center gap-1 text-xs font-semibold text-emerald-700 dark:text-emerald-400">
                        <span className="h-1.5 w-1.5 rounded-full bg-emerald-500 animate-pulse" />
                        Activo
                      </span>
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          ) : (
            <div className="p-16 text-center">
              <Building2 className="mx-auto h-12 w-12 text-zinc-400 dark:text-zinc-600 mb-3" />
              <h3 className="text-sm font-semibold text-zinc-900 dark:text-zinc-100">No se encontraron clientes</h3>
              <p className="mt-1 text-sm text-zinc-600 dark:text-zinc-400">
                {searchTerm ? "Prueba ajustando los filtros de búsqueda." : "Registra un nuevo tenant para comenzar."}
              </p>
            </div>
          )}
        </CardContent>
      </Card>

      {/* Create Tenant Dialog */}
      <Dialog open={isCreateOpen} onOpenChange={setIsCreateOpen}>
        <DialogContent className="max-w-lg rounded-3xl border border-zinc-250 dark:border-zinc-800 bg-white dark:bg-zinc-950 p-6 shadow-2xl">
          <DialogHeader className="pb-4 border-b border-zinc-100 dark:border-zinc-850">
            <DialogTitle className="text-xl font-bold text-zinc-900 dark:text-zinc-50 flex items-center gap-2">
              <Building2 className="size-5 text-zinc-800 dark:text-zinc-200" />
              Registrar Nuevo Cliente (Tenant)
            </DialogTitle>
            <DialogDescription className="text-zinc-550 dark:text-zinc-400 text-xs">
              Crea un nuevo tenant y configura su base de datos. Se clonará la estructura de permisos y se generará una cuenta administradora.
            </DialogDescription>
          </DialogHeader>

          <form onSubmit={handleCreateTenant} className="space-y-4 pt-4">
            <div className="grid grid-cols-2 gap-4">
              <div className="space-y-2">
                <Label htmlFor="name" className="text-xs text-zinc-700 dark:text-zinc-350 flex items-center gap-1.5">
                  <Building2 className="size-3.5 text-zinc-400" />
                  Nombre de la Empresa
                </Label>
                <Input
                  id="name"
                  placeholder="Empresa ABC S.A.C."
                  value={form.name}
                  onChange={(e) => setForm((prev) => ({ ...prev, name: e.target.value }))}
                  required
                  disabled={submitting}
                  className="rounded-3xl"
                />
              </div>

              <div className="space-y-2">
                <Label htmlFor="code" className="text-xs text-zinc-700 dark:text-zinc-350 flex items-center gap-1.5">
                  <Hash className="size-3.5 text-zinc-400" />
                  Código de Tenant (Alfanumérico)
                </Label>
                <Input
                  id="code"
                  placeholder="EMPABC"
                  value={form.code}
                  onChange={handleCodeChange}
                  required
                  disabled={submitting}
                  className="rounded-3xl"
                />
              </div>
            </div>

            <div className="space-y-2">
              <Label htmlFor="domain" className="text-xs text-zinc-700 dark:text-zinc-350 flex items-center gap-1.5">
                <Globe className="size-3.5 text-zinc-400" />
                Dominio o Subdominio de Acceso
              </Label>
              <Input
                id="domain"
                placeholder="abc.tuapp.com"
                value={form.domain}
                onChange={(e) => setForm((prev) => ({ ...prev, domain: e.target.value }))}
                required
                disabled={submitting}
                className="rounded-3xl"
              />
            </div>

            <div className="border-t border-zinc-100 dark:border-zinc-850 my-4 pt-4 space-y-3">
              <h4 className="text-xs font-semibold text-zinc-800 dark:text-zinc-200 flex items-center gap-2">
                <UserPlus className="size-4 text-zinc-400" />
                Credenciales del Administrador del Tenant
              </h4>

              <div className="grid grid-cols-2 gap-4">
                <div className="space-y-2">
                  <Label htmlFor="adminEmail" className="text-xs text-zinc-700 dark:text-zinc-350">
                    Correo del Administrador
                  </Label>
                  <Input
                    id="adminEmail"
                    type="email"
                    placeholder="admin@empabc.com"
                    value={form.adminEmail}
                    onChange={(e) => setForm((prev) => ({ ...prev, adminEmail: e.target.value }))}
                    required
                    disabled={submitting}
                    className="rounded-3xl"
                  />
                </div>

                <div className="space-y-2">
                  <Label htmlFor="adminPassword" className="text-xs text-zinc-700 dark:text-zinc-350 flex items-center gap-1">
                    <KeyRound className="size-3.5 text-zinc-400" />
                    Contraseña
                  </Label>
                  <Input
                    id="adminPassword"
                    type="password"
                    placeholder="••••••••"
                    value={form.adminPassword}
                    onChange={(e) => setForm((prev) => ({ ...prev, adminPassword: e.target.value }))}
                    required
                    disabled={submitting}
                    className="rounded-3xl"
                  />
                </div>
              </div>
            </div>

            <DialogFooter className="pt-4 border-t border-zinc-100 dark:border-zinc-850 gap-2 sm:gap-0">
              <Button
                type="button"
                variant="outline"
                onClick={() => setIsCreateOpen(false)}
                disabled={submitting}
                className="rounded-3xl border-zinc-200 dark:border-zinc-800"
              >
                Cancelar
              </Button>
              <Button
                type="submit"
                disabled={submitting}
                className="bg-zinc-900 hover:bg-zinc-800 text-white dark:bg-zinc-50 dark:text-zinc-950 dark:hover:bg-zinc-200 rounded-3xl"
              >
                {submitting ? (
                  <>
                    <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                    Registrando...
                  </>
                ) : (
                  "Registrar Tenant"
                )}
              </Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>
    </div>
  );
}
