import i18n from '@/i18n'

export type ApiErrorCode = 401 | 403 | 404 | 429 | 500 | 'network' | 'unknown'

export class ApiError extends Error {
  readonly status?: number
  readonly code: ApiErrorCode
  readonly details?: unknown

  constructor(message: string, code: ApiErrorCode, status?: number, details?: unknown) {
    super(message)
    this.name = 'ApiError'
    this.code = code
    this.status = status
    this.details = details
  }
}

export function mapHttpStatus(status: number): ApiErrorCode {
  if (status === 401 || status === 403 || status === 404 || status === 429 || status === 500) {
    return status
  }
  if (status >= 500) {
    return 500
  }
  return 'unknown'
}

const errorKeys = {
  401: 'errors.unauthorized',
  403: 'errors.forbidden',
  404: 'errors.notFound',
  429: 'errors.tooManyRequests',
  500: 'errors.server',
  network: 'errors.network',
} as const

export function getErrorMessage(error: unknown): string {
  if (error instanceof ApiError) {
    if (error.code !== 'unknown') return i18n.t(errorKeys[error.code])
    if (error.status !== undefined) return i18n.t('errors.requestFailed', { status: error.status })
  }
  return i18n.t('errors.unexpected')
}
