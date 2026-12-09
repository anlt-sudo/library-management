import { configureStore } from '@reduxjs/toolkit'
import { fireEvent, render, screen } from '@testing-library/react'
import { Provider } from 'react-redux'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { baseApi } from '../../api/baseApi'
import type { ApiResponse, BookDto, MemberDto } from '../../api/types'
import uiReducer from '../../app/uiSlice'
import LoanForm from './LoanForm'

const LIMIT_MESSAGE = 'Thành viên đã mượn đủ 3 cuốn chưa trả, không thể mượn thêm.'

const MEMBER: MemberDto = {
  code: 'M0001',
  fullName: 'Nguyễn Văn An',
  email: 'an.nguyen@example.com',
  registeredDate: '2026-08-04',
  activeLoanCount: 3,
}

const BOOK: BookDto = {
  code: 'B0002',
  title: 'Vợ chồng A Phủ',
  author: 'Tô Hoài',
  category: 'Văn học Việt Nam',
  publishedYear: 1952,
  quantity: 3,
  available: 3,
}

function jsonResponse<T>(status: number, body: ApiResponse<T>) {
  return new Response(JSON.stringify(body), { status, headers: { 'Content-Type': 'application/json' } })
}

// Danh sách thành viên/sách cho hai ô chọn; POST /api/loans trả LOAN_LIMIT_REACHED (BR-01).
function mockApi() {
  const fetchMock = vi.fn(async (input: Request) => {
    const url = new URL(input.url)
    if (url.pathname === '/api/members') {
      return jsonResponse(200, { success: true, data: [MEMBER], error: null })
    }
    if (url.pathname === '/api/books') {
      return jsonResponse(200, { success: true, data: [BOOK], error: null })
    }
    return jsonResponse(409, {
      success: false,
      data: null,
      error: { code: 'LOAN_LIMIT_REACHED', message: LIMIT_MESSAGE, field: null },
    })
  })
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

function renderForm(onClose = vi.fn()) {
  const store = configureStore({
    reducer: { [baseApi.reducerPath]: baseApi.reducer, ui: uiReducer },
    middleware: (getDefault) => getDefault().concat(baseApi.middleware),
  })
  render(
    <Provider store={store}>
      <LoanForm onClose={onClose} />
    </Provider>,
  )
  return onClose
}

describe('LoanForm', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('shows [LOAN_LIMIT_REACHED] in the dialog banner and stays open (BR-01)', async () => {
    const fetchMock = mockApi()
    const onClose = renderForm()

    // Ô chọn sách hiện số còn lại.
    expect(await screen.findByRole('option', { name: 'M0001 — Nguyễn Văn An' })).toBeInTheDocument()
    expect(await screen.findByRole('option', { name: 'B0002 — Vợ chồng A Phủ (còn 3)' })).toBeInTheDocument()
    fireEvent.change(screen.getByLabelText('Thành viên'), { target: { value: 'M0001' } })
    fireEvent.change(screen.getByLabelText('Sách'), { target: { value: 'B0002' } })
    fireEvent.click(screen.getByRole('button', { name: 'Lưu' }))

    expect(await screen.findByRole('alert')).toHaveTextContent(`[LOAN_LIMIT_REACHED] ${LIMIT_MESSAGE}`)
    expect(onClose).not.toHaveBeenCalled()

    // Không đổi ô ngày → không gửi loanDate, backend dùng "hôm nay" (FR-032).
    const post = fetchMock.mock.calls.map(([request]) => request).find((request) => request.method === 'POST')
    expect(await post?.json()).toEqual({ memberCode: 'M0001', bookCode: 'B0002' })
  })
})
