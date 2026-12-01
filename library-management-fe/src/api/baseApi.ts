import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react'
import type { BaseQueryFn, FetchArgs, FetchBaseQueryError } from '@reduxjs/toolkit/query/react'
import { API_BASE_URL } from '../config/env'
import type { ApiResponse } from './types'

const rawBaseQuery = fetchBaseQuery({ baseUrl: API_BASE_URL })

function isApiResponse(value: unknown): value is ApiResponse<unknown> {
  return typeof value === 'object' && value !== null && 'success' in value
}

// Bóc ApiResponse: thành công → `data`; lỗi nghiệp vụ → `error.data` là ApiError (xem useApiError).
const unwrapQuery: BaseQueryFn<string | FetchArgs, unknown, FetchBaseQueryError> = async (
  args,
  api,
  extraOptions,
) => {
  const result = await rawBaseQuery(args, api, extraOptions)

  const body = result.error ? result.error.data : result.data
  if (!isApiResponse(body)) {
    return result
  }

  if (body.success) {
    return { data: body.data, meta: result.meta }
  }

  const status = result.error ? result.error.status : 400
  return { error: { status, data: body.error } as FetchBaseQueryError, meta: result.meta }
}

// Rỗng ở Phase 2; mỗi feature chèn endpoint bằng baseApi.injectEndpoints (booksApi, membersApi, loansApi).
export const baseApi = createApi({
  reducerPath: 'api',
  baseQuery: unwrapQuery,
  tagTypes: ['Books', 'Members', 'Loans'],
  endpoints: () => ({}),
})
