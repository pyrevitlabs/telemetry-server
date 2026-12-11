import { Outlet } from 'react-router-dom'

import { Header } from '@/layouts/header'
import { Sidebar } from '@/layouts/sidebar'

export function DashboardLayout() {
  return (
    <div className="flex min-h-svh bg-background">
      <Sidebar />
      <div className="flex min-w-0 flex-1 flex-col">
        <Header />
        <main className="flex-1 px-4 py-4 md:px-6 md:py-6">
          <Outlet />
        </main>
      </div>
    </div>
  )
}
