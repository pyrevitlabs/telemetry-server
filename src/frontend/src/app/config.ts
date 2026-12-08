export const appConfig = {
  apiBaseUrl: import.meta.env.VITE_API_BASE_URL?.replace(/\/$/, '') || 'http://localhost:8080',
  apiVersion: 'v2',
  requestTimeoutMs: 30_000,
  appName: 'pyRevit Telemetry',
} as const

export function statisticsBasePath(): string {
  return `${appConfig.apiBaseUrl}/api/${appConfig.apiVersion}/statistics`
}
