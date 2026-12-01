import { render, screen } from '@testing-library/react'
import { Provider } from 'react-redux'
import { MemoryRouter } from 'react-router-dom'
import { describe, expect, it } from 'vitest'
import App from './App'
import { store } from './app/store'

describe('App', () => {
  it('renders the sidebar and redirects / to /books', () => {
    render(
      <Provider store={store}>
        <MemoryRouter initialEntries={['/']}>
          <App />
        </MemoryRouter>
      </Provider>,
    )

    expect(screen.getByRole('link', { name: 'Sách' })).toHaveClass('sidebar__link--active')
    expect(screen.getByRole('link', { name: 'Thành viên' })).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Phiếu mượn' })).toBeInTheDocument()
    expect(screen.getByRole('heading', { name: 'Sách' })).toBeInTheDocument()
  })
})
