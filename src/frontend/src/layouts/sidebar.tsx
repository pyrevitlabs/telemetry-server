import {
  Activity,
  Command,
  LayoutDashboard,
  Menu,
  Puzzle,
  Users,
  X,
} from 'lucide-react'
import { useTranslation } from 'react-i18next'
import { NavLink } from 'react-router-dom'

import { Button } from '@/components/ui/button'
import { cn } from '@/lib/utils'
import { useUiStore } from '@/stores/ui-store'

const navItems = [
  { to: '/overview', label: 'nav.overview', icon: LayoutDashboard },
  { to: '/plugins', label: 'nav.plugins', icon: Puzzle },
  { to: '/commands', label: 'nav.commands', icon: Command },
  { to: '/users', label: 'nav.users', icon: Users },
  { to: '/events', label: 'nav.events', icon: Activity },
] as const

function NavItems({ onNavigate }: { onNavigate?: () => void }) {
  const { t } = useTranslation()
  return (
    <nav className="flex flex-col gap-1 p-3">
      {navItems.map((item) => (
        <NavLink
          key={item.to}
          to={item.to}
          onClick={onNavigate}
          className={({ isActive }) =>
            cn(
              'flex items-center gap-3 rounded-lg px-3 py-2 text-sm font-medium transition-colors',
              isActive
                ? 'bg-sidebar-accent text-sidebar-accent-foreground'
                : 'text-sidebar-foreground/70 hover:bg-sidebar-accent/60 hover:text-sidebar-foreground',
            )
          }
        >
          <item.icon className="size-4" />
          {t(item.label)}
        </NavLink>
      ))}
    </nav>
  )
}

function SidebarBrand() {
  const { t } = useTranslation()
  return (
    <div className="flex items-center gap-2">
      <img src="/pyrevit-logo.png" alt="" width={32} height={32} className="size-8 shrink-0" />
      <div>
        <p className="text-sm font-semibold leading-none">pyRevit</p>
        <p className="text-xs text-muted-foreground">{t('common.telemetry')}</p>
      </div>
    </div>
  )
}

export function Sidebar() {
  const { t } = useTranslation()
  const open = useUiStore((state) => state.sidebarOpen)
  const setSidebarOpen = useUiStore((state) => state.setSidebarOpen)

  return (
    <>
      <aside className="hidden w-60 shrink-0 border-r border-sidebar-border bg-sidebar md:flex md:flex-col">
        <div className="flex h-14 items-center border-b border-sidebar-border px-4">
          <SidebarBrand />
        </div>
        <NavItems />
      </aside>

      {open ? (
        <div className="fixed inset-0 z-40 md:hidden">
          <button
            type="button"
            className="absolute inset-0 bg-black/50"
            aria-label={t('nav.close')}
            onClick={() => setSidebarOpen(false)}
          />
          <aside className="relative z-50 flex h-full w-72 flex-col bg-sidebar shadow-xl">
            <div className="flex h-14 items-center justify-between border-b border-sidebar-border px-4">
              <SidebarBrand />
              <Button
                variant="ghost"
                size="icon"
                aria-label={t('nav.close')}
                onClick={() => setSidebarOpen(false)}
              >
                <X className="size-4" />
              </Button>
            </div>
            <NavItems onNavigate={() => setSidebarOpen(false)} />
          </aside>
        </div>
      ) : null}
    </>
  )
}

export function MobileMenuButton() {
  const { t } = useTranslation()
  const toggleSidebar = useUiStore((state) => state.toggleSidebar)
  return (
    <Button variant="ghost" size="icon" className="md:hidden" onClick={toggleSidebar}>
      <Menu className="size-4" />
      <span className="sr-only">{t('nav.open')}</span>
    </Button>
  )
}
