import { useMemo, useState, useEffect } from "react"
import { Shield, ChevronRight, Save, Loader2, ShieldAlert } from "lucide-react"
import { toast } from "sonner"
import { cn } from "@/src/shared/utils/cn"
import { useAuth } from "@/src/shared/auth/auth-provider"
import { Button } from "@/src/shared/ui/button"
import { Badge } from "@/src/shared/ui/badge"
import { Checkbox } from "@/src/shared/ui/checkbox"
import { Label } from "@/src/shared/ui/label"
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/src/shared/ui/card"
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/src/shared/ui/select"

const MASTER_TENANT_ID = "4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11";

interface PermissionNode {
  id: number
  title: string
  icon?: string | null
  controlType: string
  parentId?: number | null
  order: number
  children?: PermissionNode[]
}

interface Tenant {
  id: string
  name: string
  code: string
  domain: string
  createdAt: string
}

interface Role {
  id: string
  name: string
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

// Helpers recursivos para calcular estados del árbol
function getLeafIds(node: PermissionNode): number[] {
  if (!node.children || node.children.length === 0) {
    return [node.id]
  }
  return node.children.flatMap(getLeafIds)
}

function extractLeafIdsFromNodes(nodes: PermissionNode[]): number[] {
  if (!nodes || nodes.length === 0) return []
  const result: number[] = []
  const stack = [...nodes]
  while (stack.length) {
    const n = stack.pop()
    if (!n) continue
    if (n.children && n.children.length > 0) {
      stack.push(...n.children)
    } else {
      result.push(n.id)
    }
  }
  return result
}

function getAllParentIds(nodes: PermissionNode[]): number[] {
  const result: number[] = []
  const stack = [...nodes]
  while (stack.length) {
    const n = stack.pop()
    if (!n) continue
    if (n.children && n.children.length > 0) {
      result.push(n.id)
      stack.push(...n.children)
    }
  }
  return result
}

// Componente recursivo para cada nodo del árbol de permisos
type PermissionTreeNodeProps = {
  node: PermissionNode
  selectedLeafIds: Set<number>
  onToggle: (node: PermissionNode) => void
  expandedNodes: Set<number>
  onToggleExpand: (nodeId: number) => void
}

function PermissionTreeNode({
  node,
  selectedLeafIds,
  onToggle,
  expandedNodes,
  onToggleExpand,
}: PermissionTreeNodeProps) {
  const hasChildren = node.children && node.children.length > 0
  const leaves = useMemo(() => getLeafIds(node), [node])
  const selectedCount = useMemo(
    () => leaves.filter((id) => selectedLeafIds.has(id)).length,
    [leaves, selectedLeafIds]
  )

  const checkedState = useMemo(() => {
    if (selectedCount === leaves.length) return true
    if (selectedCount > 0) return "indeterminate"
    return false
  }, [selectedCount, leaves])

  const isOpen = expandedNodes.has(node.id)

  return (
    <div className="space-y-1">
      <div className="flex items-center gap-2 py-1.5 px-2 rounded-lg hover:bg-zinc-100 dark:hover:bg-zinc-800/40 transition-colors w-full group">
        {/* Toggle Arrow para nodos padre */}
        <div className="size-6 flex items-center justify-center shrink-0">
          {hasChildren ? (
            <button
              type="button"
              onClick={() => onToggleExpand(node.id)}
              className="p-1 rounded-md text-zinc-500 hover:bg-zinc-200 dark:hover:bg-zinc-800 transition-all duration-200"
            >
              <ChevronRight
                className={cn(
                  "size-4 transition-transform duration-200 text-zinc-600 dark:text-zinc-400",
                  isOpen && "rotate-90 text-zinc-900 dark:text-zinc-100"
                )}
              />
            </button>
          ) : (
            <div className="size-1.5 rounded-full bg-zinc-300 dark:bg-zinc-700 ml-0.5" />
          )}
        </div>

        {/* Checkbox */}
        <Checkbox
          id={`perm-${node.id}`}
          checked={checkedState}
          onCheckedChange={() => onToggle(node)}
        />

        {/* Label */}
        <label
          htmlFor={`perm-${node.id}`}
          className={cn(
            "text-sm cursor-pointer select-none flex-1 truncate py-0.5 pr-2",
            hasChildren
              ? "font-medium text-zinc-800 dark:text-zinc-200"
              : "font-normal text-zinc-600 dark:text-zinc-400"
          )}
        >
          {node.title}
        </label>

        {/* Badge de selección/fracción */}
        {hasChildren && selectedCount > 0 && (
          <Badge
            variant={selectedCount === leaves.length ? "secondary" : "outline"}
            className={cn(
              "text-[10px] font-bold px-1.5 py-0.5 shadow-none shrink-0 transition-colors pointer-events-none select-none rounded-md",
              selectedCount === leaves.length
                ? "bg-emerald-50 text-emerald-700 border-emerald-250 dark:bg-emerald-950/20 dark:text-emerald-400 dark:border-emerald-900/50"
                : "bg-amber-50 text-amber-700 border-amber-250 dark:bg-amber-950/20 dark:text-amber-400 dark:border-amber-900/50"
            )}
          >
            {selectedCount === leaves.length ? "Completo" : `${selectedCount}/${leaves.length}`}
          </Badge>
        )}
      </div>

      {/* Renderizado recursivo de hijos */}
      {hasChildren && isOpen && (
        <div className="pl-6 border-l border-zinc-200 dark:border-zinc-800 ml-5 space-y-1 mt-0.5 mb-1">
          {node.children!.map((child) => (
            <PermissionTreeNode
              key={child.id}
              node={child}
              selectedLeafIds={selectedLeafIds}
              onToggle={onToggle}
              expandedNodes={expandedNodes}
              onToggleExpand={onToggleExpand}
            />
          ))}
        </div>
      )}
    </div>
  )
}

export default function PermissionsPage() {
  const { accessToken, isLoading: authLoading } = useAuth();
  
  const [tenants, setTenants] = useState<Tenant[]>([]);
  const [selectedTenant, setSelectedTenant] = useState<string>("");
  const [roles, setRoles] = useState<Role[]>([]);
  const [selectedRole, setSelectedRole] = useState<string>("");
  
  const [allPermissions, setAllPermissions] = useState<PermissionNode[]>([]);
  const [selectedLeafIds, setSelectedLeafIds] = useState<Set<number>>(new Set());
  const [expandedNodes, setExpandedNodes] = useState<Set<number>>(new Set());
  
  // Loading states
  const [loadingTenants, setLoadingTenants] = useState(false);
  const [loadingRoles, setLoadingRoles] = useState(false);
  const [loadingPermissions, setLoadingPermissions] = useState(false);
  const [isPending, setIsPending] = useState(false);

  const tenantId = getTenantIdFromToken(accessToken);
  const isAuthorized = tenantId?.toLowerCase() === MASTER_TENANT_ID.toLowerCase();

  // 1. Fetch tenants list on mount (only for master tenant admin)
  useEffect(() => {
    if (isAuthorized && accessToken) {
      const fetchTenants = async () => {
        try {
          setLoadingTenants(true);
          const response = await fetch("/api/tenants", {
            headers: {
              "Authorization": `Bearer ${accessToken}`,
            },
          });
          if (response.ok) {
            const data = await response.json();
            setTenants(data);
          } else {
            toast.error("Error al obtener la lista de clientes.");
          }
        } catch (error) {
          console.error("Error fetching tenants:", error);
          toast.error("Error al conectar con el servidor.");
        } finally {
          setLoadingTenants(false);
        }
      };

      fetchTenants();
    }
  }, [isAuthorized, accessToken]);

  // 2. Fetch roles and permission catalog when tenant changes
  const handleTenantChange = (tenantId: string) => {
    setSelectedTenant(tenantId);
    setSelectedRole("");
    setSelectedLeafIds(new Set());
    setRoles([]);
    setAllPermissions([]);

    if (!tenantId) return;

    const loadTenantData = async () => {
      try {
        setLoadingRoles(true);
        setLoadingPermissions(true);

        const rolesPromise = fetch(`/api/roles/by-tenant/${tenantId}`, {
          headers: {
            "Authorization": `Bearer ${accessToken}`,
          },
        });

        const permsPromise = fetch("/api/permissions", {
          headers: {
            "Authorization": `Bearer ${accessToken}`,
            "X-Tenant-Code": tenantId,
          },
        });

        const [rolesRes, permsRes] = await Promise.all([rolesPromise, permsPromise]);

        if (rolesRes.ok) {
          const rolesData = await rolesRes.json();
          setRoles(rolesData);
        } else {
          toast.error("Error al obtener los roles del tenant.");
        }

        if (permsRes.ok) {
          const permsData = await permsRes.json();
          const permsList = permsData.data?.permissions || permsData.permissions || [];
          setAllPermissions(permsList);
          // Expand all by default
          const parentIds = getAllParentIds(permsList);
          setExpandedNodes(new Set(parentIds));
        } else {
          toast.error("Error al obtener el catálogo de permisos.");
        }
      } catch (error) {
        console.error("Error loading tenant roles and permissions:", error);
        toast.error("Error al conectar con el servidor.");
      } finally {
        setLoadingRoles(false);
        setLoadingPermissions(false);
      }
    };

    loadTenantData();
  };

  // 3. Fetch permissions of selected role when role changes
  const handleRoleChange = (roleId: string) => {
    setSelectedRole(roleId);
    if (!roleId) {
      setSelectedLeafIds(new Set());
      return;
    }

    const fetchRolePermissions = async () => {
      try {
        setIsPending(true);
        const response = await fetch(`/api/permissions/by-rolIds?rolIds=${roleId}`, {
          headers: {
            "Authorization": `Bearer ${accessToken}`,
            "X-Tenant-Code": selectedTenant,
          },
        });
        if (response.ok) {
          const data = await response.json();
          console.log("Permisos asignados al rol:", data);
          const assignedTree = data.data?.permissions || data.permissions || [];
          const leafIds = extractLeafIdsFromNodes(assignedTree);
          setSelectedLeafIds(new Set(leafIds));
        } else {
          toast.error("Error al obtener los permisos del rol.");
        }
      } catch (error) {
        console.error("Error fetching role permissions:", error);
        toast.error("Error al conectar con el servidor.");
      } finally {
        setIsPending(false);
      }
    };

    fetchRolePermissions();
  };

  // Alterna selección de un nodo (recursivamente sobre sus hojas)
  const handleToggle = (node: PermissionNode) => {
    setSelectedLeafIds((prev) => {
      const next = new Set(prev)
      const leaves = getLeafIds(node)
      const allSelected = leaves.every((id) => next.has(id))
      if (allSelected) {
        leaves.forEach((id) => next.delete(id))
      } else {
        leaves.forEach((id) => next.add(id))
      }
      return next
    })
  }

  // Expande/colapsa un nodo
  const handleToggleExpand = (nodeId: number) => {
    setExpandedNodes((prev) => {
      const next = new Set(prev)
      if (next.has(nodeId)) {
        next.delete(nodeId)
      } else {
        next.add(nodeId)
      }
      return next
    })
  }

  // Recorre el árbol y recupera los IDs de los padres si alguno de sus hijos está seleccionado
  const getIdsWithParents = (selectedIds: Set<number>, allNodes: PermissionNode[]): number[] => {
    const result = new Set<number>(selectedIds)

    function traverse(node: PermissionNode): boolean {
      let isSelectedOrHasSelectedChild = selectedIds.has(node.id)

      if (node.children && node.children.length > 0) {
        for (const child of node.children) {
          const childIsSelected = traverse(child)
          if (childIsSelected) {
            isSelectedOrHasSelectedChild = true
          }
        }
      }

      if (isSelectedOrHasSelectedChild) {
        result.add(node.id)
      }

      return isSelectedOrHasSelectedChild
    }

    allNodes.forEach((node) => traverse(node))
    return Array.from(result)
  }

  // Guarda la lista de permisos asignados
  const handleSave = async () => {
    if (!selectedRole) {
      toast.error("Por favor, seleccione un rol antes de guardar.")
      return
    }

    try {
      setIsPending(true);
      const fullIdsToSend = getIdsWithParents(selectedLeafIds, allPermissions)
      
      const response = await fetch("/api/permissions/update-role-permissions", {
        method: "PUT",
        headers: {
          "Content-Type": "application/json",
          "Authorization": `Bearer ${accessToken}`,
          "X-Tenant-Code": selectedTenant,
        },
        body: JSON.stringify({
          roleId: selectedRole,
          permissionIds: fullIdsToSend,
        }),
      });

      if (response.ok) {
        toast.success("Matriz de permisos actualizada con éxito.")
      } else {
        const errData = await response.json().catch(() => ({}));
        toast.error(errData.message || "Error al actualizar los permisos del rol.");
      }
    } catch (error) {
      console.error("Error saving permissions:", error);
      toast.error("Error al conectar con el servidor.");
    } finally {
      setIsPending(false);
    }
  }

  const handleRevert = () => {
    if (selectedRole) {
      handleRoleChange(selectedRole);
    }
  };

  if (authLoading) {
    return (
      <div className="flex min-h-[50vh] items-center justify-center">
        <div className="flex flex-col items-center gap-3">
          <Loader2 className="size-8 animate-spin text-zinc-800 dark:text-zinc-200" />
          <span className="text-sm font-medium text-zinc-600 dark:text-zinc-400">Verificando sesión...</span>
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
              Solo los administradores de la plataforma (Master Tenant) tienen permisos para gestionar la matriz de permisos global.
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

  return (
    <div className="space-y-6 max-w-4xl">
      <div>
        <h1 className="text-3xl font-bold tracking-tight text-zinc-900 dark:text-zinc-50 flex items-center gap-2">
          <Shield className="size-8 text-zinc-800 dark:text-zinc-200" />
          Matriz de Permisos por Rol
        </h1>
        <p className="text-sm text-zinc-600 dark:text-zinc-400 mt-1">
          Configura y define el nivel de autorización sobre los módulos del sistema seleccionando la organización y rol correspondientes.
        </p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        {/* Combo de Tenant */}
        <div className="flex flex-col gap-1.5">
          <Label htmlFor="tenant-select" className="text-xs font-semibold text-zinc-550 dark:text-zinc-400 uppercase tracking-wider">
            Organización (Tenant)
          </Label>
          <Select value={selectedTenant} onValueChange={handleTenantChange} disabled={loadingTenants || isPending}>
            <SelectTrigger id="tenant-select" className="w-full bg-white dark:bg-zinc-950 py-2.5 rounded-xl border border-zinc-200 dark:border-zinc-800 shadow-sm">
              <SelectValue placeholder={loadingTenants ? "Cargando organizaciones..." : "Selecciona una organización"} />
            </SelectTrigger>
            <SelectContent className="bg-white dark:bg-zinc-950 border border-zinc-200 dark:border-zinc-800 rounded-xl">
              {tenants.map((tenant) => (
                <SelectItem key={tenant.id} value={tenant.id} className="rounded-lg">
                  {tenant.name} ({tenant.code})
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        </div>

        {/* Combo de Rol */}
        <div className="flex flex-col gap-1.5">
          <Label htmlFor="role-select" className="text-xs font-semibold text-zinc-550 dark:text-zinc-400 uppercase tracking-wider">
            Rol de Usuario
          </Label>
          <Select
            value={selectedRole}
            onValueChange={handleRoleChange}
            disabled={!selectedTenant || loadingRoles || isPending}
          >
            <SelectTrigger id="role-select" className="w-full bg-white dark:bg-zinc-950 py-2.5 rounded-xl border border-zinc-200 dark:border-zinc-800 shadow-sm">
              <SelectValue placeholder={
                !selectedTenant 
                  ? "Primero selecciona una organización" 
                  : loadingRoles 
                    ? "Cargando roles..." 
                    : "Selecciona un rol de la lista"
              } />
            </SelectTrigger>
            <SelectContent className="bg-white dark:bg-zinc-950 border border-zinc-200 dark:border-zinc-800 rounded-xl">
              {roles.map((role) => (
                <SelectItem key={role.id} value={role.id} className="rounded-lg">
                  {role.name}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        </div>
      </div>

      <Card className="border border-zinc-200 dark:border-zinc-800 bg-white dark:bg-zinc-900/50 shadow-md rounded-2xl overflow-hidden">
        <CardContent className="p-6 space-y-6">
          <div className="border border-zinc-200 dark:border-zinc-800 rounded-xl p-4 md:p-6 bg-zinc-50/50 dark:bg-zinc-950/20 min-h-[350px] relative">
            {isPending && (
              <div className="absolute inset-0 bg-white/60 dark:bg-black/60 backdrop-blur-[1.5px] flex items-center justify-center z-10 rounded-xl">
                <div className="flex flex-col items-center gap-2 p-4 bg-white dark:bg-zinc-900 border border-zinc-200 dark:border-zinc-800 rounded-2xl shadow-md">
                  <Loader2 className="size-6 text-zinc-600 dark:text-zinc-400 animate-spin" />
                  <span className="text-xs text-zinc-600 dark:text-zinc-400 font-medium">Actualizando matriz...</span>
                </div>
              </div>
            )}

            {!selectedTenant ? (
              <div className="h-[300px] flex flex-col items-center justify-center text-center p-6 border border-dashed border-zinc-250 dark:border-zinc-800 rounded-xl bg-white/40 dark:bg-zinc-900/5">
                <Shield className="size-10 text-zinc-400 dark:text-zinc-600 mb-2 stroke-1" />
                <h3 className="text-sm font-semibold text-zinc-700 dark:text-zinc-300">Selecciona una Organización</h3>
                <p className="text-xs text-zinc-550 dark:text-zinc-400 mt-1 max-w-[280px]">
                  Elige un tenant y luego su respectivo rol de usuario para cargar y configurar su árbol de permisos.
                </p>
              </div>
            ) : !selectedRole ? (
              <div className="h-[300px] flex flex-col items-center justify-center text-center p-6 border border-dashed border-zinc-250 dark:border-zinc-800 rounded-xl bg-white/40 dark:bg-zinc-900/5">
                <Shield className="size-10 text-zinc-400 dark:text-zinc-600 mb-2 stroke-1" />
                <h3 className="text-sm font-semibold text-zinc-700 dark:text-zinc-300">Sin Rol Seleccionado</h3>
                <p className="text-xs text-zinc-550 dark:text-zinc-400 mt-1 max-w-[280px]">
                  Elige un rol en la parte superior para ver su árbol de permisos correspondientes.
                </p>
              </div>
            ) : loadingPermissions ? (
              <div className="h-[300px] flex items-center justify-center text-center text-zinc-550 dark:text-zinc-400">
                <Loader2 className="size-6 text-zinc-650 dark:text-zinc-450 animate-spin mr-2" />
                <span>Cargando catálogo de permisos...</span>
              </div>
            ) : allPermissions.length === 0 ? (
              <div className="h-[300px] flex items-center justify-center text-center text-zinc-550 dark:text-zinc-400">
                No hay permisos registrados en el sistema.
              </div>
            ) : (
              <div className="space-y-4">
                <div className="flex justify-between items-center pb-3 border-b border-zinc-200 dark:border-zinc-800">
                  <span className="text-xs font-semibold text-zinc-550 dark:text-zinc-400 uppercase tracking-wider">
                    Estructura del Árbol de Permisos
                  </span>
                  <Badge variant="outline" className="text-[10px] font-bold px-2 py-0.5 border-zinc-250 dark:border-zinc-800 rounded-lg">
                    Hojas Seleccionadas: {selectedLeafIds.size}
                  </Badge>
                </div>
                <div className="space-y-2 max-h-[500px] overflow-y-auto pr-2 py-1 scrollbar-thin scrollbar-thumb-zinc-200 dark:scrollbar-thumb-zinc-800">
                  {allPermissions.map((node) => (
                    <PermissionTreeNode
                      key={node.id}
                      node={node}
                      selectedLeafIds={selectedLeafIds}
                      onToggle={handleToggle}
                      expandedNodes={expandedNodes}
                      onToggleExpand={handleToggleExpand}
                    />
                  ))}
                </div>
              </div>
            )}
          </div>

          <div className="flex justify-end gap-3 pt-2">
            <Button
              type="button"
              variant="outline"
              onClick={handleRevert}
              disabled={isPending || !selectedRole}
              className="rounded-xl border-zinc-200 dark:border-zinc-800"
            >
              Revertir Cambios
            </Button>
            <Button
              type="button"
              onClick={handleSave}
              disabled={isPending || !selectedRole}
              className="px-6 rounded-xl bg-zinc-900 text-white hover:bg-zinc-800 dark:bg-zinc-50 dark:text-zinc-950 dark:hover:bg-zinc-200"
            >
              {isPending ? (
                <>
                  <Loader2 className="size-4 mr-2 animate-spin" />
                  Guardando...
                </>
              ) : (
                <>
                  <Save className="size-4 mr-2" />
                  Guardar
                </>
              )}
            </Button>
          </div>
        </CardContent>
      </Card>
    </div>
  )
}
