import { create } from 'zustand'

export type ThemeMode = 'light' | 'dark' | 'system'

interface ThemeState {
  theme: ThemeMode
  setTheme: (theme: ThemeMode) => void
  resolvedTheme: 'light' | 'dark'
  syncResolvedTheme: () => void
}

function getSystemTheme(): 'light' | 'dark' {
  if (typeof window === 'undefined' || typeof window.matchMedia !== 'function') {
    return 'dark'
  }
  return window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light'
}

function readStoredTheme(): ThemeMode {
  if (typeof localStorage === 'undefined') {
    return 'dark'
  }
  const value = localStorage.getItem('telemetry-theme')
  return value === 'light' || value === 'dark' || value === 'system' ? value : 'dark'
}

function applyTheme(resolved: 'light' | 'dark') {
  if (typeof document === 'undefined') {
    return
  }
  document.documentElement.classList.toggle('dark', resolved === 'dark')
}

const initialTheme = readStoredTheme()
const initialResolved = initialTheme === 'system' ? getSystemTheme() : initialTheme
applyTheme(initialResolved)

export const useThemeStore = create<ThemeState>((set, get) => ({
  theme: initialTheme,
  resolvedTheme: initialResolved,

  setTheme: (theme) => {
    if (typeof localStorage !== 'undefined') {
      localStorage.setItem('telemetry-theme', theme)
    }
    const resolved = theme === 'system' ? getSystemTheme() : theme
    applyTheme(resolved)
    set({ theme, resolvedTheme: resolved })
  },

  syncResolvedTheme: () => {
    const { theme } = get()
    if (theme !== 'system') {
      return
    }
    const resolved = getSystemTheme()
    applyTheme(resolved)
    set({ resolvedTheme: resolved })
  },
}))
