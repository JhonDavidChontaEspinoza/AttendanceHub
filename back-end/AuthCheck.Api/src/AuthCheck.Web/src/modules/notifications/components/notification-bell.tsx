import { Bell } from "lucide-react"

export function NotificationBell() {
  return (
    <button className="relative p-1 rounded-md hover:bg-zinc-100 dark:hover:bg-zinc-900">
      <Bell className="h-5 w-5 text-zinc-700 dark:text-zinc-200" />
      <span className="absolute top-1 right-1 h-2 w-2 rounded-full bg-red-600"></span>
    </button>
  )
}
