import { Moon, Sun } from 'lucide-react'
import { useEffect, useRef } from 'react'
import { useLocation, useSearchParams } from 'react-router-dom'

import { GlobalFilters } from '@/components/filters/global-filters'
import { Button } from '@/components/ui/button'
import { MobileMenuButton } from '@/layouts/sidebar'
import { useFiltersStore } from '@/stores/filters-store'
import { useThemeStore } from '@/stores/theme-store'

const titles: Record<string, { title: string; crumb: string }> = {
  '/overview': { title: 'Plugin Analytics', crumb: 'OVERVIEW / ANALYTICS' },
  '/plugins': { title: 'Extensions', crumb: 'PLUGINS / RANKING' },
  '/commands': { title: 'Commands', crumb: 'COMMANDS / RANKING' },
  '/users': { title: 'Users', crumb: 'USERS / ACTIVITY' },
  '/events': { title: 'Events', crumb: 'EVENTS / REVIT' },
}

function resolveMeta(pathname: string) {
  if (pathname.startsWith('/plugins/')) return { title: 'Extension details', crumb: 'PLUGINS / DETAILS' }
  if (pathname.startsWith('/commands/')) return { title: 'Command details', crumb: 'COMMANDS / DETAILS' }
  if (pathname.startsWith('/users/')) return { title: 'User details', crumb: 'USERS / DETAILS' }
  return titles[pathname] ?? { title: 'Telemetry', crumb: 'DASHBOARD' }
}

export function Header() {
  const location = useLocation()
  const [searchParams, setSearchParams] = useSearchParams()
  const hydrateFromSearchParams = useFiltersStore((state) => state.hydrateFromSearchParams)
  const toSearchParams = useFiltersStore((state) => state.toSearchParams)
  const preset = useFiltersStore((state) => state.preset)
  const fromUtc = useFiltersStore((state) => state.range.fromUtc)
  const toUtc = useFiltersStore((state) => state.range.toUtc)
  const revitVersion = useFiltersStore((state) => state.revitVersion)
  const extensionId = useFiltersStore((state) => state.extensionId)
  const commandId = useFiltersStore((state) => state.commandId)
  const eventType = useFiltersStore((state) => state.eventType)
  const username = useFiltersStore((state) => state.username)
  const resolvedTheme = useThemeStore((state) => state.resolvedTheme)
  const setTheme = useThemeStore((state) => state.setTheme)
  const meta = resolveMeta(location.pathname)
  const bootstrapped = useRef(false)

  useEffect(() => {
    if (!bootstrapped.current) {
      hydrateFromSearchParams(searchParams)
      bootstrapped.current = true
    }
  }, [hydrateFromSearchParams, searchParams])

  useEffect(() => {
    if (!bootstrapped.current) {
      return
    }
    const next = toSearchParams().toString()
    if (searchParams.toString() !== next) {
      setSearchParams(toSearchParams(), { replace: true })
    }
  }, [
    commandId,
    eventType,
    extensionId,
    fromUtc,
    preset,
    revitVersion,
    searchParams,
    setSearchParams,
    toSearchParams,
    toUtc,
    username,
  ])

  return (
    <header className="sticky top-0 z-30 border-b border-border/60 bg-background/90 backdrop-blur">
      <div className="flex flex-col gap-4 px-4 py-4 md:px-6">
        <div className="flex items-start justify-between gap-3">
          <div className="flex items-start gap-2">
            <MobileMenuButton />
            <div>
              <div className="flex items-center gap-2">
                <h1 className="text-xl font-semibold tracking-tight md:text-2xl">{meta.title}</h1>
                <span className="rounded-full bg-success/15 px-2 py-0.5 text-[10px] font-semibold uppercase tracking-wide text-success">
                  Live
                </span>
              </div>
              <p className="mt-1 text-xs font-medium uppercase tracking-[0.16em] text-muted-foreground">
                {meta.crumb}
              </p>
            </div>
          </div>
          <Button
            variant="outline"
            size="icon"
            onClick={() => setTheme(resolvedTheme === 'dark' ? 'light' : 'dark')}
            aria-label="Toggle theme"
          >
            {resolvedTheme === 'light' ? <Moon className="size-4" /> : <Sun className="size-4" />}
          </Button>
        </div>
        <GlobalFilters />
      </div>
    </header>
  )
}
