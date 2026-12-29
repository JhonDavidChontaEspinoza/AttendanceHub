"use client"

import { useState } from "react"
import Sidebar from "@/src/shared/ui/layout/sidebar"
import Topbar from "@/src/shared/ui/layout/topbar"

type DashboardShellProps = {
  children: React.ReactNode
  currentUserName?: string | null
  permissions?: any[]
}

export default function DashboardShell({ children, currentUserName, permissions = [] }: DashboardShellProps) {
  const [isSidebarVisible, setIsSidebarVisible] = useState(true)

  return (
    <div className="min-h-screen bg-zinc-50 dark:bg-black">
      <Topbar
        isSidebarVisible={isSidebarVisible}
        currentUserName={currentUserName}
        permissions={permissions}
        onToggleSidebar={() => setIsSidebarVisible((prev) => !prev)}
      />

      <div className="flex min-h-[calc(100vh-3.5rem)]">
        {isSidebarVisible ? <Sidebar permissions={permissions} /> : null}
        <main className="flex-1 p-8">{children}</main>
      </div>
    </div>
  )
}
