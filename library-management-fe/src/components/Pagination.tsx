import { MESSAGES } from '../constants/messages'

export const PAGE_SIZE = 10

interface PaginationProps {
  page: number
  total: number
  onPageChange: (page: number) => void
}

export default function Pagination({ page, total, onPageChange }: PaginationProps) {
  const pageCount = Math.ceil(total / PAGE_SIZE)
  if (pageCount <= 1) {
    return null
  }

  return (
    <nav className="pagination" aria-label="Phân trang">
      <button type="button" className="pagination__item" disabled={page <= 1} onClick={() => onPageChange(page - 1)}>
        {MESSAGES.prevPage}
      </button>
      {Array.from({ length: pageCount }, (_, index) => index + 1).map((number) => (
        <button
          key={number}
          type="button"
          className={`pagination__item${number === page ? ' pagination__item--active' : ''}`}
          aria-current={number === page ? 'page' : undefined}
          onClick={() => onPageChange(number)}
        >
          {number}
        </button>
      ))}
      <button
        type="button"
        className="pagination__item"
        disabled={page >= pageCount}
        onClick={() => onPageChange(page + 1)}
      >
        {MESSAGES.nextPage}
      </button>
    </nav>
  )
}
