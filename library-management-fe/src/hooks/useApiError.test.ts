import { describe, expect, it } from 'vitest'
import { toApiError } from './useApiError'

describe('toApiError', () => {
  it('returns the ApiError carried by an RTK Query error', () => {
    const error = { status: 409, data: { code: 'BOOK_HAS_ACTIVE_LOANS', message: 'Không thể xoá sách.', field: null } }

    expect(toApiError(error)).toEqual(error.data)
  })

  it('falls back to INTERNAL_ERROR when the error is not an ApiResponse', () => {
    expect(toApiError({ status: 'FETCH_ERROR', error: 'Failed to fetch' })).toEqual({
      code: 'INTERNAL_ERROR',
      message: 'Hệ thống gặp lỗi, vui lòng thử lại.',
      field: null,
    })
  })

  it('returns null when there is no error', () => {
    expect(toApiError(undefined)).toBeNull()
  })
})
