'use client';

import { Link, useLocation } from 'react-router-dom';
import { useMemo, useState, useEffect } from 'react';
import { ChevronDown, LogOut, Settings, HelpCircle } from 'lucide-react';
import * as LucideIcons from 'lucide-react';
import { useAuth } from '@/src/shared/auth/auth-provider';
import { siteConfig } from '../../config/site';

interface NormalizedPermission {
    id: number;
    name: string;
    icon: string;
    controlType: string;
    path: string;
    parentId: number | null;
    order: number;
    children: NormalizedPermission[];
}

function normalizePermission(p: any): NormalizedPermission {
    return {
        id: p.permissionId ?? p.id ?? p.Id ?? 0,
        name: p.keyName ?? p.title ?? p.Title ?? p.name ?? '',
        icon: p.icon ?? p.Icon ?? '',
        controlType: p.controlType ?? p.ControlType ?? '',
        path: p.path ?? p.Path ?? '',
        parentId: p.parentId ?? p.ParentId ?? null,
        order: p.order ?? p.Order ?? 0,
        children: Array.isArray(p.children ?? p.Children)
            ? (p.children ?? p.Children).map(normalizePermission)
            : [],
    };
}

function buildPermissionsTree(rawPermissions: any[]): NormalizedPermission[] {
    const normalized = rawPermissions.map(normalizePermission);
    
    // Check if permissions already have a hierarchy
    const hasExistingHierarchy = normalized.some(p => p.children && p.children.length > 0);
    if (hasExistingHierarchy) {
        return normalized.sort((a, b) => a.order - b.order);
    }
    
    // Build tree from flat list
    const map = new Map<number, NormalizedPermission>();
    const roots: NormalizedPermission[] = [];
    
    normalized.forEach(p => {
        map.set(p.id, { ...p, children: [] });
    });
    
    normalized.forEach(p => {
        const mapped = map.get(p.id)!;
        if (p.parentId === null || !map.has(p.parentId)) {
            roots.push(mapped);
        } else {
            const parent = map.get(p.parentId)!;
            parent.children.push(mapped);
        }
    });
    
    const sortTree = (nodes: NormalizedPermission[]) => {
        nodes.sort((a, b) => a.order - b.order);
        nodes.forEach(node => {
            if (node.children.length > 0) {
                sortTree(node.children);
            }
        });
    };
    
    sortTree(roots);
    return roots;
}

const getIcon = (iconName: string | null | undefined): LucideIcons.LucideIcon => {
    if (!iconName) return HelpCircle;
    
    // Normalize casing (e.g. "layout-dashboard" to "LayoutDashboard")
    const pascalName = iconName
        .split(/[-_ ]+/)
        .map(part => part.charAt(0).toUpperCase() + part.slice(1))
        .join('');

    const Icon = (LucideIcons as any)[pascalName] || (LucideIcons as any)[iconName];
    return Icon || HelpCircle;
};

type SidebarProps = {
    permissions?: any[]
}

