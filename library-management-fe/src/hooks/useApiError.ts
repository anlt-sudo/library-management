import { useMemo } from 'react'
import type { ApiError } from '../api/types'
import { MESSAGES } from '../constants/messages'

function isApiError(value: unknown): value is ApiError {
  return (
    typeof value === 'object' &&
    value !== null &&
    typeof (value as ApiError).code === 'string' &&
    typeof (value as ApiError).message === 'string'
  )
}

// Lỗi RTK Query (do baseApi bóc) → ApiError; lỗi không phải ApiResponse (mất mạng, 5xx không JSON) → INTERNAL_ERROR.
export function toApiError(error: unknown): ApiError | null {
  if (!error) {
    return null
  }

  const data = (error as { data?: unknown }).data
  if (isApiError(data)) {
    return { code: data.code, message: data.message, field: data.field ?? null }
  }

  return { code: MESSAGES.internalErrorCode, message: MESSAGES.internalErrorMessage, field: null }
}

export function useApiError(error: unknown): ApiError | null {
  return useMemo(() => toApiError(error), [error])
}
