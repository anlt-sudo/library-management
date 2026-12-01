import { configureStore } from '@reduxjs/toolkit'
import { render, screen, within } from '@testing-library/react'
import { Provider } from 'react-redux'
import { MemoryRouter } from 'react-router-dom'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { baseApi } from '../../api/baseApi'
import type { ApiResponse, BookDto } from '../../api/types'
import uiReducer from '../../app/uiSlice'
import BookListPage from './BookListPage'

const BOOKS: BookDto[] = [
  { code: 'B0001', title: 'Dế Mèn phiêu lưu ký', author: 'Tô Hoài', category: 'Thiếu nhi', quantity: 5, available: 3 },
  { code: 'B0002', title: 'Số đỏ', author: 'Vũ Trọng Phụng', category: 'Văn học Việt Nam', quantity: 2, available: 2 },
]

function jsonResponse<T>(status: number, body: ApiResponse<T>) {
  return new Response(JSON.stringify(body), { status, headers: { 'Content-Type': 'application/json' } })
}

// Giả API theo đường dẫn; /api/books trả `booksResponse`, /api/books/categories trả danh mục.
function mockApi(booksResponse: () => Response) {
  vi.stubGlobal(
    'fetch',
    vi.fn(async (input: Request) => {
      const url = new URL(input.url)
      if (url.pathname === '/api/books/categories') {
        return jsonResponse(200, { success: true, data: ['Thiếu nhi'], error: null })
      }
      return booksResponse()
    }),
  )
}

// Store mới cho mỗi test để cache RTK Query không dính giữa các test.
function renderPage() {
  const store = configureStore({
    reducer: { [baseApi.reducerPath]: baseApi.reducer, ui: uiReducer },
    middleware: (getDefault) => getDefault().concat(baseApi.middleware),
  })
  return render(
    <Provider store={store}>
      <MemoryRouter initialEntries={['/books']}>
        <BookListPage />
      </MemoryRouter>
    </Provider>,
  )
}

describe('BookListPage', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('shows a row per book with code, title and available copies (FR-001)', async () => {
    mockApi(() => jsonResponse(200, { success: true, data: BOOKS, error: null }))

    renderPage()

    const firstRow = (await screen.findByText('Dế Mèn phiêu lưu ký')).closest('tr')!
    expect(within(firstRow).getByText('B0001')).toBeInTheDocument()
    expect(within(firstRow).getByText('3')).toBeInTheDocument()
    expect(screen.getByText('Số đỏ')).toBeInTheDocument()
    expect(screen.getAllByRole('row')).toHaveLength(3)
  })

  it('shows ErrorBanner with [CODE] message when the API fails (FR-030)', async () => {
    mockApi(() =>
      jsonResponse(500, {
        success: false,
        data: null,
        // Thông báo khác MESSAGES.internalErrorMessage để chắc banner lấy từ phản hồi API, không phải lỗi mạng.
        error: { code: 'INTERNAL_ERROR', message: 'Lỗi thử từ máy chủ.', field: null },
      }),
    )

    renderPage()

    expect(await screen.findByRole('alert')).toHaveTextContent('[INTERNAL_ERROR] Lỗi thử từ máy chủ.')
    expect(screen.queryByRole('table')).not.toBeInTheDocument()
  })
})