export function SidebarContent({ permissions = [] }: { permissions: any[] }) {
    const { logout } = useAuth();
    const location = useLocation();
    const pathname = location.pathname;
    
    // Build tree representation of permissions
    const roots = useMemo(() => buildPermissionsTree(permissions), [permissions]);

    // Accordion state for parent groups
    const [openGroups, setOpenGroups] = useState<Record<number, boolean>>({});

    // Initialize accordion groups as open if they contain the active sub-item
    useEffect(() => {
        setOpenGroups(prev => {
            const updated = { ...prev };
            roots.forEach(root => {
                if (root.children.length > 0) {
                    const isChildActive = root.children.some(child => pathname.startsWith(child.path));
                    const isParentActive = pathname.startsWith(root.path);
                    // Only open group if not already set, to avoid overriding user toggle behavior
                    if (updated[root.id] === undefined) {
                        updated[root.id] = isChildActive || isParentActive;
                    }
                }
            });
            return updated;
        });
    }, [roots, pathname]);

    const toggleGroup = (id: number) => {
        setOpenGroups(prev => ({ ...prev, [id]: !prev[id] }));
    };

    return (
        <div className="flex flex-col h-full bg-white dark:bg-zinc-900">
            <div className="p-6">
                <h2 className="text-xl font-bold text-zinc-900 dark:text-zinc-50 tracking-tight">{siteConfig.name}</h2>
            </div>

            <nav className="flex-1 px-4 space-y-1 overflow-y-auto">
                {roots.map((node, index) => {
                    const Icon = getIcon(node.icon);
                    const hasChildren = node.children.length > 0;
                    
                    if (!hasChildren) {
                        const isActive = pathname === node.path || (node.path !== '/dashboard' && pathname.startsWith(node.path));
                        return (
                            <Link
                                key={`${node.id}-${index}`}
                                to={node.path}
                                className={`flex items-center gap-3 px-3 py-2 rounded-lg text-sm font-medium transition-colors ${isActive
                                    ? 'bg-zinc-100 dark:bg-zinc-800 text-zinc-900 dark:text-zinc-50'
                                    : 'text-zinc-600 dark:text-zinc-400 hover:bg-zinc-50 dark:hover:bg-zinc-800/50 hover:text-zinc-900 dark:hover:text-zinc-50'
                                    }`}
                            >
                                <Icon className="w-5 h-5" />
                                {node.name}
                            </Link>
                        );
                    }

                    // Collapsible accordion group (e.g. Inventario, Administración)
                    const isOpen = !!openGroups[node.id];
                    const isParentActive = node.children.some(child => pathname.startsWith(child.path)) || pathname === node.path;

                    return (
                        <div key={`${node.id}-${index}`} className="space-y-1">
                            <button
                                type="button"
                                onClick={() => toggleGroup(node.id)}
                                className={`w-full flex items-center gap-3 px-3 py-2 rounded-lg text-sm font-medium transition-colors ${isParentActive
                                    ? 'bg-zinc-100 dark:bg-zinc-800 text-zinc-900 dark:text-zinc-50'
                                    : 'text-zinc-600 dark:text-zinc-400 hover:bg-zinc-50 dark:hover:bg-zinc-800/50 hover:text-zinc-900 dark:hover:text-zinc-50'
                                    }`}
                            >
                                <Icon className="w-5 h-5" />
                                <span className="flex-1 text-left">{node.name}</span>
                                <ChevronDown className={`w-4 h-4 transition-transform ${isOpen ? 'rotate-180' : ''}`} />
                            </button>

                            {isOpen && (
                                <div className="ml-4 space-y-1 border-l border-zinc-200 dark:border-zinc-800 pl-3">
                                    {node.children.map((child, childIndex) => {
                                        const isChildActive = pathname === child.path || pathname.startsWith(child.path + '/');
                                        return (
                                            <Link
                                                key={`${child.id}-${childIndex}`}
                                                to={child.path}
                                                className={`block px-3 py-2 rounded-lg text-sm transition-colors ${isChildActive
                                                    ? 'bg-zinc-100 dark:bg-zinc-800 text-zinc-900 dark:text-zinc-50 font-medium'
                                                    : 'text-zinc-600 dark:text-zinc-400 hover:bg-zinc-50 dark:hover:bg-zinc-800/50 hover:text-zinc-900 dark:hover:text-zinc-50'
                                                    }`}
                                            >
                                                {child.name}
                                            </Link>
                                        );
                                    })}
                                </div>
                            )}
                        </div>
                    );
                })}
            </nav>

            {/* Hardcoded bottom options: Configuración & Logout */}
            <div className="p-4 border-t border-zinc-200 dark:border-zinc-800 space-y-1">
                <Link
                    to="/configuracion"
                    className={`flex items-center gap-3 px-3 py-2 rounded-lg text-sm font-medium transition-colors ${pathname === '/configuracion'
                        ? 'bg-zinc-100 dark:bg-zinc-800 text-zinc-900 dark:text-zinc-50'
                        : 'text-zinc-600 dark:text-zinc-400 hover:bg-zinc-50 dark:hover:bg-zinc-800/50 hover:text-zinc-900 dark:hover:text-zinc-50'
                        }`}
                >
                    <Settings className="w-5 h-5" />
                    Configuración
                </Link>
                <button
                    type="button"
                    onClick={logout}
                    className="w-full flex items-center gap-3 px-3 py-2 rounded-lg text-sm font-medium text-zinc-600 dark:text-zinc-400 hover:bg-red-50 dark:hover:bg-red-900/20 hover:text-red-600 dark:hover:text-red-400 transition-colors"
                >
                    <LogOut className="w-5 h-5" />
                    Logout
                </button>
            </div>
        </div>
    );
}

export default function Sidebar({ permissions = [] }: SidebarProps) {
    return (
        <aside className="hidden md:flex w-64 bg-white dark:bg-zinc-900 border-r border-zinc-200 dark:border-zinc-800 flex-col h-[calc(100vh-3.5rem)] sticky top-[3.5rem]">
            <SidebarContent permissions={permissions} />
        </aside>
    );
}
