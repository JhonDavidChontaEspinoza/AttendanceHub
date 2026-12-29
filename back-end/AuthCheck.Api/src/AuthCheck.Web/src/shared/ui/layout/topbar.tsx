"use client"

import { useEffect, useState } from "react"
import { LogOut, Menu, Moon, Settings, Sun, User } from "lucide-react"
import { Link, useLocation } from "react-router-dom"
import { useTheme } from "next-themes"
import { Avatar, AvatarFallback } from "@/src/shared/ui/avatar"
import { Button } from "@/src/shared/ui/button"
import { useAuth } from "@/src/shared/auth/auth-provider"
import { NotificationBell } from "@/src/modules/notifications/components/notification-bell"
import {
    DropdownMenu,
    DropdownMenuContent,
    DropdownMenuItem,
    DropdownMenuLabel,
    DropdownMenuSeparator,
    DropdownMenuTrigger,
} from "@/src/shared/ui/dropdown-menu"
import { Sheet, SheetContent, SheetTitle, SheetTrigger } from "@/src/shared/ui/sheet"
import { SidebarContent } from "@/src/shared/ui/layout/sidebar"
import { siteConfig } from "../../config/site"

type TopbarProps = {
    onToggleSidebar: () => void
    isSidebarVisible: boolean
    currentUserName?: string | null
    permissions?: any[]
}

function getInitials(name?: string | null) {
    if (!name) return "U"

    const words = name
        .split(" ")
        .map((word) => word.trim())
        .filter(Boolean)

    if (!words.length) return "U"

    return words
        .slice(0, 2)
        .map((word) => word[0].toUpperCase())
        .join("")
}

export default function Topbar({ onToggleSidebar, isSidebarVisible, currentUserName, permissions = [] }: TopbarProps) {
    const { logout } = useAuth()
    const { resolvedTheme, setTheme } = useTheme()
    const [mounted, setMounted] = useState(false)
    const [isMobileOpen, setIsMobileOpen] = useState(false)
    const location = useLocation()
    const pathname = location.pathname

    useEffect(() => {
        setMounted(true)
    }, [])

    // Close mobile sidebar on route change
    useEffect(() => {
        setIsMobileOpen(false)
    }, [pathname])

    const isDark = mounted && resolvedTheme === "dark"
    const themeToggleLabel = !mounted
        ? "Cambiar tema"
        : isDark
            ? "Cambiar a modo claro"
            : "Cambiar a modo oscuro"

    return (        
        <header className="h-14 border-b border-zinc-200 bg-white px-3 dark:border-zinc-800 dark:bg-zinc-950 md:sticky md:top-0 md:z-50">
            <div className="flex h-full items-center gap-2">
                <Button
                    type="button"
                    variant="ghost"
                    size="icon"
                    onClick={onToggleSidebar}
                    className="hidden md:flex"
                    aria-label={isSidebarVisible ? "Ocultar sidebar" : "Mostrar sidebar"}
                    title={isSidebarVisible ? "Ocultar sidebar" : "Mostrar sidebar"}
                >
                    <Menu className="h-5 w-5" />
                </Button>

                <Sheet open={isMobileOpen} onOpenChange={setIsMobileOpen}>
                    <SheetTrigger asChild>
                        <Button variant="ghost" size="icon" className="md:hidden" aria-label="Abrir menú">
                            <Menu className="h-5 w-5" />
                        </Button>
                    </SheetTrigger>
                    <SheetContent side="left" className="p-0 w-[280px]">
                        <SheetTitle className="sr-only">Menú de Navegación</SheetTitle>
                        <SidebarContent permissions={permissions} />
                    </SheetContent>
                </Sheet>
                <span className="text-sm font-medium text-zinc-700 dark:text-zinc-200">{siteConfig.name}</span>

                <div className="ml-auto flex items-center gap-3">
                    <NotificationBell />
                    <DropdownMenu>
                        <DropdownMenuTrigger asChild>
                            <button
                                type="button"
                                className="flex items-center gap-2 rounded-md p-1 outline-none hover:bg-zinc-100 focus-visible:ring-2 focus-visible:ring-zinc-400 dark:hover:bg-zinc-900 dark:focus-visible:ring-zinc-600"
                                aria-label="Abrir menú de cuenta"
                            >
                                <Avatar size="sm">
                                    <AvatarFallback>{getInitials(currentUserName)}</AvatarFallback>
                                </Avatar>
                                <span className="hidden max-w-40 truncate text-sm text-zinc-700 dark:text-zinc-200 sm:block">
                                    {currentUserName ?? "Usuario"}
                                </span>
                            </button>
                        </DropdownMenuTrigger>

                        <DropdownMenuContent align="end" className="w-64">
                            <DropdownMenuLabel className="space-y-0.5">
                                <p className="font-semibold">Mi Cuenta</p>
                                <p className="text-xs font-normal text-muted-foreground">
                                    {currentUserName ?? "usuario"}
                                </p>
                            </DropdownMenuLabel>

                            <DropdownMenuSeparator />

                            <DropdownMenuItem onSelect={(event) => event.preventDefault()}>
                                <User className="h-4 w-4" />
                                Perfil
                            </DropdownMenuItem>
                            <DropdownMenuItem asChild>
                                <Link to="/configuracion">
                                    <Settings className="h-4 w-4" />
                                    Configuración
                                </Link>
                            </DropdownMenuItem>

                            <DropdownMenuSeparator />

                            <DropdownMenuItem onClick={logout} variant="destructive">
                                <LogOut className="h-4 w-4" />
                                Cerrar Sesión
                            </DropdownMenuItem>
                        </DropdownMenuContent>
                    </DropdownMenu>

                    <Button
                        type="button"
                        variant="ghost"
                        size="icon"
                        onClick={() => setTheme(isDark ? "light" : "dark")}
                        aria-label={themeToggleLabel}
                        title={themeToggleLabel}
                    >
                        {!mounted ? (
                            <Moon className="h-5 w-5" />
                        ) : isDark ? (
                            <Sun className="h-5 w-5" />
                        ) : (
                            <Moon className="h-5 w-5" />
                        )}
                    </Button>
                </div>
            </div>
        </header>
    )
}
