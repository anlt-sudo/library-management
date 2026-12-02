import { configureStore } from '@reduxjs/toolkit'
import { fireEvent, render, screen } from '@testing-library/react'
import { Provider } from 'react-redux'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { baseApi } from '../../api/baseApi'
import type { ApiResponse } from '../../api/types'
import uiReducer from '../../app/uiSlice'
import MemberForm from './MemberForm'

const DUPLICATE_MESSAGE = 'Email an.nguyen@example.com đã được thành viên khác sử dụng.'

function jsonResponse<T>(status: number, body: ApiResponse<T>) {
  return new Response(JSON.stringify(body), { status, headers: { 'Content-Type': 'application/json' } })
}

// next-code trả M0007; POST /api/members trả lỗi email trùng.
function mockApi() {
  vi.stubGlobal(
    'fetch',
    vi.fn(async (input: Request) => {
      const url = new URL(input.url)
      if (url.pathname === '/api/members/next-code') {
        return jsonResponse(200, { success: true, data: { code: 'M0007' }, error: null })
      }
      return jsonResponse(409, {
        success: false,
        data: null,
        error: { code: 'MEMBER_EMAIL_DUPLICATE', message: DUPLICATE_MESSAGE, field: 'email' },
      })
    }),
  )
}

function renderForm(onClose = vi.fn()) {
  const store = configureStore({
    reducer: { [baseApi.reducerPath]: baseApi.reducer, ui: uiReducer },
    middleware: (getDefault) => getDefault().concat(baseApi.middleware),
  })
  render(
    <Provider store={store}>
      <MemberForm onClose={onClose} />
    </Provider>,
  )
  return onClose
}

describe('MemberForm', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('shows MEMBER_EMAIL_DUPLICATE under the email field and stays open (FR-013)', async () => {
    mockApi()
    const onClose = renderForm()

    // Mã điền sẵn từ next-code (FR-012).
    expect(await screen.findByDisplayValue('M0007')).toBeInTheDocument()
    fireEvent.change(screen.getByLabelText('Họ tên'), { target: { value: 'Nguyễn Văn An' } })
    fireEvent.change(screen.getByLabelText('Email'), { target: { value: 'an.nguyen@example.com' } })
    fireEvent.click(screen.getByRole('button', { name: 'Lưu' }))

    const message = await screen.findByText(DUPLICATE_MESSAGE)
    // Lỗi nằm trong ô Email (FormField), không phải ErrorBanner chung.
    expect(message.closest('.form-field')).toContainElement(screen.getByLabelText('Email'))
    expect(screen.queryByRole('alert')).not.toBeInTheDocument()
    expect(onClose).not.toHaveBeenCalled()
  })
})
