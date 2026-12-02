import { configureStore } from '@reduxjs/toolkit'
import { fireEvent, render, screen, waitFor } from '@testing-library/react'
import { Provider } from 'react-redux'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { baseApi } from '../../api/baseApi'
import type { ApiResponse, LoanDto } from '../../api/types'
import uiReducer from '../../app/uiSlice'
import LoanListPage from './LoanListPage'

const BORROWING: LoanDto = {
  code: 'L0002',
  memberCode: 'M0001',
  memberName: 'Nguyễn Văn An',
  bookCode: 'B0001',
  bookTitle: 'Dế Mèn phiêu lưu ký',
  loanDate: '2026-11-25',
  dueDate: '2026-12-09',
  returnDate: null,
  status: 'Borrowing',
}

const OVERDUE: LoanDto = {
  code: 'L0001',
  memberCode: 'M0002',
  memberName: 'Trần Thị Bình',
  bookCode: 'B0003',
  bookTitle: 'Số đỏ',
  loanDate: '2026-11-10',
  dueDate: '2026-11-24',
  returnDate: null,
  status: 'Overdue',
}

function jsonResponse<T>(status: number, body: ApiResponse<T>) {
  return new Response(JSON.stringify(body), { status, headers: { 'Content-Type': 'application/json' } })
}

// GET /api/loans trả phiếu theo tham số status (giả lọc như backend).
function mockApi() {
  const fetchMock = vi.fn(async (input: Request) => {
    const status = new URL(input.url).searchParams.get('status')
    const data = [BORROWING, OVERDUE].filter((loan) => status === null || loan.status === status)
    return jsonResponse(200, { success: true, data, error: null })
  })
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

function renderPage() {
  const store = configureStore({
    reducer: { [baseApi.reducerPath]: baseApi.reducer, ui: uiReducer },
    middleware: (getDefault) => getDefault().concat(baseApi.middleware),
  })
  return render(
    <Provider store={store}>
      <LoanListPage />
    </Provider>,
  )
}

describe('LoanListPage', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('highlights overdue rows without filtering (FR-029)', async () => {
    mockApi()

    renderPage()

    const overdueRow = (await screen.findByText('Số đỏ')).closest('tr')!
    const borrowingRow = screen.getByText('Dế Mèn phiêu lưu ký').closest('tr')!
    expect(overdueRow).toHaveClass('table__row--overdue')
    expect(overdueRow).toHaveTextContent('Quá hạn')
    expect(borrowingRow).not.toHaveClass('table__row--overdue')
    expect(borrowingRow).toHaveTextContent('Đang mượn')
  })

  it('requests loans with the selected status tab (FR-028)', async () => {
    const fetchMock = mockApi()

    renderPage()
    await screen.findByText('Số đỏ')
    expect(new URL(fetchMock.mock.calls[0][0].url).searchParams.has('status')).toBe(false)

    fireEvent.click(screen.getByRole('tab', { name: 'Quá hạn' }))

    await waitFor(() => expect(screen.queryByText('Dế Mèn phiêu lưu ký')).not.toBeInTheDocument())
    const lastUrl = new URL(fetchMock.mock.calls.at(-1)![0].url)
    expect(lastUrl.pathname).toBe('/api/loans')
    expect(lastUrl.searchParams.get('status')).toBe('Overdue')
    expect(screen.getByRole('tab', { name: 'Quá hạn' })).toHaveAttribute('aria-selected', 'true')
  })
})
