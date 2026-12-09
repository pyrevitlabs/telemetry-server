import { Moon, Sun } from 'lucide-react'
import { useEffect, useRef } from 'react'
import { useTranslation } from 'react-i18next'
import { useLocation, useSearchParams } from 'react-router-dom'

import { LanguageSwitcher } from '@/components/common/language-switcher'
import { GlobalFilters } from '@/components/filters/global-filters'
import { Button } from '@/components/ui/button'
import { MobileMenuButton } from '@/layouts/sidebar'
import { useFiltersStore } from '@/stores/filters-store'
import { useThemeStore } from '@/stores/theme-store'

const titles = {
  '/overview': { title: 'header.overviewTitle', crumb: 'header.overviewCrumb' },
  '/plugins': { title: 'metrics.extensions', crumb: 'header.pluginsCrumb' },
  '/commands': { title: 'nav.commands', crumb: 'header.commandsCrumb' },
  '/users': { title: 'nav.users', crumb: 'header.usersCrumb' },
  '/events': { title: 'nav.events', crumb: 'header.eventsCrumb' },
} as const

function resolveMeta(pathname: string) {
  if (pathname.startsWith('/plugins/')) return { title: 'header.pluginDetailTitle', crumb: 'header.pluginDetailCrumb' } as const
  if (pathname.startsWith('/commands/')) return { title: 'header.commandDetailTitle', crumb: 'header.commandDetailCrumb' } as const
  if (pathname.startsWith('/users/')) return { title: 'header.userDetailTitle', crumb: 'header.userDetailCrumb' } as const
  return titles[pathname as keyof typeof titles] ?? ({ title: 'common.telemetry', crumb: 'header.dashboard' } as const)
}

export function Header() {
  const { t } = useTranslation()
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
              <h1 className="text-xl font-semibold tracking-tight md:text-2xl">{t(meta.title)}</h1>
              <p className="mt-1 text-xs font-medium uppercase tracking-[0.16em] text-muted-foreground">
                {t(meta.crumb)}
              </p>
            </div>
          </div>
          <div className="flex shrink-0 items-center gap-2">
            <LanguageSwitcher />
            <Button
              variant="outline"
              size="icon"
              onClick={() => setTheme(resolvedTheme === 'dark' ? 'light' : 'dark')}
              aria-label={t('header.toggleTheme')}
            >
              {resolvedTheme === 'light' ? <Moon className="size-4" /> : <Sun className="size-4" />}
            </Button>
          </div>
        </div>
        <GlobalFilters />
      </div>
    </header>
  )
}
