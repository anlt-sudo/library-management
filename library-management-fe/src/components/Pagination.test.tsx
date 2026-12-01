import { fireEvent, render, screen } from '@testing-library/react'
import { describe, expect, it, vi } from 'vitest'
import Pagination from './Pagination'

describe('Pagination', () => {
  it('goes to the clicked page and marks the current page', () => {
    const onPageChange = vi.fn()
    render(<Pagination page={1} total={25} onPageChange={onPageChange} />)

    expect(screen.getByRole('button', { name: '1' })).toHaveAttribute('aria-current', 'page')
    fireEvent.click(screen.getByRole('button', { name: '3' }))

    expect(onPageChange).toHaveBeenCalledWith(3)
  })

  it('moves with Trước / Sau and disables them at the ends', () => {
    const onPageChange = vi.fn()
    render(<Pagination page={2} total={25} onPageChange={onPageChange} />)

    fireEvent.click(screen.getByRole('button', { name: '‹ Trước' }))
    fireEvent.click(screen.getByRole('button', { name: 'Sau ›' }))

    expect(onPageChange).toHaveBeenNthCalledWith(1, 1)
    expect(onPageChange).toHaveBeenNthCalledWith(2, 3)
  })

  it('disables Sau on the last page and hides itself for 10 rows or fewer', () => {
    const { rerender } = render(<Pagination page={3} total={25} onPageChange={() => {}} />)
    expect(screen.getByRole('button', { name: 'Sau ›' })).toBeDisabled()

    rerender(<Pagination page={1} total={10} onPageChange={() => {}} />)
    expect(screen.queryByRole('navigation')).not.toBeInTheDocument()
  })
})
