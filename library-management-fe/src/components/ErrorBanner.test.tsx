import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import ErrorBanner from './ErrorBanner'

describe('ErrorBanner', () => {
  it('shows [CODE] message for an API error', () => {
    render(<ErrorBanner error={{ code: 'LOAN_LIMIT_REACHED', message: 'Thành viên đã mượn đủ 3 cuốn.', field: null }} />)

    expect(screen.getByRole('alert')).toHaveTextContent('[LOAN_LIMIT_REACHED] Thành viên đã mượn đủ 3 cuốn.')
  })

  it('renders nothing when there is no error', () => {
    render(<ErrorBanner error={null} />)

    expect(screen.queryByRole('alert')).not.toBeInTheDocument()
  })
})
