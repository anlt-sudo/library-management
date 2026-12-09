import { configureStore } from '@reduxjs/toolkit'
import { fireEvent, render, screen, waitFor, within } from '@testing-library/react'
import { Provider } from 'react-redux'
import { MemoryRouter } from 'react-router-dom'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { baseApi } from '../../api/baseApi'
import type { ApiResponse, BookDto } from '../../api/types'
import uiReducer from '../../app/uiSlice'
import BookListPage from './BookListPage'

const BOOKS: BookDto[] = [
  {
    code: 'B0001',
    title: 'Dế Mèn phiêu lưu ký',
    author: 'Tô Hoài',
    category: 'Thiếu nhi',
    publishedYear: 1941,
    quantity: 5,
    available: 3,
  },
  {
    code: 'B0002',
    title: 'Số đỏ',
    author: 'Vũ Trọng Phụng',
    category: 'Văn học Việt Nam',
    publishedYear: null,
    quantity: 2,
    available: 2,
  },
]

const YEAR_MESSAGE = 'Năm xuất bản phải là số nguyên từ 1900 đến 2026.'

function jsonResponse<T>(status: number, body: ApiResponse<T>) {
  return new Response(JSON.stringify(body), { status, headers: { 'Content-Type': 'application/json' } })
}

// Giả API theo đường dẫn; /api/books (GET) trả `booksResponse`, /api/books/categories trả danh mục,
// next-code trả B0011, POST /api/books trả lỗi năm xuất bản. Ghi lại mọi request để kiểm tham số và body.
function mockApi(booksResponse: () => Response) {
  const requests: Request[] = []
  vi.stubGlobal(
    'fetch',
    vi.fn(async (input: Request) => {
      requests.push(input.clone())
      const url = new URL(input.url)
      if (url.pathname === '/api/books/categories') {
        return jsonResponse(200, { success: true, data: ['Thiếu nhi'], error: null })
      }
      if (url.pathname === '/api/books/next-code') {
        return jsonResponse(200, { success: true, data: { code: 'B0011' }, error: null })
      }
      if (input.method === 'POST') {
        return jsonResponse(400, {
          success: false,
          data: null,
          error: { code: 'BOOK_PUBLISHED_YEAR_INVALID', message: YEAR_MESSAGE, field: 'publishedYear' },
        })
      }
      return booksResponse()
    }),
  )
  return requests
}

function bookListRequests(requests: Request[]) {
  return requests.map((request) => new URL(request.url)).filter((url) => url.pathname === '/api/books')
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

  it('shows the published year, or — when missing (FR-001, FR-033)', async () => {
    mockApi(() => jsonResponse(200, { success: true, data: BOOKS, error: null }))

    renderPage()

    const withYear = (await screen.findByText('Dế Mèn phiêu lưu ký')).closest('tr')!
    expect(within(withYear).getByText('1941')).toBeInTheDocument()
    const withoutYear = screen.getByText('Số đỏ').closest('tr')!
    expect(within(withoutYear).getByText('—')).toBeInTheDocument()
  })

  it('cycles sort code → year_asc → year_desc → code when the Năm XB header is clicked (FR-034)', async () => {
    const requests = mockApi(() => jsonResponse(200, { success: true, data: BOOKS, error: null }))
    renderPage()
    await screen.findByText('Dế Mèn phiêu lưu ký')
    const header = () => screen.getByRole('columnheader', { name: /Năm XB/ })
    const lastSort = () => bookListRequests(requests).at(-1)!.searchParams.get('sort')

    expect(lastSort()).toBeNull()
    expect(header()).toHaveAttribute('aria-sort', 'none')

    fireEvent.click(within(header()).getByRole('button'))
    await waitFor(() => expect(lastSort()).toBe('year_asc'))
    expect(header()).toHaveAttribute('aria-sort', 'ascending')

    fireEvent.click(within(header()).getByRole('button'))
    await waitFor(() => expect(lastSort()).toBe('year_desc'))
    expect(header()).toHaveAttribute('aria-sort', 'descending')

    // Quay về theo mã: RTK Query dùng lại cache của lần đầu nên chỉ kiểm trạng thái tiêu đề.
    fireEvent.click(within(header()).getByRole('button'))
    expect(header()).toHaveAttribute('aria-sort', 'none')
  })

  it('shows every row without pagination (OQ-12)', async () => {
    const many: BookDto[] = Array.from({ length: 12 }, (_, i) => ({
      ...BOOKS[1],
      code: `B${String(i + 1).padStart(4, '0')}`,
      title: `Sách ${i + 1}`,
    }))
    mockApi(() => jsonResponse(200, { success: true, data: many, error: null }))

    renderPage()

    await screen.findByText('Sách 12')
    expect(screen.getAllByRole('row')).toHaveLength(13)
    expect(screen.queryByRole('button', { name: /Sau|Trước/ })).not.toBeInTheDocument()
  })

  it('sends "invalid" when the year box cannot be read as a number and shows the error under it (FR-033)', async () => {
    const requests = mockApi(() => jsonResponse(200, { success: true, data: BOOKS, error: null }))
    renderPage()
    await screen.findByText('Dế Mèn phiêu lưu ký')

    fireEvent.click(screen.getByRole('button', { name: '+ Thêm sách' }))
    expect(await screen.findByDisplayValue('B0011')).toBeInTheDocument()
    // Trong dialog: thanh công cụ cũng có ô "Thể loại".
    const form = within(screen.getByRole('dialog'))
    fireEvent.change(form.getByLabelText('Tên sách'), { target: { value: 'Nhà giả kim' } })
    fireEvent.change(form.getByLabelText('Tác giả'), { target: { value: 'Paulo Coelho' } })
    fireEvent.change(form.getByLabelText('Thể loại'), { target: { value: 'Văn học nước ngoài' } })
    fireEvent.change(form.getByLabelText('Số lượng'), { target: { value: '2' } })
    // jsdom không tự đặt badInput khi gõ chữ vào ô số, nên giả lập như trình duyệt thật.
    const year = form.getByLabelText('Năm xuất bản') as HTMLInputElement
    Object.defineProperty(year, 'validity', { value: { ...year.validity, badInput: true } })
    fireEvent.click(form.getByRole('button', { name: 'Lưu' }))

    const message = await screen.findByText(YEAR_MESSAGE)
    expect(message.closest('.form-field')).toContainElement(year)
    const post = requests.find((request) => request.method === 'POST')!
    expect((await post.json()).publishedYear).toBe('invalid')
  })
})
