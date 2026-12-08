import { Navigate, Route, Routes } from 'react-router-dom'

import { DashboardLayout } from '@/layouts/dashboard-layout'
import { CommandsPage } from '@/features/commands/pages/commands-page'
import { CommandDetailPage } from '@/features/commands/pages/command-detail-page'
import { EventsPage } from '@/features/events/pages/events-page'
import { OverviewPage } from '@/features/overview/pages/overview-page'
import { PluginsPage } from '@/features/plugins/pages/plugins-page'
import { PluginDetailPage } from '@/features/plugins/pages/plugin-detail-page'
import { UsersPage } from '@/features/users/pages/users-page'
import { UserDetailPage } from '@/features/users/pages/user-detail-page'

export function AppRouter() {
  return (
    <Routes>
      <Route element={<DashboardLayout />}>
        <Route index element={<Navigate to="/overview" replace />} />
        <Route path="/overview" element={<OverviewPage />} />
        <Route path="/plugins" element={<PluginsPage />} />
        <Route path="/plugins/:id" element={<PluginDetailPage />} />
        <Route path="/commands" element={<CommandsPage />} />
        <Route path="/commands/:id" element={<CommandDetailPage />} />
        <Route path="/users" element={<UsersPage />} />
        <Route path="/users/:id" element={<UserDetailPage />} />
        <Route path="/events" element={<EventsPage />} />
        <Route path="*" element={<Navigate to="/overview" replace />} />
      </Route>
    </Routes>
  )
}
