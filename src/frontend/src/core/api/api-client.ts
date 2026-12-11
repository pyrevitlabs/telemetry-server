import axios, { type AxiosInstance, type AxiosRequestConfig, isAxiosError } from 'axios'

import { appConfig } from '@/app/config'
import { ApiError, mapHttpStatus } from '@/core/api/api-error'

function createClient(): AxiosInstance {
  return axios.create({
    baseURL: appConfig.apiBaseUrl,
    timeout: appConfig.requestTimeoutMs,
    headers: {
      Accept: 'application/json',
    },
  })
}

export const apiClient = createClient()

apiClient.interceptors.response.use(
  (response) => response,
  (error: unknown) => {
    if (isAxiosError(error)) {
      if (error.code === 'ERR_CANCELED') {
        return Promise.reject(error)
      }

      if (!error.response) {
        return Promise.reject(
          new ApiError('Network error. Check API availability and CORS settings.', 'network'),
        )
      }

      const status = error.response.status
      const code = mapHttpStatus(status)
      const messages: Record<number, string> = {
        401: 'Unauthorized. Authentication is required.',
        403: 'Access denied.',
        404: 'Resource not found.',
        429: 'Too many requests. Try again later.',
        500: 'Server error. Try again later.',
      }

      return Promise.reject(
        new ApiError(messages[status] ?? `Request failed with status ${status}.`, code, status, error.response.data),
      )
    }

    return Promise.reject(new ApiError(getFallbackMessage(error), 'unknown'))
  },
)

function getFallbackMessage(error: unknown): string {
  return error instanceof Error ? error.message : 'Unexpected API error'
}

export async function apiGet<T>(url: string, config?: AxiosRequestConfig): Promise<T> {
  const response = await apiClient.get<T>(url, config)
  return response.data
}
